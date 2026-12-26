# Tested in PowerShell 7 on Windows. No download, no edits to the source project.
[CmdletBinding()]
param(
    [string]$Unity,
    [string]$Source = (Join-Path (Split-Path -Parent $PSScriptRoot) 'skyrill-1.0.0'),
    [string]$OutputParent = [System.IO.Path]::GetTempPath(),
    [switch]$CheckFilesOnly
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$Source = (Resolve-Path -LiteralPath $Source -ErrorAction Stop).Path
$known = [ordered]@{}
foreach ($line in (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'original.sha256') -Encoding UTF8)) {
    if ($line -cnotmatch '^([0-9a-f]{64})  ([A-Za-z0-9_.-]+(?:/[A-Za-z0-9_.-]+)*)$') {throw 'Invalid manifest format.'}
    $hash = $Matches[1]
    $relative = $Matches[2]
    if (($relative.Split('/') -contains '..') -or ($relative.Split('/') -contains '.') -or $known.Contains($relative)) { throw 'Invalid or repeated file.' }
    $known[$relative] = $hash
}
$projectFiles = @($known.Keys | Where-Object { $_.StartsWith('Reference/') })
if ($known.Count -ne 37 -or $projectFiles.Count -ne 28) {throw 'Unexpected delivery manifest.'}
function Assert-SourceHash([string]$FullPath,[string]$Expected) {
    if ((Get-FileHash -LiteralPath $FullPath -Algorithm SHA256).Hash -ine $Expected) { throw "Source differs from the delivered version - $FullPath" }
}
foreach ($name in $known.Keys) { Assert-SourceHash (Join-Path $Source $name) $known[$name] }
Write-Output 'FILES PASS 37/37 SHA256 including 28 Unity inputs'
if ($CheckFilesOnly) { return }
if ([string]::IsNullOrWhiteSpace($Unity)) { throw 'Provide -Unity with the installed Unity.exe path, or use -CheckFilesOnly.' }
$Unity = (Resolve-Path -LiteralPath $Unity).Path
$version = (Get-Item -LiteralPath $Unity).VersionInfo.ProductVersion
if ((Split-Path -Leaf $Unity) -ine 'Unity.exe' -or $version -notmatch '^6000\.7\.0f1(?:_|$)') { throw 'Select the Windows Unity Editor 6000.7.0f1 Unity.exe.' }
$parent = (Resolve-Path -LiteralPath $OutputParent).Path
$target = Join-Path $parent ('Skyrill-' + [Guid]::NewGuid().ToString('N').Substring(0,10))
if (Test-Path -LiteralPath $target) { throw 'The output directory already exists.' }
$project = Join-Path $target 'Reference'
[void][System.IO.Directory]::CreateDirectory($project)
Write-Output "Review directory - $target"
foreach ($name in $projectFiles) {
    $out = Join-Path $target $name
    [void][System.IO.Directory]::CreateDirectory((Split-Path -Parent $out))
    Copy-Item -LiteralPath (Join-Path $Source $name) -Destination $out
    Assert-SourceHash $out $known[$name]
}
function Invoke-UnityReview([string]$Label,[string]$Method,[string[]]$Expected) {
    $log = Join-Path $target ($Label + '.log')
    $params = @('-batchmode','-nographics','-projectPath',('"' + $project + '"'),'-executeMethod',$Method,'-logFile',('"' + $log + '"'))
    if ($Label -ne 'Play') { $params += '-quit' }
    $editor = Start-Process -FilePath $Unity -ArgumentList $params -PassThru -WindowStyle Hidden
    if (-not $editor.WaitForExit(600000)) { throw "$Label exceeded 10 minutes. Inspect the process and $log before retrying." }
    if ($editor.ExitCode -ne 0) { throw "$Label exited with $($editor.ExitCode). Inspect $log" }
    $content = [IO.File]::ReadAllText($log)
    if ($content -match 'error CS\d+|warning CS\d+|Exception:|REVIEW FAIL|SKYRILL: PLAY FAIL|Aborting batchmode') { throw "Check $log for errors." }
    $lines = $content -split '\r?\n'
    foreach ($expectedLine in $Expected) {
        if (-not ($lines -ccontains $expectedLine)) { throw "Missing '$expectedLine' in $log" }
        Write-Output $expectedLine
    }
    Write-Output "$Label PASS exit=0"
}
function Assert-ReviewFrame([string]$FullPath) {
    [byte[]]$bytes = [IO.File]::ReadAllBytes($FullPath)
    if ($bytes.Length -lt 600 -or ([BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') -or
        ([BitConverter]::ToString($bytes,16,8) -ne '00-00-01-90-00-00-00-E1')) {throw "Expected 400 x 225 PNG - $FullPath"}
}
Invoke-UnityReview 'Verify' 'Skyrill.PostCheck.Verify' @(
    'SKYRILL: PASS checks=1053 boundary=47 frames=997 gates=200,399,596,901 bolts=12 falls=0 flips=7 liveJet=194 grounded=274',
    'SKYRILL: RENDER OK screenshots=9 steps=997 ticks=901 bolts=12'
)
foreach ($id in '000','045','301','503','655','819','863','970','997') {
    Assert-ReviewFrame (Join-Path $project ("ProofLocal/screen-" + $id + '.png'))
}
if (@(Get-ChildItem -LiteralPath (Join-Path $project 'ProofLocal') -File -Filter '*.png').Count -ne 9) { throw 'Unexpected original frame count.' }
Invoke-UnityReview 'Play' 'Skyrill.PostCheck.Play' @(
    'SKYRILL: PLAY started Unity 6000.7.0f1',
    'SKYRILL: PLAY PASS demo=997 userTicks=0 falls=0'
)
foreach ($name in $projectFiles) { Assert-SourceHash (Join-Path $target $name) $known[$name] }
# Only the disposable copy gains a supplemental Editor script after the original runs.
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'CrossCheck.cs') -Destination (Join-Path $project 'Assets/Editor/CrossCheck.cs')
Invoke-UnityReview 'Extra' 'SkyrillReview.CrossCheck.Verify' @(
    'REVIEW PASS baseline inputs=997 gates=200,399,596,901 ticks=901 bolts=12 falls=0 enter=reset',
    'REVIEW PASS recovery inputs=1446 gates=318,593,817,1165 ticks=1165 bolts=12 falls=2 enter=reset',
    'REVIEW PASS bolt_boundaries=72 gate_cases=192 jet_phases=288 flag_respawns=4 rail_period=192 cooldown=9/10 pause=181'
)
foreach ($id in 'baseline-53','baseline-821','baseline-850','baseline-943','recovery-182','recovery-211','recovery-343','recovery-375','recovery-395','recovery-589','recovery-590','recovery-1446') {
    Assert-ReviewFrame (Join-Path $project ("ExtraProof/" + $id + '.png'))
}
if (@(Get-ChildItem -LiteralPath (Join-Path $project 'ExtraProof') -File -Filter '*.png').Count -ne 12) { throw 'Unexpected extra frame count.' }
foreach ($label in 'baseline','recovery') {
    $path = Join-Path $project ("ExtraProof/" + $label + '.csv')
    Assert-SourceHash $path (Get-FileHash -LiteralPath (Join-Path $PSScriptRoot ("evidence/" + $label + '.csv')) -Algorithm SHA256).Hash
}
foreach ($name in $projectFiles) { Assert-SourceHash (Join-Path $target $name) $known[$name] }
Write-Output 'ALL PASS - two complete routes, nine original frames, twelve additional frames, two matching traces'
Write-Output "Keep the two CSVs and PNGs as needed. Local Unity logs may contain device details. Outputs - $target"
