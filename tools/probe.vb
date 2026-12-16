Imports NXOpen
Module Probe
 Public Sub Main()
  Dim s As Session = Session.GetSession()
  System.IO.File.WriteAllText(System.Environment.GetEnvironmentVariable("NX_CHECK_LOG"), "NXOPEN_OK " & s.Parts.ToArray().Length)
 End Sub
End Module
