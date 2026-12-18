param(
 [Parameter(Mandatory)][ValidateSet('Sheet','Probe','Compile','Build','Audit')][string]$Action,
 [ValidateRange(1,27)][int]$Number
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$work = Join-Path $root '.work'
$verification = Join-Path $root 'verification'
if ($Action -in 'Sheet','Build','Audit') {
 if (!$Number) { throw 'Specify -Number 1..27' }
 $row = @(Import-Csv "$PSScriptRoot/catalog.csv" -Encoding UTF8 | Where-Object { [int]$_.number -eq $Number })
 if ($row.Count -ne 1) { throw 'Invalid catalog' }
 $id = '{0:D2}' -f $Number
 $work = Join-Path $work $id
 $folder = Join-Path $root "Вариант $Number"
 $target = Join-Path $folder "$($row[0].name).prt"
 if ($Action -eq 'Sheet') {
  $python = Join-Path (Split-Path (Get-Command node).Path) '../../python/python.exe'
  if (!(Test-Path $python)) { $python = 'python' }
  & $python -X utf8 "$PSScriptRoot/sheet.py" $Number
  if ($LASTEXITCODE) { throw 'Sheet extraction failed' }
  return
 }
}
$runner = Join-Path $env:UGII_BASE_DIR 'NXBIN/run_journal.exe'
$null = New-Item -ItemType Directory -Force -Path $work
$log = Join-Path $work "$Action-$([guid]::NewGuid()).log"
$env:NX_CHECK_LOG = $log
$env:NX_TARGET = $null
switch ($Action) {
 Probe { $journal = "$PSScriptRoot/probe.vb"; $expected = 'NXOPEN_OK 0' }
 Compile { $journal = "$verification/geometrycheck.vb"; $expected = 'COMPILE_OK' }
 Build {
  $journal = "$verification/$id/build.vb"
  if (!(Test-Path $journal) -or !(Test-Path "$verification/$id/parts.txt")) { throw 'Missing build.vb or parts.txt' }
  if (Test-Path -LiteralPath $folder) { throw 'Output exists. Preserve existing work before rebuilding.' }
  $null = New-Item -ItemType Directory -Path $folder
  $env:NX_TARGET = $target
  $expected = 'BUILD_OK'
 }
 Audit {
  $journal = "$verification/geometrycheck.vb"
  if (!(Test-Path -LiteralPath $target)) { throw "Missing $target" }
  $env:NX_TARGET = $target
  $expected = 'AUDIT_OK'
 }
}
Write-Output $log
& $runner $journal
if ($LASTEXITCODE -ne 0 -or !(Test-Path $log)) { throw "NX failed ($LASTEXITCODE)" }
$lines = @(Get-Content $log -Encoding UTF8)
$lines
if ($lines[-1] -cne $expected) { throw 'Missing success marker' }
if ($Action -eq 'Build' -and !(Test-Path -LiteralPath $target)) { throw 'Assembly missing' }
if ($Action -eq 'Audit') {
 $wanted = @(Get-Content "$verification/$id/parts.txt" -Encoding UTF8)
 $actual = @($lines | Where-Object { $_ -clike 'PART=*' } | ForEach-Object { $_.Substring(5) })
 if (!$wanted.Count -or (Compare-Object $wanted $actual -CaseSensitive)) { throw 'Component mismatch' }
 $files = @(Get-ChildItem -LiteralPath $folder -Filter *.prt -File | ForEach-Object BaseName)
 $names = @($wanted | Sort-Object -Unique) + $row[0].name
 if (Compare-Object $names $files -CaseSensitive) { throw 'File mismatch' }
 Write-Output 'FILES_OK'
}
