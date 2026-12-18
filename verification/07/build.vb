Option Infer On
Option Strict Off
Imports NXOpen
Imports System
Imports System.IO
Imports System.Collections.Generic
Imports NXOpen.Positioning
Imports NXOpen.Assemblies
Imports SM=NXOpen.Features.SheetMetal
Imports CT=NXOpen.Sketch.ConstraintType
Imports PT=NXOpen.Sketch.ConstraintPointType
Module Model
 Dim ses As Session=Session.GetSession()
 Dim target As String=Environment.GetEnvironmentVariable("NX_TARGET")
 Dim folder As String=Path.GetDirectoryName(target)
 Dim p As Part, sk As Sketch, solid As Body
 Dim cv As New List(Of Curve)
 Dim planeId As Integer
 Dim dx,dy,dz As Vector3d
 Dim base As Component
 Dim mk As Session.UndoMarkId
 Sub info(t As String)
 File.AppendAllText(Environment.GetEnvironmentVariable("NX_CHECK_LOG"),t & vbCrLf)
 End Sub
 Sub beginPart(n As String)
 info(n)
 p=ses.Parts.NewDisplay(If(n="",target,Path.Combine(folder,n & ".prt")),Part.Units.Millimeters)
 mk=ses.SetUndoMark(Session.MarkVisibility.Invisible,"Model")
 solid=Nothing
 End Sub
 Sub finish()
 If ses.UpdateManager.DoUpdate(mk)<>0 Then Throw New Exception("update")
 p.ModelingViews.WorkView.Orient(View.Canned.Isometric,View.ScaleAdjustment.Fit)
 p.ModelingViews.WorkView.Fit()
 Using st=p.Save(BasePart.SaveComponents.True,BasePart.CloseAfterSave.False)
 If st.NumberUnsavedParts>0 Then Throw New Exception("save")
 End Using
 End Sub
 Function xyz(x As Double,y As Double,Optional z As Double=0) As Point3d
 Return New Point3d(x*dx.X+y*dy.X+z*dz.X,x*dx.Y+y*dy.Y+z*dz.Y,x*dx.Z+y*dy.Z+z*dz.Z)
 End Function
 Sub draw(k As Integer,Optional angle As Double=0)
 planeId=k
 Dim vx As New Vector3d(1,0,0),vy As New Vector3d(0,1,0),vz As New Vector3d(0,0,1)
 dx=If(k=1,vy,If(k=2,vz,vx))
 dy=If(k=0,vy,If(k=2,vx,vz))
 dz=If(k=0,vz,If(k=1,vx,If(k=2,vy,New Vector3d(0,-1,0))))
 If angle<>0 Then
 Dim cosine=Math.Cos(angle*Math.PI/180), sine=Math.Sin(angle*Math.PI/180)
 Dim xold=dx
 dx=New Vector3d(cosine*xold.X+sine*dy.X,cosine*xold.Y+sine*dy.Y,cosine*xold.Z+sine*dy.Z)
 dy=New Vector3d(cosine*dy.X-sine*xold.X,cosine*dy.Y-sine*xold.Y,cosine*dy.Z-sine*xold.Z)
 End If
 Dim xf=p.Xforms.CreateXform(New Point3d(),dx,dy,SmartObject.UpdateOption.WithinModeling,1.0)
 Dim b=p.Sketches.CreateSimpleSketchInPlaceBuilder()
 b.CoordinateSystem=p.CoordinateSystems.CreateCoordinateSystem(xf,SmartObject.UpdateOption.WithinModeling)
 sk=DirectCast(b.Commit(),Sketch)
 b.Destroy()
 sk.Activate(Sketch.ViewReorient.False)
 info(sk.Name)
 cv.Clear()
 End Sub
 Sub geom(ParamArray a() As Double)
 Dim c As Curve
 If a.Length=3 Then
 c=p.Curves.CreateArc(xyz(a(0),a(1)),dx,dy,a(2),0,2*Math.PI)
 ElseIf a.Length=4 Then
 c=p.Curves.CreateLine(xyz(a(0),a(1)),xyz(a(2),a(3)))
 Else
 Dim flip As Boolean
 c=p.Curves.CreateArc(xyz(a(0),a(1)),xyz(a(2),a(3)),xyz(a(4),a(5)),False,flip)
 If flip Then info("reversed "& cv.Count)
 End If
 cv.Add(c)
 sk.AddGeometry(c,Sketch.InferConstraintsOption.InferNoConstraints)
 End Sub
 Function cg(i As Integer) As Sketch.ConstraintGeometry
 If i<0 Then Return New Sketch.ConstraintGeometry(sk.OriginPoint,PT.None,0)
 Return New Sketch.ConstraintGeometry(cv(i\4),CType(i Mod 4,PT),0)
 End Function
 Function dg(i As Integer) As Sketch.DimensionGeometry
 Dim g As New Sketch.DimensionGeometry
 g.Geometry=cg(i).Geometry
 g.AssocType=CType(If(i<0,0,i Mod 4),Sketch.AssocType)
 Return g
 End Function
 Sub rel(t As String,i As Integer,Optional j As Integer=-1)
 Select Case t
 Case "c"
 sk.CreateCoincidentConstraint(cg(i),cg(j))
 Case "t"
 sk.CreateTangentConstraint(cg(i),New Sketch.ConstraintGeometryHelp(),cg(j),New Sketch.ConstraintGeometryHelp())
 Case "m"
 sk.CreateMidpointConstraint(cg(i),cg(j))
 Case "h"
 sk.CreateHorizontalConstraint(cg(i))
 Case "v"
 sk.CreateVerticalConstraint(cg(i))
 Case "r"
 sk.CreateEqualRadiusConstraint(cg(i),cg(j))
 Case "l"
 sk.CreateCollinearConstraint(cg(i),cg(j))
 Case "a","b"
 Dim g As New Sketch.ConstraintGeometry(If(t="a",sk.VerticalAxis,sk.HorizontalAxis),PT.None,0)
 Dim pp=cg(i)
 If j=-2 Then pp.PointType=PT.MidVertex
 sk.CreatePointOnCurveConstraint(pp,g,New Sketch.ConstraintGeometryHelp())
 End Select
 End Sub
 Sub measure(t As String,i As Integer,j As Integer,x As Double,y As Double)
 Dim loc=xyz(x,y)
 Select Case t
 Case "d"
 sk.CreateDiameterDimension(dg(i),loc,Nothing)
 Case "r"
 sk.CreateRadialDimension(dg(i),loc,Nothing)
 Case Else
 sk.CreateDimension(If(t="x",CT.HorizontalDim,CT.VerticalDim),dg(i),dg(j),loc,Nothing)
 End Select
 End Sub
 Sub complete(n As Integer)
 If cv.Count>n Then
 Dim b=p.Sketches.CreateConvertToFromReferenceBuilder()
 b.OutputState=ConvertToFromReferenceBuilder.OutputType.Reference
 For k As Integer=n To cv.Count-1
 b.InputObjects.Add(cv(k))
 Next
 b.Commit()
 b.Destroy()
 End If
 sk.Update()
 Dim dof As Integer
 sk.CalculateStatus()
 Dim state=sk.GetStatus(dof)
 info(state.ToString() & " " & dof)
 Dim style=sk.Preferences
 style.DimensionLabel=Preferences.SketchPreferences.DimensionLabelType.Value
 style.ApplySketchPreferences(0)
 sk.UpdateDimensionDisplay()
 sk.Deactivate(Sketch.ViewReorient.False,Sketch.UpdateLevel.Model)
 sk.Blank()
 info(sk.GetStatus(dof).ToString() & " DOF=" & dof)
 End Sub
 Sub op(t As String,a As Double,b As Double,ParamArray ids() As Integer)
 Dim sec=p.Sections.CreateSection(0.0095,0.01,0.5)
 sec.SetAllowedEntityTypes(Section.AllowTypes.OnlyCurves)
 Dim cc As New List(Of Curve)
 For Each i As Integer In ids
 cc.Add(cv(i))
 Next
 Dim rule=p.ScRuleFactory.CreateRuleCurveDumb(cc.ToArray())
 sec.AddToSection(New SelectionIntentRule(){rule},cc(0),Nothing,Nothing,New Point3d(),Section.Mode.Create,False)
 Dim build As Builder
 If t="T" Then
 Dim tb=p.Features.SheetmetalManager.CreateTabFeatureBuilder(Nothing)
 build=tb
 tb.Section=sec
 tb.Thickness.RightHandSide=Math.Abs(b).ToString(Globalization.CultureInfo.InvariantCulture)
 tb.ThicknessSide=If(b>0,SM.TabBuilder.ThicknessSideOptions.SectionNormalSide,SM.TabBuilder.ThicknessSideOptions.SectionReverseNormalSide)
 ElseIf t="N" Then
 Dim nb=p.Features.SheetmetalManager.CreateNormalCutoutFeatureBuilder(Nothing)
 build=nb
 nb.Section=sec
 nb.TargetBody=solid
 nb.DepthType=SM.NormalCutoutBuilder.DepthTypeOptions.ThroughAll
 nb.DepthSide=SM.NormalCutoutBuilder.DepthSideOptions.Symmetric
 ElseIf t="R" Or t="RC" Or t="RU" Then
 Dim rb=p.Features.CreateRevolveBuilder(Nothing)
 build=rb
 Dim ori=p.Points.CreatePoint(xyz(0,a,If(b=360,0,b)))
 Dim dir=p.Directions.CreateDirection(New Point3d(),dx,SmartObject.UpdateOption.WithinModeling)
 rb.Axis=p.Axes.CreateAxis(ori,dir,SmartObject.UpdateOption.WithinModeling)
 rb.Section=sec
 rb.BooleanOperation.Type=GeometricUtilities.BooleanOperation.BooleanType.Create
 If t<>"R" Then
 rb.BooleanOperation.Type=If(t="RC",GeometricUtilities.BooleanOperation.BooleanType.Subtract,GeometricUtilities.BooleanOperation.BooleanType.Unite)
 rb.BooleanOperation.SetTargetBodies(New Body(){solid})
 End If
 rb.Limits.StartExtend.Value.RightHandSide="0"
 rb.Limits.EndExtend.Value.RightHandSide="360"
 Else
 Dim eb=p.Features.CreateExtrudeBuilder(Nothing)
 build=eb
 eb.Section=sec
 eb.Direction=p.Directions.CreateDirection(New Point3d(),dz,SmartObject.UpdateOption.WithinModeling)
 eb.Limits.StartExtend.Value.RightHandSide=a.ToString(Globalization.CultureInfo.InvariantCulture)
 eb.Limits.EndExtend.Value.RightHandSide=b.ToString(Globalization.CultureInfo.InvariantCulture)
 If t="cs" Then
 eb.Draft.DraftType=GeometricUtilities.SimpleDraft.SimpleDraftType.SimpleFromStart
 eb.Draft.DraftAngle.RightHandSide="-45"
 End If
 If solid IsNot Nothing Then
 eb.BooleanOperation.Type=If(t="-" Or t="cs",GeometricUtilities.BooleanOperation.BooleanType.Subtract,GeometricUtilities.BooleanOperation.BooleanType.Unite)
 eb.BooleanOperation.SetTargetBodies(New Body(){solid})
 End If
 End If
 Try
 Dim feat=DirectCast(build.Commit(),Features.Feature)
 info(feat.GetFeatureName())
 For Each bd As Body In p.Bodies
 If bd.IsSolidBody Then solid=bd
 Next
 If solid Is Nothing Then Throw New Exception("no body")
 Finally
 build.Destroy()
 End Try
 End Sub
 Dim ang As Double=90, spread As Double=0
 Sub upper(stage As Integer)
 Dim a As New List(Of Double)
 Dim best As Double=1000
 For Each e As Edge In solid.GetEdges()
 Dim u,v As Point3d
 e.GetVertices(u,v)
 Dim x=(u.X+v.X)/2,y=(u.Y+v.Y)/2,z=(u.Z+v.Z)/2
 If y<24 Then Continue For
 info("edge " & x & " " & y & " " & z)
 If stage=1 AndAlso Math.Abs(x)<0.001 AndAlso y>35 AndAlso z<best AndAlso Math.Abs(u.X-v.X)>9 Then
 best=z
 a.Clear()
 a.AddRange(New Double(){x,y,z})
 ElseIf stage=2 AndAlso Math.Abs(Math.Abs(x)-5)<0.01 AndAlso Math.Abs(u.Y-v.Y)>10 AndAlso z<4 AndAlso y>44 Then
 a.AddRange(New Double(){x,y,z})
 End If
 Next
 If stage=1 Then
 spread=0
 flange(33-(32-Math.Sqrt(265))*16/Math.Sqrt(265)-18/Math.Sqrt(265),2,False,a.ToArray())
 Else
 ang=90
 spread=-1
 If a.Count<>6 Then Throw New Exception("ear edge selection")
 flange(6,2,False,a.ToArray())
 End If
 End Sub
 Sub flange(h As Double,r As Double,rev As Boolean,ParamArray a() As Double)
 Dim ed As New List(Of Edge)
 For i As Integer=0 To a.Length-1 Step 3
 For Each e As Edge In solid.GetEdges()
 Dim u,v As Point3d
 e.GetVertices(u,v)
 If Math.Abs(u.X+v.X-2*a(i))+Math.Abs(u.Y+v.Y-2*a(i+1))+Math.Abs(u.Z+v.Z-2*a(i+2))<0.0001 Then ed.Add(e)
 Next
 Next
 If ed.Count>1 Then
 For k As Integer=0 To a.Length-1 Step 3
 flange(h,r,rev,a(k),a(k+1),a(k+2))
 Next
 Return
 End If
 If ed.Count*3<>a.Length Then Throw New Exception("edges: " & ed.Count)
 Dim fb=p.Features.SheetmetalManager.CreateAdvancedFlangeBuilder(Nothing)
 Try
 fb.Edges.ReplaceRules(New SelectionIntentRule(){p.ScRuleFactory.CreateRuleEdgeDumb(ed.ToArray())},False)
 fb.Inset=SM.AdvancedFlangeBuilder.Insets.MaterialInside
 fb.LengthReference=SM.AdvancedFlangeBuilder.LengthReferences.Outside
 If ang<>90 Then
 fb.LengthReference=SM.AdvancedFlangeBuilder.LengthReferences.Web
 fb.Inset=SM.AdvancedFlangeBuilder.Insets.BendOutside
 End If
 fb.Length.RightHandSide=h.ToString(Globalization.CultureInfo.InvariantCulture)
 fb.Angle.RightHandSide=ang.ToString(Globalization.CultureInfo.InvariantCulture)
 If spread<0 Then fb.Inset=SM.AdvancedFlangeBuilder.Insets.BendOutside
 If spread>0 Then
 fb.StartAdjustment.RightHandSide=spread.ToString()
 fb.EndAdjustment.RightHandSide=spread.ToString()
 End If
 fb.BendOptions.UseGlobalBendRadius=False
 fb.BendOptions.BendRadius.RightHandSide=r.ToString(Globalization.CultureInfo.InvariantCulture)
 fb.ReverseDirection=rev
 info(DirectCast(fb.Commit(),Features.Feature).GetFeatureName())
 Finally
 fb.Destroy()
 End Try
 Dim box(5) As Double
 NXOpen.UF.UFSession.GetUFSession().Modl.AskBoundingBox(solid.Tag,box)
 info("Flange box " & String.Join(" ",box))
 End Sub
 Sub insert(n As String,x As Double,y As Double,z As Double,ParamArray rot() As Double)
 Dim mat As New Matrix3x3 With {.Xx=1,.Yy=1,.Zz=1}
 If rot.Length=9 Then mat=New Matrix3x3 With {.Xx=rot(0),.Xy=rot(1),.Xz=rot(2),.Yx=rot(3),.Yy=rot(4),.Yz=rot(5),.Zx=rot(6),.Zy=rot(7),.Zz=rot(8)}
 Dim st As PartLoadStatus=Nothing
 Dim c=p.ComponentAssembly.AddComponent(Path.Combine(folder,n & ".prt"),"Entire Part",n,New Point3d(x,y,z),mat,-1,st)
 Using st
 If st.NumberUnloadedParts<>0 Then Throw New Exception("load")
 End Using
 Dim pos=p.ComponentAssembly.Positioner
 pos.ClearNetwork()
 pos.BeginAssemblyConstraints()
 Dim net=pos.EstablishNetwork()
 Dim link=pos.CreateConstraint(True)
 link.ConstraintType=If(base Is Nothing,Constraint.Type.Fix,Constraint.Type.Bond)
 link.CreateConstraintReference(c,c,False,False,False)
 If base Is Nothing Then
 base=c
 Else
 link.CreateConstraintReference(base,base,False,False,False)
 End If
 net.Solve()
 net.ApplyToModel()
 info(n & " " & link.GetConstraintStatus().ToString())
 pos.ClearNetwork()
 pos.EndAssemblyConstraints()
 End Sub
 Public Sub Main()
 Try
 runModel()
 info("BUILD_OK")
 Catch ex As Exception
 info(ex.ToString())
 End Try
 End Sub
 Sub runModel()
beginPart("Основание")
draw(0)
geom(-60,-15,-40,-15)
geom(-40,-15,-40,-30)
geom(-40,-30,40,-30)
geom(40,-30,40,-15)
geom(40,-15,60,-15)
geom(60,-15,60,15)
geom(60,15,40,15)
geom(40,15,40,30)
geom(40,30,-40,30)
geom(-40,30,-40,15)
geom(-40,15,-60,15)
geom(-60,15,-60,-15)
geom(-50,0,4)
geom(50,0,4)
geom(-18.0,-15.0,18.0,-15.0)
geom(18.0,-15.0,19.414213562,-14.414213562,20.0,-13.0)
geom(20.0,-13.0,20.0,13.0)
geom(20.0,13.0,19.414213562,14.414213562,18.0,15.0)
geom(18.0,15.0,-18.0,15.0)
geom(-18.0,15.0,-19.414213562,14.414213562,-20.0,13.0)
geom(-20.0,13.0,-20.0,-13.0)
geom(-20.0,-13.0,-19.414213562,-14.414213562,-18.0,-15.0)
geom(-18.0,-15.0,-18.0,15.0)
geom(-18.0,-15.0,-18.0,13.0)
geom(-18.0,-15.0,-18.0,-13.0)
geom(18.0,-15.0,18.0,-13.0)
geom(18.0,-15.0,18.0,13.0)
geom(18.0,-15.0,18.0,15.0)
geom(20.0,-13.0,-20.0,-13.0)
geom(-40,-15,40,-15)
geom(-50,0,50,0)
geom(-60,-15,60,-15)
geom(18.0,-13.0,20.0,-13.0)
geom(18.0,-13.0,-20.0,-13.0)
geom(18.0,-13.0,-18.0,-13.0)
geom(20.0,13.0,18.0,13.0)
geom(20.0,13.0,-18.0,13.0)
geom(20.0,13.0,-20.0,13.0)
geom(18.0,-13.0,18.0,13.0)
geom(-40,-30,-40,30)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",33,30)
rel("c",37,34)
rel("c",41,38)
rel("c",45,42)
rel("c",46,1)
rel("c",61,58)
rel("c",65,62)
rel("c",69,66)
rel("c",73,70)
rel("c",77,74)
rel("c",81,78)
rel("c",85,82)
rel("c",86,57)
rel("c",89,57)
rel("c",90,74)
rel("c",93,57)
rel("c",94,79)
rel("c",97,57)
rel("c",98,87)
rel("c",101,58)
rel("c",102,63)
rel("c",105,58)
rel("c",106,71)
rel("c",109,58)
rel("c",110,70)
rel("c",113,62)
rel("c",114,82)
rel("c",117,2)
rel("c",118,14)
rel("c",121,51)
rel("c",122,55)
rel("c",125,1)
rel("c",126,18)
rel("c",129,63)
rel("c",130,62)
rel("c",133,63)
rel("c",134,82)
rel("c",137,63)
rel("c",138,87)
rel("c",141,66)
rel("c",142,71)
rel("c",145,66)
rel("c",146,79)
rel("c",149,66)
rel("c",150,78)
rel("c",153,63)
rel("c",154,71)
rel("c",157,6)
rel("c",158,34)
rel("h",0)
rel("v",4)
rel("h",8)
rel("v",12)
rel("l",16,0)
rel("v",20)
rel("h",24)
rel("l",28,12)
rel("h",32)
rel("l",36,4)
rel("l",40,24)
rel("v",44)
rel("r",52,48)
rel("l",56,0)
rel("v",64)
rel("r",68,60)
rel("l",72,24)
rel("r",76,60)
rel("v",80)
rel("r",84,60)
rel("v",88)
rel("v",92)
rel("v",100)
rel("v",108)
rel("a",56,-2)
rel("a",116,-2)
rel("a",120,-2)
rel("a",124,-2)
rel("h",120)
rel("b",51)
rel("h",128)
rel("h",132)
rel("h",140)
rel("h",148)
rel("b",152,-2)
rel("b",156,-2)
measure("d",48,0,-38,12)
measure("r",60,0,26.485281374,-21.485281374)
measure("x",57,58,0.0,40)
measure("x",2,10,0.0,56)
measure("x",51,55,0.0,64)
measure("x",42,18,0.0,72)
measure("y",63,66,70,0.0)
measure("y",6,30,86,0.0)
complete(22)
op("T",0,6,0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21)
flange(47,6,0,0,-30,6)
flange(47,6,0,0,30,6)
draw(3)
geom(-25,40,4.5)
geom(25,40,4.5)
geom(-43,30,-32,30)
geom(-32,30,-32,40)
geom(-18,40,-25,47,-32,40)
geom(-18,40,-18,30)
geom(-18,30,18,30)
geom(18,30,18,40)
geom(32,40,25,47,18,40)
geom(32,40,32,30)
geom(32,30,43,30)
geom(43,30,43,51)
geom(43,51,-43,51)
geom(-43,51,-43,30)
geom(-18,40,18,40)
geom(-25,40,25,40)
geom(-32,30,32,30)
geom(-43,30,43,30)
geom(-25,40,-32,40)
geom(-25,40,-18,40)
geom(-25,40,18,40)
geom(-25,40,32,40)
geom(0,0,-25,40)
rel("c",13,10)
rel("c",19,3)
rel("c",18,14)
rel("c",21,17)
rel("c",25,22)
rel("c",29,26)
rel("c",35,7)
rel("c",34,30)
rel("c",37,33)
rel("c",41,38)
rel("c",45,42)
rel("c",49,46)
rel("c",53,50)
rel("c",54,9)
rel("c",57,17)
rel("c",58,30)
rel("c",61,3)
rel("c",62,7)
rel("c",65,10)
rel("c",66,38)
rel("c",69,9)
rel("c",70,42)
rel("c",73,3)
rel("c",74,14)
rel("c",77,3)
rel("c",78,17)
rel("c",81,3)
rel("c",82,30)
rel("c",85,3)
rel("c",86,33)
rel("c",89,-1)
rel("c",90,3)
rel("r",4,0)
rel("h",8)
rel("v",12)
rel("v",20)
rel("l",24,8)
rel("v",28)
rel("r",32,16)
rel("v",36)
rel("l",40,8)
rel("v",44)
rel("h",48)
rel("v",52)
rel("a",56,-2)
rel("a",68,-2)
rel("h",60)
rel("h",72)
rel("h",76)
rel("h",80)
rel("h",84)
measure("d",0,0,-12.5,52.5)
measure("r",16,0,-25.0,57.0)
measure("x",17,26,0.0,61)
measure("x",50,42,0.0,85)
measure("y",89,9,53,15.0)
measure("y",9,3,61,35.0)
measure("y",3,46,69,45.5)
complete(14)
op("N",0,0,0,1,2,3,4,5,6,7,8,9,10,11,12,13)
finish()
beginPart("Каркас")
draw(0)
geom(-60,-15,-40,-15)
geom(-40,-15,-40,-30)
geom(-40,-30,40,-30)
geom(40,-30,40,-15)
geom(40,-15,60,-15)
geom(60,-15,60,15)
geom(60,15,40,15)
geom(40,15,40,30)
geom(40,30,-40,30)
geom(-40,30,-40,15)
geom(-40,15,-60,15)
geom(-60,15,-60,-15)
geom(-50,0,4.5)
geom(50,0,4.5)
geom(-20,-15,20,-15)
geom(20,-15,20,15)
geom(20,15,-20,15)
geom(-20,15,-20,-15)
geom(-40,-15,40,-15)
geom(-50,0,50,0)
geom(-60,-15,60,-15)
geom(-40,-30,-40,30)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",33,30)
rel("c",37,34)
rel("c",41,38)
rel("c",45,42)
rel("c",46,1)
rel("c",61,58)
rel("c",65,62)
rel("c",69,66)
rel("c",70,57)
rel("c",73,2)
rel("c",74,14)
rel("c",77,51)
rel("c",78,55)
rel("c",81,1)
rel("c",82,18)
rel("c",85,6)
rel("c",86,34)
rel("h",0)
rel("v",4)
rel("h",8)
rel("v",12)
rel("l",16,0)
rel("v",20)
rel("h",24)
rel("l",28,12)
rel("h",32)
rel("l",36,4)
rel("l",40,24)
rel("v",44)
rel("r",52,48)
rel("l",56,0)
rel("v",60)
rel("l",64,24)
rel("v",68)
rel("a",56,-2)
rel("a",72,-2)
rel("a",76,-2)
rel("a",80,-2)
rel("h",76)
rel("b",51)
rel("b",44,-2)
rel("b",84,-2)
measure("d",48,0,-37.5,12.5)
measure("x",66,58,0.0,40)
measure("x",2,10,0.0,48)
measure("x",51,55,0.0,56)
measure("x",42,18,0.0,64)
measure("y",1,22,70,0.0)
measure("y",6,30,78,0.0)
complete(18)
op("T",0,6,0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17)
flange(75,6,0,0,-30,6)
flange(75,6,0,0,30,6)
draw(3)
geom(0,60,6.5)
geom(-44,24,-25.175313634,24)
geom(-25.175313634,24,-14.488887394,63.882285677)
geom(14.488887394,63.882285677,0,75,-14.488887394,63.882285677)
geom(14.488887394,63.882285677,25.175313634,24)
geom(25.175313634,24,44,24)
geom(44,24,44,80)
geom(44,80,-44,80)
geom(-44,80,-44,24)
geom(-14.488887394,63.882285677,14.488887394,63.882285677)
geom(-25.175313634,24,25.175313634,24)
geom(-44,24,44,24)
geom(0,0,0,60)
rel("c",9,6)
rel("c",15,3)
rel("c",14,10)
rel("c",17,13)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",33,30)
rel("c",34,5)
rel("c",37,10)
rel("c",38,13)
rel("c",41,6)
rel("c",42,18)
rel("c",45,5)
rel("c",46,22)
rel("c",49,-1)
rel("c",50,3)
rel("h",4)
rel("l",20,4)
rel("v",24)
rel("h",28)
rel("v",32)
rel("a",3)
rel("t",8,12)
rel("t",12,16)
rel("a",40,-2)
rel("a",44,-2)
measure("d",0,0,14.5,74.5)
measure("r",12,0,0.0,85.0)
measure("x",6,18,0.0,98)
measure("x",30,22,0.0,106)
measure("y",49,5,54,12.0)
measure("y",5,3,62,42.0)
measure("y",10,26,78,71.941142838)
complete(9)
op("N",0,0,0,1,2,3,4,5,6,7,8)
finish()
beginPart("Втулка")
draw(0)
geom(0,6.5,0,16)
geom(0,16,6,16)
geom(6,16,6,17)
geom(6,17,14,17)
geom(14,17,14,16)
geom(14,16,32,16)
geom(32,16,32,17)
geom(32,17,40,17)
geom(40,17,40,16)
geom(40,16,46,16)
geom(46,16,46,6.5)
geom(46,6.5,0,6.5)
geom(0,0,0,6.5)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",33,30)
rel("c",37,34)
rel("c",41,38)
rel("c",45,42)
rel("c",46,1)
rel("c",49,-1)
rel("c",50,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("v",16)
rel("l",20,4)
rel("v",24)
rel("l",28,12)
rel("v",32)
rel("l",36,4)
rel("v",40)
rel("h",44)
rel("a",1)
measure("x",1,6,3.0,27)
measure("x",6,14,10.0,35)
measure("x",14,22,23.0,43)
measure("x",22,30,36.0,51)
measure("x",30,38,43.0,59)
measure("y",49,42,56,3.25)
measure("y",42,2,64,11.25)
measure("y",2,10,72,16.5)
complete(12)
op("R",0,360,0,1,2,3,4,5,6,7,8,9,10,11)
finish()
beginPart("")
insert("Основание",0,0,0)
insert("Каркас",0,0,0,1,0,0,0,-1,0,0,0,-1)
insert("Втулка",0,-23,-60,0,1,0,0,0,1,1,0,0)
finish()
 End Sub
End Module
