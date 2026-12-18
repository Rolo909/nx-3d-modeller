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
 Case "p"
 sk.CreatePointOnCurveConstraint(cg(i),cg(j),New Sketch.ConstraintGeometryHelp())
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
 Function samples(n As Integer) As Double()
 Dim result As New List(Of Double)
 Dim uf=NXOpen.UF.UFSession.GetUFSession()
 For k As Integer=0 To n-1
 Dim ptr As IntPtr=IntPtr.Zero
 Try
 uf.Eval.Initialize2(cv(k).Tag,ptr)
 Dim lim(1),posn(2) As Double
 uf.Eval.AskLimits(ptr,lim)
 For stepId As Integer=0 To 4
 uf.Eval.Evaluate(ptr,0,lim(0)+(lim(1)-lim(0))*stepId/4,posn,New Double(){})
 result.AddRange(posn)
 Next
 Finally
 If ptr<>IntPtr.Zero Then uf.Eval.Free(ptr)
 End Try
 Next
 Return result.ToArray()
 End Function
 Sub diagnoseRedundancy(n As Integer)
 Dim old=samples(n)
 Dim all As New List(Of SketchConstraint)
 all.AddRange(sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Geometric,Sketch.ConstraintType.NoCon))
 all.AddRange(sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Dimension,Sketch.ConstraintType.NoCon))
 For k As Integer=all.Count-1 To 0 Step -1
 Dim constraint=all(k)
 If constraint.ConstraintType=CT.Coincident OrElse constraint.ConstraintType=CT.Tangent Then Continue For
 Dim kind=constraint.ConstraintType.ToString()
 Dim mark=ses.SetUndoMark(Session.MarkVisibility.Invisible,"Test constraint")
 Dim accepted=False
 Try
 sk.DeleteObjects(New NXObject(){constraint})
 sk.Update()
 sk.CalculateStatus()
 Dim dof As Integer
 Dim status=sk.GetStatus(dof)
 If status=Sketch.Status.WellConstrained AndAlso dof=0 Then
 Dim candidate=samples(n)
 Dim largest=0.0
 For j As Integer=0 To old.Length-1
 largest=Math.Max(largest,Math.Abs(old(j)-candidate(j)))
 Next
 accepted=largest<0.00005
 info("Redundancy trial " & kind & " " & k & " geometric change " & largest & " accepted=" & accepted)
 Else
 info("Redundancy trial " & kind & " " & k & " " & status.ToString() & " " & dof)
 End If
 Catch err As Exception
 info("Redundancy trial " & kind & " " & err.Message)
 Finally
 If Not accepted Then ses.UndoToMark(mark,Nothing)
 ses.DeleteUndoMark(mark,Nothing)
 End Try
 If accepted Then Exit Sub
 Next
 End Sub
 Sub complete(n As Integer,Optional diagnose As Boolean=False)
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
 If diagnose AndAlso state=Sketch.Status.OverConstrained Then
 diagnoseRedundancy(n)
 state=sk.GetStatus(dof)
 End If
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
draw(3)
geom(-53,0,-30,0)
geom(-30,0,0,-30,30,0)
geom(30,0,53,0)
geom(53,0,53,-60)
geom(53,-60,-53,-60)
geom(-53,-60,-53,0)
geom(-30,0,30,0)
geom(-53,0,53,0)
geom(-53,0,0,0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",22,1)
rel("c",7,-1)
rel("c",25,2)
rel("c",26,6)
rel("c",29,1)
rel("c",30,10)
rel("c",33,1)
rel("c",34,7)
rel("h",0)
rel("l",8,0)
rel("v",12)
rel("h",16)
rel("v",20)
rel("a",28,-2)
rel("h",32)
measure("r",4,0,0.0,-40.0)
measure("x",18,10,0.0,18)
measure("y",1,14,63,-30.0)
complete(6)
op("+",-30,30,0,1,2,3,4,5)
draw(3)
geom(-36,-62,36,-62)
geom(36,-62,36,-47.328638265)
geom(36,-47.328638265,31.091750772,-38.722008607,21.185185185,-38.564075623)
geom(-21.185185185,-38.564075623,0,-44,21.185185185,-38.564075623)
geom(-21.185185185,-38.564075623,-31.091750772,-38.722008607,-36,-47.328638265)
geom(-36,-47.328638265,-36,-62)
geom(0,0,0,-62)
rel("c",5,2)
rel("c",9,6)
rel("c",14,10)
rel("c",17,13)
rel("c",21,18)
rel("c",22,1)
rel("c",15,-1)
rel("c",25,15)
rel("h",0)
rel("v",4)
rel("v",20)
rel("v",24)
rel("a",0,-2)
rel("p",26,0)
rel("r",8,16)
rel("t",4,8)
rel("t",8,12)
rel("t",12,16)
rel("t",16,20)
measure("r",8,0,46,-46)
measure("r",12,0,0,-30)
measure("x",1,2,0,-70)
measure("y",25,26,52,-31)
complete(6,True)
op("-",-30,30,0,1,2,3,4,5)
draw(0)
geom(-69.0,-30.0,-40.0,-30.0)
geom(-40.0,-30.0,-37.171572875,-28.828427125,-36.0,-26.0)
geom(-36.0,-26.0,-36.0,26.0)
geom(-36.0,26.0,-37.171572875,28.828427125,-40.0,30.0)
geom(-40.0,30.0,-69.0,30.0)
geom(-69.0,30.0,-71.828427125,28.828427125,-73.0,26.0)
geom(-73.0,26.0,-73.0,-26.0)
geom(-73.0,-26.0,-71.828427125,-28.828427125,-69.0,-30.0)
geom(-63,-20,4.5)
geom(-63,20,4.5)
geom(-69.0,-30.0,-69.0,30.0)
geom(-69.0,-30.0,-69.0,26.0)
geom(-69.0,-30.0,-69.0,-26.0)
geom(-40.0,-30.0,-40.0,-26.0)
geom(-40.0,-30.0,-40.0,26.0)
geom(-40.0,-30.0,-40.0,30.0)
geom(-63,-20,-63,20)
geom(-40.0,-26.0,-36.0,-26.0)
geom(-40.0,-26.0,-73.0,-26.0)
geom(-40.0,-26.0,-69.0,-26.0)
geom(-36.0,26.0,-40.0,26.0)
geom(-36.0,26.0,-69.0,26.0)
geom(-36.0,26.0,-73.0,26.0)
geom(-40.0,-26.0,-40.0,26.0)
geom(0,0,-69.0,-30.0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",41,1)
rel("c",42,18)
rel("c",45,1)
rel("c",46,23)
rel("c",49,1)
rel("c",50,31)
rel("c",53,2)
rel("c",54,7)
rel("c",57,2)
rel("c",58,15)
rel("c",61,2)
rel("c",62,14)
rel("c",65,35)
rel("c",66,39)
rel("c",69,7)
rel("c",70,6)
rel("c",73,7)
rel("c",74,26)
rel("c",77,7)
rel("c",78,31)
rel("c",81,10)
rel("c",82,15)
rel("c",85,10)
rel("c",86,23)
rel("c",89,10)
rel("c",90,22)
rel("c",93,7)
rel("c",94,15)
rel("c",97,-1)
rel("c",98,1)
rel("h",0)
rel("v",8)
rel("r",12,4)
rel("h",16)
rel("r",20,4)
rel("v",24)
rel("r",28,4)
rel("r",36,32)
rel("v",40)
rel("v",44)
rel("v",52)
rel("v",60)
rel("v",64)
rel("h",68)
rel("h",72)
rel("h",80)
rel("h",88)
rel("b",64,-2)
rel("b",92,-2)
measure("r",4,0,-30.100505063,-35.899494937)
measure("d",32,0,-50.5,-7.5)
measure("x",97,6,-18.0,40.0)
measure("x",2,35,-51.5,56.0)
measure("x",35,1,-66.0,64.0)
measure("y",35,39,-26.0,0.0)
measure("y",7,10,-18.0,0.0)
complete(10)
op("+",-60,-46,0,1,2,3,4,5,6,7,8,9)
draw(0)
geom(40.0,-30.0,69.0,-30.0)
geom(69.0,-30.0,71.828427125,-28.828427125,73.0,-26.0)
geom(73.0,-26.0,73.0,26.0)
geom(73.0,26.0,71.828427125,28.828427125,69.0,30.0)
geom(69.0,30.0,40.0,30.0)
geom(40.0,30.0,37.171572875,28.828427125,36.0,26.0)
geom(36.0,26.0,36.0,-26.0)
geom(36.0,-26.0,37.171572875,-28.828427125,40.0,-30.0)
geom(63,-20,4.5)
geom(63,20,4.5)
geom(40.0,-30.0,40.0,30.0)
geom(40.0,-30.0,40.0,26.0)
geom(40.0,-30.0,40.0,-26.0)
geom(69.0,-30.0,69.0,-26.0)
geom(69.0,-30.0,69.0,26.0)
geom(69.0,-30.0,69.0,30.0)
geom(63,-20,63,20)
geom(69.0,-26.0,73.0,-26.0)
geom(69.0,-26.0,36.0,-26.0)
geom(69.0,-26.0,40.0,-26.0)
geom(73.0,26.0,69.0,26.0)
geom(73.0,26.0,40.0,26.0)
geom(73.0,26.0,36.0,26.0)
geom(69.0,-26.0,69.0,26.0)
geom(0,0,40.0,-30.0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",41,1)
rel("c",42,18)
rel("c",45,1)
rel("c",46,23)
rel("c",49,1)
rel("c",50,31)
rel("c",53,2)
rel("c",54,7)
rel("c",57,2)
rel("c",58,15)
rel("c",61,2)
rel("c",62,14)
rel("c",65,35)
rel("c",66,39)
rel("c",69,7)
rel("c",70,6)
rel("c",73,7)
rel("c",74,26)
rel("c",77,7)
rel("c",78,31)
rel("c",81,10)
rel("c",82,15)
rel("c",85,10)
rel("c",86,23)
rel("c",89,10)
rel("c",90,22)
rel("c",93,7)
rel("c",94,15)
rel("c",97,-1)
rel("c",98,1)
rel("h",0)
rel("v",8)
rel("r",12,4)
rel("h",16)
rel("r",20,4)
rel("v",24)
rel("r",28,4)
rel("r",36,32)
rel("v",40)
rel("v",44)
rel("v",52)
rel("v",60)
rel("v",64)
rel("h",68)
rel("h",72)
rel("h",80)
rel("h",88)
rel("b",64,-2)
rel("b",92,-2)
measure("r",4,0,78.899494937,-35.899494937)
measure("d",32,0,75.5,-7.5)
measure("x",97,22,18.0,40.0)
measure("x",1,35,51.5,56.0)
measure("x",35,2,66.0,64.0)
measure("y",35,39,83.0,0.0)
measure("y",7,10,91.0,0.0)
complete(10)
op("+",-60,-46,0,1,2,3,4,5,6,7,8,9)
draw(3)
geom(0,0,32)
rel("c",3,-1)
measure("d",0,0,40,40)
complete(1)
op("-",2,30,0)
draw(0)
geom(-28.0,-14.0,28.0,-14.0)
geom(28.0,-14.0,30.828427125,-12.828427125,32.0,-10.0)
geom(32.0,-10.0,32.0,10.0)
geom(32.0,10.0,30.828427125,12.828427125,28.0,14.0)
geom(28.0,14.0,-28.0,14.0)
geom(-28.0,14.0,-30.828427125,12.828427125,-32.0,10.0)
geom(-32.0,10.0,-32.0,-10.0)
geom(-32.0,-10.0,-30.828427125,-12.828427125,-28.0,-14.0)
geom(-28.0,-14.0,-28.0,14.0)
geom(-28.0,-14.0,-28.0,10.0)
geom(-28.0,-14.0,-28.0,-10.0)
geom(28.0,-14.0,28.0,-10.0)
geom(28.0,-14.0,28.0,10.0)
geom(28.0,-14.0,28.0,14.0)
geom(32.0,-10.0,-32.0,-10.0)
geom(28.0,-10.0,32.0,-10.0)
geom(28.0,-10.0,-32.0,-10.0)
geom(28.0,-10.0,-28.0,-10.0)
geom(32.0,10.0,28.0,10.0)
geom(32.0,10.0,-28.0,10.0)
geom(32.0,10.0,-32.0,10.0)
geom(28.0,-10.0,28.0,10.0)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",17,14)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",33,1)
rel("c",34,18)
rel("c",37,1)
rel("c",38,23)
rel("c",41,1)
rel("c",42,31)
rel("c",45,2)
rel("c",46,7)
rel("c",49,2)
rel("c",50,15)
rel("c",53,2)
rel("c",54,14)
rel("c",57,6)
rel("c",58,26)
rel("c",61,7)
rel("c",62,6)
rel("c",65,7)
rel("c",66,26)
rel("c",69,7)
rel("c",70,31)
rel("c",73,10)
rel("c",74,15)
rel("c",77,10)
rel("c",78,23)
rel("c",81,10)
rel("c",82,22)
rel("c",85,7)
rel("c",86,15)
rel("h",0)
rel("v",8)
rel("r",12,4)
rel("h",16)
rel("r",20,4)
rel("v",24)
rel("r",28,4)
rel("v",32)
rel("v",36)
rel("v",44)
rel("v",52)
rel("a",0,-2)
rel("h",60)
rel("h",64)
rel("h",72)
rel("h",80)
rel("b",84,-2)
measure("r",4,0,37.899494937,-19.899494937)
measure("x",1,2,0.0,24.0)
measure("y",7,10,42.0,0.0)
complete(8)
op("-",-50,0,0,1,2,3,4,5,6,7)
draw(0)
geom(-43,-20,4.0)
geom(-43,20,4.0)
geom(43,-20,4.0)
geom(43,20,4.0)
geom(-43,-20,-43,20)
geom(43,-20,43,20)
geom(-43,-20,43,-20)
geom(-43,20,43,20)
rel("c",17,3)
rel("c",18,7)
rel("c",21,11)
rel("c",22,15)
rel("c",25,3)
rel("c",26,11)
rel("c",29,7)
rel("c",30,15)
rel("r",4,0)
rel("r",8,0)
rel("r",12,0)
rel("v",16)
rel("v",20)
rel("a",24,-2)
rel("h",24)
rel("h",28)
rel("b",16,-2)
measure("d",0,0,-31.0,-8.0)
measure("x",3,11,0.0,30)
measure("y",3,7,53,0.0)
complete(4)
op("-",-15,0,0,1,2,3)
finish()
beginPart("Крышка")
draw(3)
geom(-53,0,-30,0)
geom(30,0,0,30,-30,0)
geom(30,0,53,0)
geom(53,0,53,14)
geom(53,14,41.713307229,14)
geom(41.713307229,14,0,44,-41.713307229,14)
geom(-41.713307229,14,-53,14)
geom(-53,14,-53,0)
geom(-30,0,30,0)
geom(41.713307229,14,-41.713307229,14)
geom(-53,0,53,0)
geom(-53,0,0,0)
rel("c",6,2)
rel("c",9,5)
rel("c",13,10)
rel("c",17,14)
rel("c",23,7)
rel("c",21,18)
rel("c",25,22)
rel("c",29,26)
rel("c",30,1)
rel("c",7,-1)
rel("c",33,2)
rel("c",34,5)
rel("c",37,18)
rel("c",38,22)
rel("c",41,1)
rel("c",42,10)
rel("c",45,1)
rel("c",46,7)
rel("h",0)
rel("l",8,0)
rel("v",12)
rel("h",16)
rel("l",24,16)
rel("v",28)
rel("a",40,-2)
rel("h",44)
measure("r",4,0,0.0,40.0)
measure("r",20,0,0.0,54.0)
measure("x",22,18,0.0,32)
measure("x",26,10,0.0,40)
complete(8)
op("+",-30,30,0,1,2,3,4,5,6,7)
draw(3)
geom(0,0,32)
rel("c",3,-1)
measure("d",0,0,40,40)
complete(1)
op("-",2,30,0)
draw(0)
geom(-43,-20,4.5)
geom(-43,20,4.5)
geom(43,-20,4.5)
geom(43,20,4.5)
geom(0,0,5)
geom(-43,-20,-43,20)
geom(43,-20,43,20)
geom(-43,-20,43,-20)
geom(-43,20,43,20)
rel("c",19,-1)
rel("c",21,3)
rel("c",22,7)
rel("c",25,11)
rel("c",26,15)
rel("c",29,3)
rel("c",30,11)
rel("c",33,7)
rel("c",34,15)
rel("r",4,0)
rel("r",8,0)
rel("r",12,0)
rel("v",20)
rel("v",24)
rel("a",28,-2)
rel("h",28)
rel("h",32)
rel("b",20,-2)
measure("d",0,0,-30.5,-7.5)
measure("d",16,0,13,13)
measure("x",3,11,0.0,30)
measure("y",3,7,53,0.0)
complete(5)
op("-",0,45,0,1,2,3,4)
draw(0)
geom(-43,-20,10.0)
geom(0,0,-43,-20)
rel("c",5,-1)
rel("c",6,3)
measure("d",0,0,-25.0,-2.0)
measure("x",5,3,-21.5,-10)
measure("y",5,3,-33,-10.0)
complete(1)
op("-",14,48,0)
draw(0)
geom(-43,20,10.0)
geom(0,0,-43,20)
rel("c",5,-1)
rel("c",6,3)
measure("d",0,0,-25.0,38.0)
measure("x",5,3,-21.5,30)
measure("y",5,3,-33,10.0)
complete(1)
op("-",14,48,0)
draw(0)
geom(43,-20,10.0)
geom(0,0,43,-20)
rel("c",5,-1)
rel("c",6,3)
measure("d",0,0,61.0,-2.0)
measure("x",5,3,21.5,-10)
measure("y",5,3,53,-10.0)
complete(1)
op("-",14,48,0)
draw(0)
geom(43,20,10.0)
geom(0,0,43,20)
rel("c",5,-1)
rel("c",6,3)
measure("d",0,0,61.0,38.0)
measure("x",5,3,21.5,30)
measure("y",5,3,53,10.0)
complete(1)
op("-",14,48,0)
finish()
beginPart("Втулка")
draw(0)
geom(0,22.5,0,30)
geom(0,30,60,30)
geom(60,30,60,22.5)
geom(60,22.5,0,22.5)
geom(0,0,0,22.5)
rel("c",5,2)
rel("c",9,6)
rel("c",13,10)
rel("c",14,1)
rel("c",17,-1)
rel("c",18,1)
rel("v",0)
rel("h",4)
rel("v",8)
rel("h",12)
rel("a",1)
measure("x",1,6,30.0,40)
measure("y",17,10,70,11.25)
measure("y",10,2,78,26.25)
complete(4)
op("R",0,360,0,1,2,3)
finish()
beginPart("")
insert("Корпус",0,0,0)
insert("Крышка",0,0,0)
insert("Втулка",0,-30,0,0,1,0,0,0,1,1,0,0)
finish()
 End Sub
End Module
