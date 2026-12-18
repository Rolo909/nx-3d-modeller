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
 Sub draw(k As Integer)
 planeId=k
 Dim vx As New Vector3d(1,0,0),vy As New Vector3d(0,1,0),vz As New Vector3d(0,0,1)
 dx=If(k=1,vy,If(k=2,vz,vx))
 dy=If(k=0,vy,If(k=2,vx,vz))
 dz=If(k=0,vz,If(k=1,vx,If(k=2,vy,New Vector3d(0,-1,0))))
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
 ElseIf stage=2 AndAlso Math.Abs(Math.Abs(x)-9)<0.01 AndAlso Math.Abs(u.Y-v.Y)>10 AndAlso z<4 Then
 a.AddRange(New Double(){x,y,z})
 End If
 Next
 If stage=1 Then
 spread=4
 flange(17,2,False,a.ToArray())
 Else
 ang=90
 spread=0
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
 If spread<>0 Then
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
beginPart("Крышка")
draw(0)
geom(0,10,0,25)
geom(0,25,33,32.5)
geom(33,32.5,33,40)
geom(33,40,40,40)
geom(40,40,40,28)
geom(40,28,28,20)
geom(28,20,7,20)
geom(7,20,7,10)
geom(7,10,0,10)
geom(0,0,0,10)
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
rel("v",8)
rel("h",12)
rel("v",16)
rel("h",24)
rel("v",28)
rel("h",32)
rel("a",1)
measure("x",1,26,3.5,50)
measure("x",26,22,17.5,58)
measure("x",22,6,30.5,66)
measure("x",6,14,36.5,74)
measure("y",37,30,50,5.0)
measure("y",30,22,58,15.0)
measure("y",22,2,66,22.5)
measure("y",2,18,74,26.5)
measure("y",18,6,82,30.25)
measure("y",6,10,90,36.25)
complete(9)
op("R",0,360,0,1,2,3,4,5,6,7,8)
draw(1)
geom(-50,-33.166247904,0,-60,50,-33.166247904)
geom(50,-33.166247904,50,33.166247904)
geom(50,33.166247904,0,60,-50,33.166247904)
geom(-50,33.166247904,-50,-33.166247904)
geom(0,0,40)
geom(-35.355339059,-35.355339059,4.5)
geom(-35.355339059,35.355339059,4.5)
geom(35.355339059,-35.355339059,4.5)
geom(35.355339059,35.355339059,4.5)
geom(-35.355339059,-35.355339059,-35.355339059,35.355339059)
geom(35.355339059,-35.355339059,35.355339059,35.355339059)
geom(-35.355339059,-35.355339059,35.355339059,-35.355339059)
geom(-50,-33.166247904,50,-33.166247904)
geom(50,33.166247904,-50,33.166247904)
geom(-35.355339059,35.355339059,35.355339059,35.355339059)
rel("c",5,2)
rel("c",11,3)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("c",19,3)
rel("c",3,-1)
rel("c",37,23)
rel("c",38,27)
rel("c",41,31)
rel("c",42,35)
rel("c",45,23)
rel("c",46,31)
rel("c",49,1)
rel("c",50,2)
rel("c",53,6)
rel("c",54,10)
rel("c",57,27)
rel("c",58,35)
rel("v",4)
rel("r",8,0)
rel("v",12)
rel("r",24,20)
rel("r",28,20)
rel("r",32,20)
rel("v",36)
rel("v",40)
rel("a",44,-2)
rel("a",48,-2)
rel("h",44)
rel("h",56)
rel("b",36,-2)
measure("r",0,0,0.0,-70.0)
measure("d",16,0,48,48)
measure("d",20,0,-22.855339059,-22.855339059)
measure("x",10,6,0,55.166247904)
measure("x",23,31,0.0,45.355339059)
measure("y",23,27,68,0.0)
complete(9)
op("+",33,45,0,1,2,3,4,5,6,7,8)
finish()
beginPart("Фланец")
draw(1)
geom(-50,-33.166247904,0,-60,50,-33.166247904)
geom(50,-33.166247904,50,33.166247904)
geom(50,33.166247904,0,60,-50,33.166247904)
geom(-50,33.166247904,-50,-33.166247904)
geom(0,0,25)
geom(-35.355339059,-35.355339059,4.0)
geom(-35.355339059,35.355339059,4.0)
geom(35.355339059,-35.355339059,4.0)
geom(35.355339059,35.355339059,4.0)
geom(-35.355339059,-35.355339059,-35.355339059,35.355339059)
geom(35.355339059,-35.355339059,35.355339059,35.355339059)
geom(-35.355339059,-35.355339059,35.355339059,-35.355339059)
geom(-50,-33.166247904,50,-33.166247904)
geom(50,33.166247904,-50,33.166247904)
geom(-35.355339059,35.355339059,35.355339059,35.355339059)
rel("c",5,2)
rel("c",11,3)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("c",19,3)
rel("c",3,-1)
rel("c",37,23)
rel("c",38,27)
rel("c",41,31)
rel("c",42,35)
rel("c",45,23)
rel("c",46,31)
rel("c",49,1)
rel("c",50,2)
rel("c",53,6)
rel("c",54,10)
rel("c",57,27)
rel("c",58,35)
rel("v",4)
rel("r",8,0)
rel("v",12)
rel("r",24,20)
rel("r",28,20)
rel("r",32,20)
rel("v",36)
rel("v",40)
rel("a",44,-2)
rel("a",48,-2)
rel("h",44)
rel("h",56)
rel("b",36,-2)
measure("r",0,0,0.0,-70.0)
measure("d",16,0,33,33)
measure("d",20,0,-23.355339059,-23.355339059)
measure("x",10,6,0,55.166247904)
measure("x",23,31,0.0,45.355339059)
measure("y",23,27,68,0.0)
complete(9)
op("+",0,10,0,1,2,3,4,5,6,7,8)
draw(0)
geom(0,-31.355339059,0,-30.355339059)
geom(0,-30.355339059,1,-31.355339059)
geom(1,-31.355339059,0,-31.355339059)
geom(0,0,0,-31.355339059)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",0)
rel("h",8)
rel("a",1)
measure("x",1,6,0.5,-20.355339059)
measure("y",13,2,11,-15.17766953)
measure("y",2,6,19,-30.855339059)
complete(3)
op("RC",-35.355339059,-35.355339059,0,1,2)
draw(0)
geom(0,39.355339059,0,40.355339059)
geom(0,40.355339059,1,39.355339059)
geom(1,39.355339059,0,39.355339059)
geom(0,0,0,39.355339059)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",0)
rel("h",8)
rel("a",1)
measure("x",1,6,0.5,50.355339059)
measure("y",13,6,11,19.67766953)
measure("y",6,2,19,39.855339059)
complete(3)
op("RC",35.355339059,-35.355339059,0,1,2)
draw(0)
geom(0,-31.355339059,0,-30.355339059)
geom(0,-30.355339059,1,-31.355339059)
geom(1,-31.355339059,0,-31.355339059)
geom(0,0,0,-31.355339059)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",0)
rel("h",8)
rel("a",1)
measure("x",1,6,0.5,-20.355339059)
measure("y",13,2,11,-15.17766953)
measure("y",2,6,19,-30.855339059)
complete(3)
op("RC",-35.355339059,35.355339059,0,1,2)
draw(0)
geom(0,39.355339059,0,40.355339059)
geom(0,40.355339059,1,39.355339059)
geom(1,39.355339059,0,39.355339059)
geom(0,0,0,39.355339059)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",0)
rel("h",8)
rel("a",1)
measure("x",1,6,0.5,50.355339059)
measure("y",13,6,11,19.67766953)
measure("y",6,2,19,39.855339059)
complete(3)
op("RC",35.355339059,35.355339059,0,1,2)
finish()
beginPart("Корпус")
draw(0)
geom(0,28,0,40)
geom(0,40,85,40)
geom(85,40,85,25)
geom(85,25,90,25)
geom(90,25,90,10.9)
geom(90,10.9,94,10.9)
geom(94,10.9,95.1,12)
geom(95.1,12,118.4,12)
geom(118.4,12,120,10.4)
geom(120,10.4,120,6)
geom(120,6,105,6)
geom(105,6,105,5)
geom(105,5,63,5)
geom(63,5,63,12.5)
geom(63,12.5,73,17.5)
geom(73,17.5,73,28)
geom(73,28,0,28)
geom(0,0,0,28)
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
rel("c",61,58)
rel("c",65,62)
rel("c",66,1)
rel("c",69,-1)
rel("c",70,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("v",16)
rel("h",20)
rel("h",28)
rel("v",36)
rel("h",40)
rel("v",44)
rel("h",48)
rel("v",52)
rel("v",60)
rel("h",64)
rel("a",1)
measure("x",1,50,31.5,50)
measure("x",50,58,68.0,58)
measure("x",58,6,79.0,66)
measure("x",6,14,87.5,74)
measure("x",14,22,92.0,82)
measure("x",22,26,94.55,90)
measure("x",26,42,100.05,98)
measure("x",42,30,111.7,106)
measure("x",30,34,119.2,114)
measure("y",69,46,130,2.5)
measure("y",46,38,138,5.5)
measure("y",38,34,146,8.2)
measure("y",34,18,154,10.65)
measure("y",18,26,162,11.45)
measure("y",26,54,170,12.25)
measure("y",54,58,178,15.0)
measure("y",58,10,186,21.25)
measure("y",10,62,194,26.5)
measure("y",62,2,202,34.0)
complete(17)
op("R",0,360,0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16)
draw(2)
geom(35,45,35,55.9)
geom(35,55.9,44,55.9)
geom(44,55.9,45.1,57)
geom(45.1,57,68.4,57)
geom(68.4,57,70,55.4)
geom(70,55.4,70,45)
geom(70,45,35,45)
geom(0,0,35,45)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",26,1)
rel("c",29,-1)
rel("c",30,1)
rel("v",0)
rel("h",4)
rel("h",12)
rel("v",20)
rel("h",24)
measure("x",29,1,17.5,67)
measure("x",1,6,39.5,75)
measure("x",6,10,44.55,83)
measure("x",10,14,56.75,91)
measure("x",14,18,69.2,99)
measure("y",29,22,80,22.5)
measure("y",22,18,88,50.2)
measure("y",18,2,96,55.65)
measure("y",2,10,104,56.45)
complete(7)
op("RU",45,360,0,1,2,3,4,5,6)
draw(0)
geom(45,0,5)
geom(45,0,6)
geom(0,0,45,0)
rel("c",7,3)
rel("c",9,-1)
rel("c",10,3)
rel("b",3)
measure("d",0,0,58,13)
measure("d",4,0,59,14)
measure("x",9,3,22.5,10)
complete(2)
op("-",20,55,0)
op("-",55,70,1)
finish()
beginPart("")
insert("Корпус",0,0,0)
insert("Крышка",-40,0,0)
insert("Фланец",85,0,0)
finish()
 End Sub
End Module
