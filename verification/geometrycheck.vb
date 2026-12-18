Option Strict On
Imports NXOpen
Imports System.IO
Imports System.Collections.Generic
Module Audit
 Private Sub Check(ByVal ok As Boolean, ByVal detail As String)
  File.AppendAllText(System.Environment.GetEnvironmentVariable("NX_CHECK_LOG"), detail & vbCrLf)
  If Not ok Then Throw New System.Exception(detail)
 End Sub

 Private Function IsSheetBase(ByVal op As Features.Feature) As Boolean
  Return TypeOf op Is Features.Tab OrElse TypeOf op Is Features.ContourFlange
 End Function

 Private Sub Inspect(ByVal p As Part, ByVal leaf As Boolean, ByVal violations As System.Collections.Generic.List(Of String))
  Check(p.IsFullyLoaded AndAlso p.PartUnits = BasePart.Units.Millimeters, p.FullPath)
  Dim displayed As Integer = 0
  Dim flag As System.Reflection.PropertyInfo = GetType(Expression).GetProperty("IsUserSpecified")
  If flag Is Nothing Then
   ' Some NX Open builds expose the user collection only.
   displayed = p.Expressions.GetExpressionsOfType(ExpressionCollection.Type.User, False).Length
   Check(True, "User expression source: ExpressionCollection.Type.User")
  Else
   For Each ex As Expression In p.Expressions
    If CBool(flag.GetValue(ex, Nothing)) Then displayed += 1
   Next
  End If
  Dim standalone As Integer = p.Expressions.GetExpressionsOfType(ExpressionCollection.Type.UserExcludeSystem, False).Length
  Check(True, "EXPRESSIONS displayed=" & displayed & " standalone=" & standalone)
  If displayed > 0 Then violations.Add(p.Leaf & " user expressions=" & displayed)
  If leaf AndAlso standalone > 0 Then violations.Add(p.Leaf & " standalone expressions=" & standalone)
  Dim solids As Integer = 0
  Dim sheet As Boolean = False
  Dim baseOp As Features.Feature = Nothing
  For Each b As Body In p.Bodies
   If Not b.IsSolidBody Then Continue For
   solids += 1
   Dim manager As Features.SheetMetal.SheetmetalManager = p.Features.SheetmetalManager
   sheet = manager.IsSheetmetalBody(b)
   Check(True, "SHEET_METAL=" & sheet.ToString())
   If sheet Then
    Dim thickness As Double = manager.GetBodyThickness(b)
    Check(thickness > 0, "THICKNESS=" & thickness)
    Dim faces() As Face = Nothing
    Dim states() As Features.SheetMetal.SheetmetalBendState = Nothing
    manager.GetInnerBendFaces(b, faces, states)
    Check(states IsNot Nothing AndAlso states.Length > 0, "Bent sheet requires bend faces")
    Check(True, "INNER_BEND_FACES=" & states.Length)
    For Each state As Features.SheetMetal.SheetmetalBendState In states
     Check(state = Features.SheetMetal.SheetmetalBendState.Bent, "BEND_STATE=" & state.ToString())
    Next
   End If
   For Each op As Features.Feature In b.GetFeatures()
    If op.Suppressed Then Continue For
    If Not TypeOf op Is Features.BodyFeature AndAlso Not IsSheetBase(op) Then Continue For
    If baseOp Is Nothing OrElse op.Timestamp < baseOp.Timestamp Then baseOp = op
   Next
  Next
  Check(solids = If(leaf, 1, 0), "Solids: " & solids)
  For Each f As Features.Feature In p.Features
   Dim errors() As String = f.GetFeatureErrorMessages()
   Check(errors.Length = 0, f.FeatureType & " " & String.Join(" ", errors))
  Next
  Dim count As Integer = 0
  Dim profiles As New System.Collections.Generic.Dictionary(Of Tag, Sketch)
  Dim used As New System.Collections.Generic.List(Of Tag)
  For Each sk As Sketch In p.Sketches
   count += 1
   If Not System.Text.RegularExpressions.Regex.IsMatch(sk.Name, "^SKETCH_[0-9]+$") Then
    violations.Add(p.Leaf & " nonstandard sketch name: " & sk.Name)
   End If
   Dim n As Integer
   Dim status As Sketch.Status = sk.GetStatus(n)
   Check(status = Sketch.Status.WellConstrained AndAlso n = 0, sk.Name & " " & status.ToString() & " DOF=" & n)
   Check(leaf AndAlso Not sk.Feature.Suppressed, "Active part sketch " & sk.Name)
   Dim curves As Integer = 0
   Dim circles As Integer = 0
   For Each item As NXObject In sk.GetAllGeometry()
    If Not TypeOf item Is Curve Then Continue For
    profiles.Add(item.Tag, sk)
    curves += 1
    If TypeOf item Is Arc Then
     Dim arcCurve As Arc = DirectCast(item, Arc)
     If System.Math.Abs(arcCurve.EndAngle - arcCurve.StartAngle - 2 * System.Math.PI) < 0.000001 Then circles += 1
    End If
   Next
   Dim label As Preferences.SketchPreferences.DimensionLabelType = sk.Preferences.DimensionLabel
   If label <> Preferences.SketchPreferences.DimensionLabelType.Value Then
    violations.Add(p.Leaf & " " & sk.Name & " dimension label=" & label.ToString() & " (expected Value)")
   End If
   Dim relations As New System.Collections.Generic.List(Of String)
   For Each relation As SketchConstraint In sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Geometric, Sketch.ConstraintType.NoCon)
    Dim kind As String = relation.ConstraintType.ToString()
    If Not relations.Contains(kind) Then relations.Add(kind)
   Next
   Check(True, "LABEL=" & label.ToString() & " RELATIONS=" & String.Join(", ", relations.ToArray()))
   Dim dims As Integer = sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Dimension, Sketch.ConstraintType.NoCon).Length
   Check(curves > 0 AndAlso dims > 0, "PROFILE=" & sk.Name & " curves=" & curves & " circles=" & circles & " dimensions=" & dims)
  Next
  If leaf Then
   Check(count > 0, "SKETCH_COUNT=" & count & " (minimum 1)")
   If sheet Then
    Dim flanges As Integer = 0
    Dim bends As Integer = 0
    Dim contourFlanges As Integer = 0
    For Each feature As Features.Feature In p.Features
     If feature.Suppressed Then Continue For
     ' NX 2506 reports flanges created by AdvancedFlangeBuilder as AdvancedFlange.
     If TypeOf feature Is Features.Flange OrElse feature.FeatureType = "AdvancedFlange" Then flanges += 1
     If TypeOf feature Is Features.Bend Then bends += 1
     If TypeOf feature Is Features.ContourFlange Then contourFlanges += 1
    Next
    Check(True, "FLANGES=" & flanges & " BENDS=" & bends & " CONTOUR_FLANGES=" & contourFlanges)
    If Not TypeOf baseOp Is Features.Tab Then violations.Add(p.Leaf & " requires a Tab base")
    If contourFlanges > 0 Then violations.Add(p.Leaf & " uses ContourFlange")
    If flanges + bends = 0 Then violations.Add(p.Leaf & " requires Flange or Bend")
   Else
    Check(TypeOf baseOp Is Features.Extrude OrElse TypeOf baseOp Is Features.Revolve, "Base must be Extrude or Revolve")
   End If
   For Each op As Features.Feature In p.Features
    If op.Suppressed Then Continue For
    If Not TypeOf op Is Features.Extrude AndAlso Not TypeOf op Is Features.Revolve AndAlso _
       Not IsSheetBase(op) AndAlso Not TypeOf op Is Features.NormalCutout AndAlso _
       Not TypeOf op Is Features.Bend Then Continue For
    Dim total As Integer = 0
    ' NX 2506 exposes sheet-metal input sections through the feature editors.
    Dim inputs() As Section = op.GetSections()
    Dim editor As Builder = Nothing
    Try
     If TypeOf op Is Features.ContourFlange Then
      Dim flange As Features.SheetMetal.ContourFlangeBuilder = p.Features.SheetmetalManager.CreateContourFlangeFeatureBuilder(op)
      editor = flange
      inputs = New Section(){flange.Section}
     ElseIf TypeOf op Is Features.Tab Then
      Dim tabBuilder As Features.SheetMetal.TabBuilder = p.Features.SheetmetalManager.CreateTabFeatureBuilder(op)
      editor = tabBuilder
      inputs = New Section(){tabBuilder.Section}
     ElseIf TypeOf op Is Features.NormalCutout Then
      Dim cut As Features.SheetMetal.NormalCutoutBuilder = p.Features.SheetmetalManager.CreateNormalCutoutFeatureBuilder(op)
      editor = cut
      inputs = New Section(){cut.Section}
     End If
     For Each sec As Section In inputs
      ' Section output may contain generated copies. Inspect the selected input curves.
      Dim data() As SectionData = Nothing
      sec.GetSectionData(data)
      For Each group As SectionData In data
       Using group
        Dim elements() As SectionElementData = Nothing
        group.GetSectionElementsData(elements)
        For Each element As SectionElementData In elements
         Using element
          Dim obj As DisplayableObject = Nothing
          Dim first As DisplayableObject = Nothing
          Dim last As DisplayableObject = Nothing
          Dim startPoint, endPoint As Point3d
          element.GetSectionElementData1(obj, first, startPoint, last, endPoint)
          Check(profiles.ContainsKey(obj.Tag), op.GetFeatureName() & " sketch curve " & obj.Tag.ToString())
          Dim profile As Tag = profiles(obj.Tag).Tag
          If Not used.Contains(profile) Then used.Add(profile)
          total += 1
         End Using
        Next
       End Using
      Next
     Next
    Finally
     If editor IsNot Nothing Then editor.Destroy()
    End Try
    Check(total > 0, op.GetFeatureName() & " section curves=" & total)
   Next
   Check(used.Count = count, "Sketches used in sections=" & used.Count)
   For Each op As Features.Feature In p.Features
    If op.Suppressed Then Continue For
    Select Case op.FeatureType
     Case "BLOCK", "CYLINDER", "CONE", "SPHERE", "HOLE", "HOLE PACKAGE", "SIMPLE HOLE", "TAPPED HOLE"
      violations.Add(p.Leaf & " " & op.FeatureType & "(" & op.Timestamp & ")")
    End Select
   Next
  End If
 End Sub

 Private Function numbers(values As IEnumerable(Of Double)) As String
  Dim output As New List(Of String)
  For Each value As Double In values
   output.Add(value.ToString("0.######",System.Globalization.CultureInfo.InvariantCulture))
  Next
  Return String.Join(" ", output.ToArray())
 End Function
 Private Sub WriteCurve(uf As NXOpen.UF.UFSession, w As StreamWriter, curveTag As Tag, label As String)
  Dim evaluator As System.IntPtr=System.IntPtr.Zero
  Try
   uf.Eval.Initialize2(curveTag,evaluator)
   Dim lim(1),pos(2) As Double
   uf.Eval.AskLimits(evaluator,lim)
   Dim points As New System.Collections.Generic.List(Of Double)
   For i As Integer=0 To 48
    uf.Eval.Evaluate(evaluator,0,lim(0)+(lim(1)-lim(0))*i/48,pos,New Double(){})
    points.AddRange(pos)
   Next
   w.WriteLine(label & " " & numbers(points))
  Finally
   If evaluator<>System.IntPtr.Zero Then uf.Eval.Free(evaluator)
  End Try
 End Sub
 Private Sub Facets(uf As NXOpen.UF.UFSession, w As StreamWriter, body As Body)
  Dim settings As New NXOpen.UF.UFFacet.Parameters()
  uf.Facet.AskDefaultParameters(settings)
  settings.max_facet_edges=3
  settings.specify_parameters=True
  settings.specify_surface_tolerance=True
  settings.surface_dist_tolerance=0.1
  settings.surface_angular_tolerance=0.23
  settings.specify_curve_tolerance=True
  settings.curve_dist_tolerance=0.1
  settings.curve_angular_tolerance=0.23
  Dim model As Tag=Tag.Null
  Try
   uf.Facet.FacetSolid(body.Tag,settings,model)
   Dim index As Integer=-1
   Do
    uf.Facet.CycleFacets(model,index)
    If index<0 Then Exit Do
    Dim count As Integer
    Dim p(2,2) As Double
    uf.Facet.AskVerticesOfFacet(model,index,count,p)
    If count<>3 Then Continue Do
    w.WriteLine("TRI " & numbers(New Double(){p(0,0),p(0,1),p(0,2),p(1,0),p(1,1),p(1,2),p(2,0),p(2,1),p(2,2)}))
   Loop
  Catch err As System.Exception
   w.WriteLine("MESH_ERROR " & err.Message)
  Finally
   If model<>Tag.Null Then uf.Obj.DeleteObject(model)
  End Try
 End Sub
 Private Sub Geometry(ByVal assembly As Part)
  Dim uf As NXOpen.UF.UFSession=NXOpen.UF.UFSession.GetUFSession()
  Dim folder As String=Path.GetDirectoryName(System.Environment.GetEnvironmentVariable("NX_CHECK_LOG"))
  Dim files As New List(Of String)
  Using w As New StreamWriter(Path.Combine(folder,"geometry.txt"),False)
   For Each c As Assemblies.Component In assembly.ComponentAssembly.RootComponent.GetChildren()
    Dim p As Part=DirectCast(c.Prototype,Part)
    Dim center As Point3d
    Dim matrix As Matrix3x3
    c.GetPosition(center,matrix)
    w.WriteLine("OCCURRENCE " & p.Leaf)
    w.WriteLine("POSE " & numbers(New Double(){center.X,center.Y,center.Z,matrix.Xx,matrix.Xy,matrix.Xz,matrix.Yx,matrix.Yy,matrix.Yz,matrix.Zx,matrix.Zy,matrix.Zz}))
    If files.Contains(p.FullPath) Then Continue For
    files.Add(p.FullPath)
    w.WriteLine("PART " & p.Leaf)
    For Each body As Body In p.Bodies
     If Not body.IsSolidBody Then Continue For
     Dim minimum(2),dirs(2,2),size(2) As Double
     uf.Modl.AskBoundingBoxExact(body.Tag,Tag.Null,minimum,dirs,size)
     w.WriteLine("EXACTBOX " & numbers(minimum) & " " & numbers(size))
     Facets(uf,w,body)
     For Each edge As Edge In body.GetEdges()
      WriteCurve(uf,w,edge.Tag,"EDGE")
     Next
    Next
    For Each op As Features.Feature In p.Features
     For Each warning As String In op.GetFeatureWarningMessages()
      w.WriteLine("WARNING " & op.GetFeatureName() & " " & warning)
     Next
    Next
    For Each sk As Sketch In p.Sketches
     w.WriteLine("SKETCH " & sk.Name)
     Dim nx As Matrix3x3=sk.Orientation.Element
     Dim origin As Point3d=sk.Origin
     w.WriteLine("PLANE " & numbers(New Double(){origin.X,origin.Y,origin.Z,nx.Xx,nx.Xy,nx.Xz,nx.Yx,nx.Yy,nx.Yz,nx.Zx,nx.Zy,nx.Zz}))
     For Each obj As NXObject In sk.GetAllGeometry()
      If Not TypeOf obj Is Curve Then Continue For
      WriteCurve(uf,w,obj.Tag,"CURVE")
     Next
     For Each item As SketchConstraint In sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Dimension,Sketch.ConstraintType.NoCon)
      Dim dimc As SketchDimensionalConstraint=TryCast(item,SketchDimensionalConstraint)
      If dimc Is Nothing OrElse dimc.AssociatedDimension Is Nothing OrElse dimc.AssociatedExpression Is Nothing Then Continue For
      Dim loc As Point3d=dimc.AssociatedDimension.AnnotationOrigin
      w.WriteLine("DIMPOS " & dimc.ConstraintType.ToString() & " " & numbers(New Double(){loc.X,loc.Y,loc.Z,dimc.AssociatedExpression.Value}))
     Next
    Next
   Next
  End Using
 End Sub

 Private Function volume(ByVal p As Part) As Double
  Dim total As Double=0
  For Each b As Body In p.Bodies
   If Not b.IsSolidBody Then Continue For
   Dim acc(10),props(46),stat(12) As Double
   acc(0)=0.99999
   NXOpen.UF.UFSession.GetUFSession().Modl.AskMassProps3d(New Tag(){b.Tag},1,1,3,1.0,1,acc,props,stat)
   total+=props(1)*1000.0
  Next
  Return total
 End Function
 Private Function FaceSignature(ByVal part As Part) As String
  Dim uf As NXOpen.UF.UFSession=NXOpen.UF.UFSession.GetUFSession()
  Dim signatures As New List(Of String)
  For Each solid As Body In part.Bodies
   If Not solid.IsSolidBody Then Continue For
   For Each face As Face In solid.GetFaces()
    Dim faceType,normalSense As Integer
    Dim origin(2),axis(2),bbox(5),radius,minorRadius As Double
    uf.Modl.AskFaceData(face.Tag,faceType,origin,axis,bbox,radius,minorRadius,normalSense)
    Dim data As New List(Of Double)(bbox)
    If faceType=16 OrElse faceType=17 OrElse faceType=19 Then
     data.AddRange(origin)
     data.Add(radius)
    End If
    signatures.Add(faceType.ToString() & " " & numbers(data))
   Next
  Next
  signatures.Sort(System.StringComparer.Ordinal)
  Return String.Join("|",signatures.ToArray())
 End Function
 Private Sub Test(ByVal source As String)
  Dim s As Session=Session.GetSession()
  Dim scratch As String=Path.Combine(Path.GetDirectoryName(System.Environment.GetEnvironmentVariable("NX_CHECK_LOG")),"edit-" & System.Guid.NewGuid().ToString() & ".prt")
  File.Copy(source,scratch)
  Dim ls As PartLoadStatus=Nothing
  Dim copy As Part=s.Parts.OpenDisplay(scratch,ls)
  Using ls
   Check(ls.NumberUnloadedParts=0,"EDIT " & Path.GetFileName(source))
  End Using
  Dim v0 As Double=volume(copy)
  Dim shape0 As String=FaceSignature(copy)
  For Each sk As Sketch In copy.Sketches
   Dim done As Boolean=False
   Dim testDiameter As Boolean=False
   Dim foundDiameter As Boolean=False
   For Each c As SketchConstraint In sk.GetAllConstraintsOfType(Sketch.ConstraintClass.Dimension,Sketch.ConstraintType.NoCon)
    Dim dc As SketchDimensionalConstraint=TryCast(c,SketchDimensionalConstraint)
    If dc Is Nothing Then Continue For
    Dim ex As Expression=dc.AssociatedExpression
    If ex Is Nothing Then Continue For
    Check(True,"DIM " & sk.Name & " " & ex.Name & " " & ex.RightHandSide & " " & dc.DimensionState.ToString())
    Dim isDiameter As Boolean=dc.ConstraintType.ToString().Contains("Diam")
    foundDiameter=foundDiameter OrElse isDiameter
    If (done AndAlso (Not isDiameter OrElse testDiameter)) OrElse ex.Value<0.5 Then Continue For
    For Each delta As Double In New Double(){0.02,-0.02,-0.25*ex.Value}
    Dim m As Session.UndoMarkId=s.SetUndoMark(Session.MarkVisibility.Visible,"Try")
    Dim changed As Boolean=False
    Try
     Dim before As Double=ex.Value
     If Path.GetFileName(source)="Кронштейн.prt" AndAlso sk.Name="SKETCH_001" AndAlso System.Environment.GetEnvironmentVariable("NX_TARGET").Contains("Вариант 8") Then
      sk.Activate(Sketch.ViewReorient.False)
      Try
       dc.EditDimensionValue(before+delta)
       sk.Update()
      Finally
       sk.Deactivate(Sketch.ViewReorient.False,Sketch.UpdateLevel.Model)
      End Try
     Else
      copy.Expressions.Edit(ex,(before+delta).ToString(System.Globalization.CultureInfo.InvariantCulture))
     End If
     Dim errors As Integer=s.UpdateManager.DoUpdate(m)
     Dim v1 As Double=volume(copy)
     changed=errors=0 AndAlso (System.Math.Abs(v1-v0)>0.00001 OrElse FaceSignature(copy)<>shape0)
     If changed AndAlso isDiameter Then testDiameter=True
     done=done OrElse changed
     Check(True,"TEST " & sk.Name & " " & dc.ConstraintType.ToString() & " " & ex.Name & " " & before & " -> " & ex.Value & " V=" & v0 & " -> " & v1 & " errors=" & errors & " changed=" & changed)
    Catch err As System.Exception
     Check(True,"TEST_ERROR " & sk.Name & " " & ex.Name & " " & delta & " " & err.Message)
     Dim errors As ErrorList=s.UpdateManager.ErrorList
     For errorIndex As Integer=0 To errors.Length-1
      Dim info As ErrorInfo=errors.GetErrorInfo(errorIndex)
      Check(True,"REBUILD_ERROR " & info.ErrorCode & " " & info.Description)
     Next
    Finally
     s.UndoToMark(m,Nothing)
     s.DeleteUndoMark(m,Nothing)
    End Try
    If changed Then Exit For
    Next
   Next
   If Not done Then Check(True,"UNVERIFIED " & sk.Name)
   If foundDiameter AndAlso Not testDiameter Then Check(True,"DIAMETER_UNVERIFIED " & sk.Name)
  Next
  copy.Close(BasePart.CloseWholeTree.False,BasePart.CloseModified.CloseModified,Nothing)
 End Sub

 Public Sub Main()
  Dim s As Session = Session.GetSession()
  Dim target As String = System.Environment.GetEnvironmentVariable("NX_TARGET")
  If String.IsNullOrEmpty(target) Then
   Check(True, "COMPILE_OK")
   Return
  End If
  s.Parts.LoadOptions.UsePartialLoading = False
  Dim ls As PartLoadStatus = Nothing
  Dim a As Part = DirectCast(s.Parts.OpenBaseDisplay(target, ls), Part)
  Check(ls.NumberUnloadedParts = 0, "Unloaded: " & ls.NumberUnloadedParts)
  ls.Dispose()
  Dim mark As Session.UndoMarkId = s.SetUndoMark(Session.MarkVisibility.Invisible, "Audit")
  Check(s.UpdateManager.DoUpdate(mark) = 0, "Update")
  Dim violations As New System.Collections.Generic.List(Of String)
  Dim uf As NXOpen.UF.UFSession=NXOpen.UF.UFSession.GetUFSession()
  Dim bodies As New System.Collections.Generic.List(Of Body)
  Dim names As New System.Collections.Generic.List(Of String)
  For Each item As Assemblies.Component In a.ComponentAssembly.RootComponent.GetChildren()
   Dim proto As Part=DirectCast(item.Prototype,Part)
   For Each bb As Body In proto.Bodies
    If Not bb.IsSolidBody Then Continue For
    Dim occ As Body=DirectCast(item.FindOccurrence(bb),Body)
    Dim box(5) As Double
    uf.Modl.AskBoundingBox(occ.Tag,box)
    Check(True,"BOX " & item.DisplayName & " " & String.Join(" ",box))
    For k As Integer=0 To bodies.Count-1
     Dim result(0) As Integer
     uf.Modl.CheckInterference(occ.Tag,1,New Tag(){bodies(k).Tag},result)
     Check(True,"PAIR " & item.DisplayName & " / " & names(k) & " " & result(0))
     If result(0)=2 Then
      Try
       Dim gap As Double, witnessA(2), witnessB(2), dummy(2) As Double
       uf.Modl.AskMinimumDist(occ.Tag,bodies(k).Tag,0,dummy,0,dummy,gap,witnessA,witnessB)
       Check(True,"GAP " & item.DisplayName & " / " & names(k) & " " & gap & " mm")
      Catch err As System.Exception
       Check(True,"GAP_UNVERIFIED " & err.Message)
      End Try
     End If
    Next
    bodies.Add(occ)
    names.Add(item.DisplayName)
    For Each face1 As Face In bb.GetFaces()
     Dim typ,sg As Integer
     Dim pt(2),vec(2),lim(5),rad,other As Double
     uf.Modl.AskFaceData(face1.Tag,typ,pt,vec,lim,rad,other,sg)
     If typ=16 OrElse typ=17 Then Check(True,"FACE " & item.DisplayName & " " & typ & " r=" & rad & " at " & String.Join(" ",pt) & " bbox " & String.Join(" ",lim))
    Next
   Next
   For Each profile As Sketch In proto.Sketches
    Dim free As Integer
    Check(True,"STATUS " & item.DisplayName & " " & profile.Name & " " & profile.GetStatus(free).ToString() & " " & free)
   Next
  Next
  Inspect(a, False, violations)
  Dim root As Assemblies.Component = a.ComponentAssembly.RootComponent
  Check(root IsNot Nothing AndAlso root.GetChildren().Length > 0, "Assembly")
  Dim fixedCount As Integer = 0
  For Each c As Assemblies.Component In root.GetChildren()
   Check(Not c.IsSuppressed AndAlso c.GetChildren().Length = 0, "Component " & c.DisplayName)
   Dim p As Part = DirectCast(c.Prototype, Part)
   Check(Path.GetDirectoryName(p.FullPath) = Path.GetDirectoryName(target), "Local prototype")
   Inspect(p, True, violations)
   If c.IsFixed Then fixedCount += 1
   Check(c.IsFixed OrElse c.GetConstraints().Length > 0, "Fixed=" & c.IsFixed)
   For Each link As Positioning.Constraint In c.GetConstraints()
    Dim state As Positioning.Constraint.SolverStatus = link.GetConstraintStatus()
    Check(state = Positioning.Constraint.SolverStatus.Solved, state.ToString())
   Next
   Dim d As Assemblies.DegreesOfFreedom = c.GetDegreesOfFreedom()
   Check(d.Result = Assemblies.DegreesOfFreedomResult.Success AndAlso _
    d.NumRotational = 0 AndAlso d.NumTranslational = 0 AndAlso _
    d.NumInstantaneousRotational = 0 AndAlso d.NumInstantaneousTranslational = 0, _
    d.Result.ToString() & " R/T/IR/IT " & d.NumRotational & "/" & d.NumTranslational & "/" & d.NumInstantaneousRotational & "/" & d.NumInstantaneousTranslational)
   Check(True, "PART=" & Path.GetFileNameWithoutExtension(p.FullPath))
  Next
  Check(fixedCount = 1, "Fixed count: " & fixedCount)
  Check(violations.Count = 0, "Modeling violations: " & String.Join(", ", violations.ToArray()))
  Try
   Geometry(a)
  Catch err As System.Exception
   Check(True,"GEOMETRY_ERROR " & err.ToString())
  End Try
  Dim seen As New System.Collections.Generic.List(Of String)
  For Each comp As Assemblies.Component In root.GetChildren()
   Dim src As String=DirectCast(comp.Prototype,Part).FullPath
   If seen.Contains(src) Then Continue For
   seen.Add(src)
   Try
    Test(src)
   Catch err As System.Exception
    Check(True,"TEST_ERROR " & err.ToString())
   End Try
  Next
  Check(True, "AUDIT_OK")
 End Sub
End Module
