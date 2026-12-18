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
beginPart("Пластина")
draw(0)
geom(-49,-28,49,-28)
geom(49,-28,49,-10)
geom(49,-10,25,-10)
geom(25,-10,25,10)
geom(25,10,49,10)
geom(49,10,49,28)
geom(49,28,-49,28)
geom(-49,28,-49,10)
geom(-49,10,-25,10)
geom(-25,10,-25,-10)
geom(-25,-10,-49,-10)
geom(-49,-10,-49,-28)
geom(-41,-21,3.5)
geom(-41,21,3.5)
geom(41,-21,3.5)
geom(41,21,3.5)
geom(-41,-21,-41,21)
geom(41,-21,41,21)
geom(25,-10,-25,-10)
geom(-41,-21,41,-21)
geom(-41,21,41,21)
geom(49,-10,49,10)
geom(-49,-28,-49,28)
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
rel("c",65,51)
rel("c",66,55)
rel("c",69,59)
rel("c",70,63)
rel("c",73,10)
rel("c",74,38)
rel("c",77,51)
rel("c",78,59)
rel("c",81,55)
rel("c",82,63)
rel("c",85,6)
rel("c",86,18)
rel("c",89,1)
rel("c",90,26)
rel("h",0)
rel("v",4)
rel("h",8)
rel("v",12)
rel("h",16)
rel("l",20,4)
rel("h",24)
rel("v",28)
rel("l",32,16)
rel("v",36)
rel("l",40,8)
rel("l",44,28)
rel("r",52,48)
rel("r",56,48)
rel("r",60,48)
rel("v",64)
rel("v",68)
rel("a",72,-2)
rel("a",76,-2)
rel("a",0,-2)
rel("h",76)
rel("h",80)
rel("b",84,-2)
rel("b",64,-2)
rel("b",88,-2)
measure("d",48,0,-29.5,-9.5)
measure("x",34,10,0.0,38)
measure("x",51,59,0.0,46)
measure("x",26,2,0.0,54)
measure("y",6,14,59,0.0)
measure("y",51,55,67,0.0)
measure("y",1,22,75,0.0)
complete(16)
op("+",0,5,0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15)
finish()
beginPart("Фланец 2")
draw(0)
geom(18,0,18,30)
geom(18,30,24,30)
geom(24,30,24,36)
geom(24,36,30,36)
geom(30,36,30,0)
geom(30,0,18,0)
geom(0,0,18,0)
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
rel("b",18)
measure("x",25,1,9.0,46)
measure("x",1,6,21.0,54)
measure("x",6,14,27.0,62)
measure("y",18,2,40,15.0)
measure("y",2,10,48,33.0)
complete(6)
op("R",0,360,0,1,2,3,4,5)
draw(1)
geom(13,0,30,0)
geom(29.393876913,-6,29.849623113,-3,30,0)
geom(29.393876913,-6,13,-6)
geom(13,-6,13,0)
geom(-13,0,-30,0)
geom(-30,0,-29.849623113,-3,-29.393876913,-6)
geom(-29.393876913,-6,-13,-6)
geom(-13,-6,-13,0)
geom(13,0,-13,0)
geom(29.393876913,-6,-29.393876913,-6)
geom(30,0,-30,0)
geom(13,0,0,0)
rel("c",6,2)
rel("c",9,5)
rel("c",13,10)
rel("c",14,1)
rel("c",23,7)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,17)
rel("c",7,-1)
rel("c",33,1)
rel("c",34,17)
rel("c",37,5)
rel("c",38,22)
rel("c",41,2)
rel("c",42,18)
rel("c",45,1)
rel("c",46,7)
rel("h",0)
rel("h",8)
rel("v",12)
rel("l",16,0)
rel("r",20,4)
rel("l",24,8)
rel("v",28)
rel("a",32,-2)
rel("h",44)
measure("r",4,0,39.799497484,-4.0)
measure("x",26,10,0.0,10)
measure("x",22,5,0.0,18)
complete(8)
op("+",0,18,0,1,2,3,4,5,6,7)
draw(0)
geom(8,-21,3)
geom(8,21,3)
geom(8,-21,8,21)
geom(0,0,8,-21)
rel("c",9,3)
rel("c",10,7)
rel("c",13,-1)
rel("c",14,3)
rel("r",4,0)
rel("v",8)
rel("b",8,-2)
measure("d",0,0,19,-10)
measure("x",13,3,4.0,31)
measure("y",3,7,18,0.0)
complete(2)
op("-",-6,0,0,1)
draw(1)
geom(-8,21,8,21)
geom(8,21,8,28.91366459)
geom(8,28.91366459,0,30,-8,28.91366459)
geom(-8,28.91366459,-8,21)
geom(8,28.91366459,-8,28.91366459)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("c",11,-1)
rel("c",17,6)
rel("c",18,10)
rel("h",0)
rel("v",4)
rel("v",12)
rel("a",0,-2)
measure("r",8,0,0.0,40.0)
measure("x",10,2,0.0,38.91366459)
measure("y",11,1,18,10.5)
complete(4)
op("+",0,18,0,1,2,3)
draw(0)
geom(8,0,4)
geom(0,0,8,0)
rel("c",5,-1)
rel("c",6,3)
rel("b",3)
measure("d",0,0,20,12)
measure("x",5,3,4.0,10)
complete(1)
op("-",21,31,0)
finish()
beginPart("Корпус")
draw(0)
geom(0,13,0,28)
geom(8,36,2.343145751,33.656854249,0,28)
geom(8,36,120,36)
geom(120,36,120,30)
geom(120,30,8,30)
geom(8,30,6.585786438,29.414213562,6,28)
geom(6,28,6,13)
geom(6,13,0,13)
geom(8,28,8,36)
geom(8,28,8,30)
geom(0,28,8,28)
geom(0,28,6,28)
geom(0,0,0,13)
rel("c",6,2)
rel("c",9,5)
rel("c",13,10)
rel("c",17,14)
rel("c",23,7)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",33,7)
rel("c",34,5)
rel("c",37,7)
rel("c",38,18)
rel("c",41,2)
rel("c",42,7)
rel("c",45,2)
rel("c",46,22)
rel("c",49,-1)
rel("c",50,1)
rel("v",0)
rel("h",8)
rel("v",12)
rel("h",16)
rel("v",24)
rel("h",28)
rel("a",1)
rel("v",32)
rel("v",36)
rel("h",40)
rel("h",44)
measure("r",4,0,-4.727922061,40.727922061)
measure("r",20,0,-0.485281374,36.485281374)
measure("x",7,10,64.0,62)
measure("y",49,26,130,6.5)
measure("y",26,2,138,20.5)
complete(8)
op("R",0,360,0,1,2,3,4,5,6,7)
draw(0)
geom(104,0,4.5)
geom(0,0,104,0)
rel("c",5,-1)
rel("c",6,3)
rel("b",3)
measure("d",0,0,116.5,12.5)
measure("x",5,3,52.0,10)
complete(1)
op("-",28,38,0)
draw(2)
geom(32.25,108.5,36,112.25)
geom(36,112.25,36,108.5)
geom(36,108.5,32.25,108.5)
geom(0,0,32.25,108.5)
rel("c",5,2)
rel("c",9,6)
rel("c",10,1)
rel("c",13,-1)
rel("c",14,1)
rel("v",4)
rel("h",8)
measure("x",13,1,16.125,122.25)
measure("x",1,2,34.125,130.25)
measure("y",13,6,46,54.25)
measure("y",6,2,54,110.375)
complete(3)
op("RC",104,360,0,1,2)
finish()
beginPart("Фланец 4")
draw(0)
geom(18,8,18,29)
geom(18,29,21,29)
geom(21,29,24,26)
geom(24,26,24,12)
geom(24,12,52.4,12)
geom(52.4,12,54,10.4)
geom(54,10.4,54,8)
geom(54,8,18,8)
geom(0,0,18,8)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",33,-1)
rel("c",34,1)
rel("v",0)
rel("h",4)
rel("v",12)
rel("h",16)
rel("v",24)
rel("h",28)
measure("x",33,1,9.0,39)
measure("x",1,6,19.5,47)
measure("x",6,10,22.5,55)
measure("x",10,18,38.2,63)
measure("x",18,22,53.2,71)
measure("y",33,26,64,4.0)
measure("y",26,22,72,9.2)
measure("y",22,14,80,11.2)
measure("y",14,10,88,19.0)
measure("y",10,2,96,27.5)
complete(8)
op("R",0,360,0,1,2,3,4,5,6,7)
draw(1)
geom(13,0,29,0)
geom(28.372521918,-6,28.844410204,-3,29,0)
geom(28.372521918,-6,13,-6)
geom(13,-6,13,0)
geom(-13,0,-29,0)
geom(-29,0,-28.844410204,-3,-28.372521918,-6)
geom(-28.372521918,-6,-13,-6)
geom(-13,-6,-13,0)
geom(13,0,-13,0)
geom(28.372521918,-6,-28.372521918,-6)
geom(29,0,-29,0)
geom(13,0,0,0)
rel("c",6,2)
rel("c",9,5)
rel("c",13,10)
rel("c",14,1)
rel("c",23,7)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,17)
rel("c",7,-1)
rel("c",33,1)
rel("c",34,17)
rel("c",37,5)
rel("c",38,22)
rel("c",41,2)
rel("c",42,18)
rel("c",45,1)
rel("c",46,7)
rel("h",0)
rel("h",8)
rel("v",12)
rel("l",16,0)
rel("r",20,4)
rel("l",24,8)
rel("v",28)
rel("a",32,-2)
rel("h",44)
measure("r",4,0,38.79075855,-4.034482759)
measure("x",26,10,0.0,10)
measure("x",22,5,0.0,18)
complete(8)
op("+",0,18,0,1,2,3,4,5,6,7)
draw(0)
geom(8,-21,3)
geom(8,21,3)
geom(8,-21,8,21)
geom(0,0,8,-21)
rel("c",9,3)
rel("c",10,7)
rel("c",13,-1)
rel("c",14,3)
rel("r",4,0)
rel("v",8)
rel("b",8,-2)
measure("d",0,0,19,-10)
measure("x",13,3,4.0,31)
measure("y",3,7,18,0.0)
complete(2)
op("-",-6,0,0,1)
finish()
beginPart("")
insert("Корпус",0,0,0)
insert("Пластина",63,0,0)
insert("Фланец 2",96,0,0)
insert("Фланец 4",30,0,0,-1,0,0,0,-1,0,0,0,1)
finish()
 End Sub
End Module
