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
geom(0,20,0,40)
geom(0,40,10,40)
geom(10,40,10,25)
geom(10,25,120,25)
geom(120,25,120,20)
geom(120,20,0,20)
geom(0,0,0,20)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",22,1)
rel("c",25,-1)
rel("c",26,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("v",16)
rel("h",20)
rel("a",1)
measure("x",1,6,5.0,50)
measure("x",6,14,65.0,58)
measure("y",25,18,130,10.0)
measure("y",18,10,138,22.5)
measure("y",10,2,146,32.5)
complete(6)
op("R",0,360,0,1,2,3,4,5)
draw(1)
geom(30,0,4.0)
geom(-30,0,4.0)
geom(0,30,4.0)
geom(0,-30,4.0)
geom(0,30,0,-30)
geom(30,0,-30,0)
rel("c",17,11)
rel("c",18,15)
rel("c",21,3)
rel("c",22,7)
rel("r",4,0)
rel("r",8,0)
rel("r",12,0)
rel("v",16)
rel("a",11)
rel("a",20,-2)
rel("h",20)
rel("b",3)
rel("b",16,-2)
measure("d",0,0,42.0,12.0)
measure("x",7,3,0.0,40)
measure("y",15,11,40,0.0)
complete(4)
op("-",0,10,0,1,2,3)
draw(1)
geom(-22.5,-30.0,22.5,-30.0)
geom(22.5,-30.0,27.803300859,-27.803300859,30.0,-22.5)
geom(30.0,-22.5,30.0,22.5)
geom(30.0,22.5,27.803300859,27.803300859,22.5,30.0)
geom(22.5,30.0,-22.5,30.0)
geom(-22.5,30.0,-27.803300859,27.803300859,-30.0,22.5)
geom(-30.0,22.5,-30.0,-22.5)
geom(-30.0,-22.5,-27.803300859,-27.803300859,-22.5,-30.0)
geom(0,0,20)
geom(-22.5,-22.5,4.5)
geom(-22.5,22.5,4.5)
geom(22.5,-22.5,4.5)
geom(22.5,22.5,4.5)
geom(-22.5,-30.0,-22.5,30.0)
geom(-22.5,-30.0,-22.5,22.5)
geom(-22.5,-30.0,-22.5,-22.5)
geom(22.5,-30.0,22.5,-22.5)
geom(22.5,-30.0,22.5,22.5)
geom(22.5,-30.0,22.5,30.0)
geom(30.0,-22.5,-30.0,-22.5)
geom(22.5,-22.5,30.0,-22.5)
geom(22.5,-22.5,-30.0,-22.5)
geom(22.5,-22.5,-22.5,-22.5)
geom(30.0,22.5,22.5,22.5)
geom(30.0,22.5,-22.5,22.5)
geom(30.0,22.5,-30.0,22.5)
geom(22.5,-22.5,22.5,22.5)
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
measure("r",4,0,34.874368671,-34.874368671)
measure("d",32,0,28,28)
measure("d",36,0,-10.0,-10.0)
measure("x",1,2,0.0,40.0)
measure("y",7,10,40.0,0.0)
complete(13)
op("+",110,120,0,1,2,3,4,5,6,7,8,9,10,11,12)
draw(0)
geom(85,0,16)
geom(0,0,85,0)
rel("c",5,-1)
rel("c",6,3)
rel("b",3)
measure("d",0,0,109,24)
measure("x",5,3,42.5,10)
complete(1)
op("+",20,42,0)
draw(0)
geom(85,0,27)
geom(0,0,85,0)
rel("c",5,-1)
rel("c",6,3)
rel("b",3)
measure("d",0,0,120,35)
measure("x",5,3,42.5,10)
complete(1)
op("+",42,50,0)
draw(0)
geom(85,0,10)
geom(85,0,15)
geom(106,0,3.0)
geom(64,0,3.0)
geom(85,21,3.0)
geom(85,-21,3.0)
geom(85,0,85,21)
geom(85,0,85,-21)
geom(85,0,106,0)
geom(85,0,64,0)
geom(85,21,85,-21)
geom(0,0,85,0)
rel("c",7,3)
rel("c",25,3)
rel("c",26,19)
rel("c",29,3)
rel("c",30,23)
rel("c",33,3)
rel("c",34,11)
rel("c",37,3)
rel("c",38,15)
rel("c",41,19)
rel("c",42,23)
rel("c",45,-1)
rel("c",46,3)
rel("r",12,8)
rel("r",16,8)
rel("r",20,8)
rel("v",24)
rel("v",28)
rel("h",32)
rel("h",36)
rel("b",3)
rel("b",40,-2)
measure("d",0,0,103,18)
measure("d",4,0,108,23)
measure("d",8,0,117.0,11.0)
measure("x",45,15,32.0,31)
measure("x",15,3,74.5,39)
measure("x",3,11,95.5,47)
measure("y",23,19,116,0.0)
complete(6)
op("-",0,50,0)
op("-",46,50,1)
op("-",42,50,2,3,4,5)
finish()
beginPart("Фланец")
draw(0)
geom(0,8,0,40)
geom(0,40,10,40)
geom(10,40,10,19)
geom(10,19,27,19)
geom(27,19,30,16)
geom(30,16,30,12.5)
geom(30,12.5,14,12.5)
geom(14,12.5,14,8)
geom(14,8,0,8)
geom(0,0,0,8)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",33,30)
rel("c",34,1)
rel("c",37,-1)
rel("c",38,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("v",20)
rel("h",24)
rel("v",28)
rel("h",32)
rel("a",1)
measure("x",1,6,5.0,50)
measure("x",6,26,12.0,58)
measure("x",26,14,20.5,66)
measure("x",14,18,28.5,74)
measure("y",37,30,40,4.0)
measure("y",30,22,48,10.25)
measure("y",22,18,56,14.25)
measure("y",18,10,64,17.5)
measure("y",10,2,72,29.5)
complete(9)
op("R",0,360,0,1,2,3,4,5,6,7,8)
draw(1)
geom(30,0,4.5)
geom(-30,0,4.5)
geom(0,30,4.5)
geom(0,-30,4.5)
geom(30,0,7.5)
geom(-30,0,7.5)
geom(0,30,7.5)
geom(0,-30,7.5)
geom(0,30,0,-30)
geom(30,0,-30,0)
rel("c",19,3)
rel("c",23,7)
rel("c",27,11)
rel("c",31,15)
rel("c",33,11)
rel("c",34,15)
rel("c",37,3)
rel("c",38,7)
rel("r",4,0)
rel("r",8,0)
rel("r",12,0)
rel("r",20,16)
rel("r",24,16)
rel("r",28,16)
rel("v",32)
rel("a",11)
rel("a",36,-2)
rel("h",36)
rel("b",3)
rel("b",32,-2)
measure("d",0,0,42.5,12.5)
measure("d",16,0,45.5,15.5)
measure("x",7,3,0.0,40)
measure("y",15,11,40,0.0)
complete(8)
op("-",0,10,0,1,2,3)
op("-",0,6,4,5,6,7)
finish()
beginPart("Поршень")
draw(0)
geom(0,0,0,5)
geom(0,5,1,6)
geom(1,6,20,6)
geom(20,6,22,8)
geom(22,8,90,8)
geom(90,8,90,18)
geom(90,18,91,19)
geom(91,19,93.7,19)
geom(93.7,19,93.7,17)
geom(93.7,17,97,17)
geom(97,17,97,19)
geom(97,19,99,19)
geom(99,19,100,18)
geom(100,18,100,0)
geom(100,0,0,0)
geom(90,18,100,18)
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
rel("c",49,46)
rel("c",53,50)
rel("c",57,54)
rel("c",58,1)
rel("c",1,-1)
rel("c",61,22)
rel("c",62,50)
rel("v",0)
rel("h",8)
rel("h",16)
rel("v",20)
rel("h",28)
rel("v",32)
rel("h",36)
rel("v",40)
rel("l",44,28)
rel("v",52)
rel("h",56)
rel("h",60)
measure("x",1,6,0.5,29)
measure("x",6,10,10.5,37)
measure("x",10,14,21.0,45)
measure("x",14,18,56.0,53)
measure("x",18,26,90.5,61)
measure("x",26,30,92.35,69)
measure("x",30,38,95.35,77)
measure("x",38,46,98.0,85)
measure("x",46,50,99.5,93)
measure("y",54,2,110,2.5)
measure("y",2,6,118,5.5)
measure("y",6,14,126,7.0)
measure("y",14,34,134,12.5)
measure("y",34,22,142,17.5)
measure("y",22,26,150,18.5)
complete(15)
op("R",0,360,0,1,2,3,4,5,6,7,8,9,10,11,12,13,14)
draw(0)
geom(6,0,2.5)
geom(0,0,6,0)
rel("c",5,-1)
rel("c",6,3)
rel("b",3)
measure("d",0,0,16.5,10.5)
measure("x",5,3,3.0,10)
complete(1)
op("-",-8,8,0)
finish()
beginPart("Кольцо")
draw(0)
geom(0,17.75,1.25)
geom(0,0,0,17.75)
rel("c",5,-1)
rel("c",6,3)
rel("a",3)
measure("d",0,0,9.25,27.0)
measure("y",5,3,10,8.875)
complete(1)
op("R",0,360,0)
finish()
beginPart("")
insert("Корпус",0,0,0)
insert("Фланец",-10,0,0)
insert("Поршень",-70,0,0)
insert("Кольцо",25.35,0,0)
finish()
 End Sub
End Module
