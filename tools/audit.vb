Option Strict On
Imports NXOpen
Imports System.IO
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
  Check(True, "AUDIT_OK")
 End Sub
End Module
