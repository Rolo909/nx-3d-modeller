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
beginPart("Корпус")
draw(0)
geom(-54,-27,54,-27)
geom(54,-27,54,27)
geom(54,27,-54,27)
geom(-54,27,-54,-27)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("h",0)
rel("v",4)
rel("h",8)
rel("v",12)
rel("a",0,-2)
rel("b",12,-2)
measure("x",10,2,0.0,37)
measure("y",1,6,64,0.0)
complete(4)
op("+",0,35,0,1,2,3)
draw(0)
geom(-42.0,-54.0,42.0,-54.0)
geom(42.0,-54.0,50.485281374,-50.485281374,54.0,-42.0)
geom(54.0,-42.0,54.0,42.0)
geom(54.0,42.0,50.485281374,50.485281374,42.0,54.0)
geom(42.0,54.0,-42.0,54.0)
geom(-42.0,54.0,-50.485281374,50.485281374,-54.0,42.0)
geom(-54.0,42.0,-54.0,-42.0)
geom(-54.0,-42.0,-50.485281374,-50.485281374,-42.0,-54.0)
geom(-42,-42,4.0)
geom(-42,42,4.0)
geom(42,-42,4.0)
geom(42,42,4.0)
geom(-42.0,-54.0,-42.0,54.0)
geom(-42.0,-54.0,-42.0,42.0)
geom(-42.0,-54.0,-42.0,-42.0)
geom(42.0,-54.0,42.0,-42.0)
geom(42.0,-54.0,42.0,42.0)
geom(42.0,-54.0,42.0,54.0)
geom(54.0,-42.0,-54.0,-42.0)
geom(42.0,-42.0,54.0,-42.0)
geom(42.0,-42.0,-54.0,-42.0)
geom(42.0,-42.0,-42.0,-42.0)
geom(54.0,42.0,42.0,42.0)
geom(54.0,42.0,-42.0,42.0)
geom(54.0,42.0,-54.0,42.0)
geom(42.0,-42.0,42.0,42.0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",35,31)
rel("c",39,23)
rel("c",43,7)
rel("c",47,15)
rel("c",49,1)
rel("c",50,18)
rel("c",53,1)
rel("c",54,23)
rel("c",57,1)
rel("c",58,31)
rel("c",61,2)
rel("c",62,7)
rel("c",65,2)
rel("c",66,15)
rel("c",69,2)
rel("c",70,14)
rel("c",73,6)
rel("c",74,26)
rel("c",77,7)
rel("c",78,6)
rel("c",81,7)
rel("c",82,26)
rel("c",85,7)
rel("c",86,31)
rel("c",89,10)
rel("c",90,15)
rel("c",93,10)
rel("c",94,23)
rel("c",97,10)
rel("c",98,22)
rel("c",101,7)
rel("c",102,15)
rel("h",0)
rel("v",8)
rel("r",12,4)
rel("h",16)
rel("r",20,4)
rel("v",24)
rel("r",28,4)
rel("r",36,32)
rel("r",40,32)
rel("r",44,32)
rel("v",48)
rel("v",52)
rel("v",60)
rel("v",68)
rel("a",0,-2)
rel("h",76)
rel("h",80)
rel("h",88)
rel("h",96)
rel("b",100,-2)
measure("r",4,0,57.556349186,-57.556349186)
measure("d",32,0,-30.0,-30.0)
measure("x",1,2,0.0,64.0)
measure("y",7,10,64.0,0.0)
complete(12)
op("+",35,50,0,1,2,3,4,5,6,7,8,9,10,11)
draw(0)
geom(0,0,43)
rel("c",3,-1)
measure("d",0,0,51,51)
complete(1)
op("+",50,60,0)
draw(0)
geom(0,0,36)
rel("c",3,-1)
measure("d",0,0,44,44)
complete(1)
op("-",48,60,0)
draw(0)
geom(-32.249030993,-16,32.249030993,-16)
geom(32.249030993,-16,36,0,32.249030993,16)
geom(32.249030993,16,-32.249030993,16)
geom(-32.249030993,16,-36,0,-32.249030993,-16)
geom(-32.249030993,-16,-32.249030993,16)
geom(32.249030993,-16,32.249030993,16)
rel("c",5,2)
rel("c",9,6)
rel("c",15,7)
rel("c",13,10)
rel("c",14,1)
rel("c",7,-1)
rel("c",17,1)
rel("c",18,10)
rel("c",21,2)
rel("c",22,6)
rel("h",0)
rel("h",8)
rel("r",12,4)
rel("v",16)
measure("r",4,0,46.0,0.0)
measure("x",1,2,0.0,26)
complete(4)
op("-",25,48,0,1,2,3)
draw(0)
geom(-20,0,4)
geom(20,0,4)
geom(-20,0,20,0)
rel("c",9,3)
rel("c",10,7)
rel("r",4,0)
rel("a",8,-2)
rel("h",8)
rel("b",3)
measure("d",0,0,-8,12)
measure("x",3,7,0.0,10)
complete(2)
op("-",0,25,0,1)
finish()
beginPart("Крышка")
draw(0)
geom(-42.0,-54.0,42.0,-54.0)
geom(42.0,-54.0,50.485281374,-50.485281374,54.0,-42.0)
geom(54.0,-42.0,54.0,42.0)
geom(54.0,42.0,50.485281374,50.485281374,42.0,54.0)
geom(42.0,54.0,-42.0,54.0)
geom(-42.0,54.0,-50.485281374,50.485281374,-54.0,42.0)
geom(-54.0,42.0,-54.0,-42.0)
geom(-54.0,-42.0,-50.485281374,-50.485281374,-42.0,-54.0)
geom(0,0,43)
geom(-42,-42,4.5)
geom(-42,42,4.5)
geom(42,-42,4.5)
geom(42,42,4.5)
geom(-42.0,-54.0,-42.0,54.0)
geom(-42.0,-54.0,-42.0,42.0)
geom(-42.0,-54.0,-42.0,-42.0)
geom(42.0,-54.0,42.0,-42.0)
geom(42.0,-54.0,42.0,42.0)
geom(42.0,-54.0,42.0,54.0)
geom(54.0,-42.0,-54.0,-42.0)
geom(42.0,-42.0,54.0,-42.0)
geom(42.0,-42.0,-54.0,-42.0)
geom(42.0,-42.0,-42.0,-42.0)
geom(54.0,42.0,42.0,42.0)
geom(54.0,42.0,-42.0,42.0)
geom(54.0,42.0,-54.0,42.0)
geom(42.0,-42.0,42.0,42.0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",39,31)
rel("c",43,23)
rel("c",47,7)
rel("c",51,15)
rel("c",35,-1)
rel("c",53,1)
rel("c",54,18)
rel("c",57,1)
rel("c",58,23)
rel("c",61,1)
rel("c",62,31)
rel("c",65,2)
rel("c",66,7)
rel("c",69,2)
rel("c",70,15)
rel("c",73,2)
rel("c",74,14)
rel("c",77,6)
rel("c",78,26)
rel("c",81,7)
rel("c",82,6)
rel("c",85,7)
rel("c",86,26)
rel("c",89,7)
rel("c",90,31)
rel("c",93,10)
rel("c",94,15)
rel("c",97,10)
rel("c",98,23)
rel("c",101,10)
rel("c",102,22)
rel("c",105,7)
rel("c",106,15)
rel("h",0)
rel("v",8)
rel("r",12,4)
rel("h",16)
rel("r",20,4)
rel("v",24)
rel("r",28,4)
rel("r",40,36)
rel("r",44,36)
rel("r",48,36)
rel("v",52)
rel("v",56)
rel("v",64)
rel("v",72)
rel("a",0,-2)
rel("h",80)
rel("h",84)
rel("h",92)
rel("h",100)
rel("b",104,-2)
measure("r",4,0,57.556349186,-57.556349186)
measure("d",32,0,51,51)
measure("d",36,0,-29.5,-29.5)
measure("x",1,2,0.0,64.0)
measure("y",7,10,64.0,0.0)
complete(13)
op("+",0,10,0,1,2,3,4,5,6,7,8,9,10,11,12)
draw(2)
geom(10,43,10,49)
geom(10,49,30,49)
geom(30,49,30,0)
geom(30,0,24,0)
geom(24,0,24,41)
geom(24,41,23.414213562,42.414213562,22,43)
geom(22,43,10,43)
geom(22,41,22,43)
geom(24,41,22,41)
geom(0,0,10,43)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",26,1)
rel("c",29,23)
rel("c",30,22)
rel("c",33,18)
rel("c",34,23)
rel("c",37,-1)
rel("c",38,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("v",16)
rel("h",24)
rel("v",28)
rel("b",10)
rel("h",32)
measure("r",20,0,30.485281374,49.485281374)
measure("x",37,1,5.0,59)
measure("x",1,23,16.0,67)
measure("x",14,6,27.0,83)
measure("y",10,18,40,20.5)
measure("y",22,2,56,46.0)
complete(7)
op("RU",0,360,0,1,2,3,4,5,6)
draw(2)
geom(6.25,-37.5,10,-33.75)
geom(10,-33.75,10,-37.5)
geom(10,-37.5,6.25,-37.5)
geom(0,0,6.25,-37.5)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",4)
rel("h",8)
measure("x",13,1,3.125,-23.75)
measure("x",1,2,8.125,-15.75)
measure("y",13,2,20,-16.875)
measure("y",2,6,28,-35.625)
complete(3)
op("RC",-42,-42,0,1,2)
draw(2)
geom(6.25,-37.5,10,-33.75)
geom(10,-33.75,10,-37.5)
geom(10,-37.5,6.25,-37.5)
geom(0,0,6.25,-37.5)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",4)
rel("h",8)
measure("x",13,1,3.125,-23.75)
measure("x",1,2,8.125,-15.75)
measure("y",13,2,20,-16.875)
measure("y",2,6,28,-35.625)
complete(3)
op("RC",-42,42,0,1,2)
draw(2)
geom(6.25,46.5,10,50.25)
geom(10,50.25,10,46.5)
geom(10,46.5,6.25,46.5)
geom(0,0,6.25,46.5)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",4)
rel("h",8)
measure("x",13,1,3.125,60.25)
measure("x",1,2,8.125,68.25)
measure("y",13,6,20,23.25)
measure("y",6,2,28,48.375)
complete(3)
op("RC",42,-42,0,1,2)
draw(2)
geom(6.25,46.5,10,50.25)
geom(10,50.25,10,46.5)
geom(10,46.5,6.25,46.5)
geom(0,0,6.25,46.5)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",4)
rel("h",8)
measure("x",13,1,3.125,60.25)
measure("x",1,2,8.125,68.25)
measure("y",13,6,20,23.25)
measure("y",6,2,28,48.375)
complete(3)
op("RC",42,42,0,1,2)
finish()
beginPart("Скоба")
draw(0)
geom(-12,-15,12,-15)
geom(12,-15,12,15)
geom(12,15,-12,15)
geom(-12,15,-12,-15)
geom(0,0,4.5)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("c",19,-1)
rel("h",0)
rel("v",4)
rel("h",8)
rel("v",12)
rel("a",0,-2)
rel("b",12,-2)
measure("d",16,0,12.5,12.5)
measure("x",10,2,0.0,25)
measure("y",1,6,22,0.0)
complete(5)
op("T",0,4,0,1,2,3,4)
flange(40,4,0,0,15,4)
flange(40,4,0,0,-15,4)
flange(10,4,0,0,11,40)
flange(10,4,0,0,-11,40)
finish()
beginPart("")
insert("Корпус",0,0,0)
insert("Крышка",0,0,50)
insert("Скоба",20,0,25)
insert("Скоба",-20,0,25)
finish()
 End Sub
End Module
