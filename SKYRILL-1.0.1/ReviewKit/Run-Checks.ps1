# SKYRILL 1.0.1 | Windows / PowerShell 7. Run in a fresh shell.
# Verifies an allowlist before compiling. No downloads or policy changes.
[CmdletBinding()]
param(
    [string]$Unity,
    [string]$OutputParent = [IO.Path]::GetTempPath(),
    [switch]$CheckFilesOnly,
    [switch]$LogicOnly
)
Set-StrictMode -Version Latest
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$paths=[ordered]@{}
function Assert-Digest([string]$Path,[string]$Expected) {
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ine $Expected) {throw "Digest differs - $Path"}
}
foreach($line in (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'source.sha256') -Encoding UTF8)){
    if ($line -cnotmatch '^([a-f0-9]{64})  ([a-zA-Z0-9._-]+(?:/[a-zA-Z0-9._-]+)*)$') {throw 'Invalid source manifest.'}
    $name=$Matches[2]
    if ($paths.Contains($name) -or $name.Split('/') -contains '..' -or $name.Split('/') -contains '.') {throw 'Invalid relative path.'}
    $paths[$name]=$Matches[1]
    Assert-Digest (Join-Path $root $name) $paths[$name]
}
$projectFiles=@($paths.Keys | Where-Object { $_.StartsWith('Reference/') })
if ($paths.Count -ne 41 -or $projectFiles.Count -ne 32) {throw 'Source manifest incomplete.'}
Write-Output 'FILES PASS 41/41, including 32 Unity project files'
if ($CheckFilesOnly){return}
if ($LogicOnly -and $Unity) {throw 'Select -LogicOnly or -Unity.'}
$dest=Join-Path (Resolve-Path -LiteralPath $OutputParent).Path ('SKYRILL-'+[Guid]::NewGuid().ToString('N').Substring(0,10))
if(Test-Path -LiteralPath $dest){throw 'Choose a new directory.'}
[void][IO.Directory]::CreateDirectory($dest)
Write-Output "New output folder - $dest"
function Assert-Traces([string]$Folder) {
    foreach($n in 'baseline.csv','recovery.csv','fracture.csv') {
        $digest=(Get-FileHash -LiteralPath (Join-Path $PSScriptRoot ('evidence/'+$n)) -Algorithm SHA256).Hash
        Assert-Digest (Join-Path $Folder $n) $digest
        Write-Output "TRACE PASS $n $digest"
    }
}
if (!$Unity) {
    $src=Join-Path $root 'Reference/Assets'
    $compile=@('Skyrill/Sim.cs','Skyrill/Plans.cs','Skyrill/Tour.cs','Skyrill/Checks.cs','Skyrill/Playback.cs','Editor/CrossCheck.cs')
    foreach($q in $compile){if(!$paths.Contains('Reference/Assets/'+$q)){throw 'Missing C# file in manifest.'}}
    $projectCode=@($compile | ForEach-Object {Join-Path $src $_})
    if ('Skyrill.Run' -as [type]) {throw 'A different run may already be loaded. Start in a fresh PowerShell 7 session.'}
    Add-Type -LiteralPath $projectCode
    $base=[Skyrill.Checks]::All()
    $extended=[SkyrillReview.CrossCheck]::RunChecks($dest)
    if (!$base.StartsWith('PASS checks=1053 boundary=47 ') -or !$extended.Contains('restored=762')) {throw 'Missing checks.'}
    Write-Output $base
    Write-Output $extended
    Assert-Traces $dest
    Write-Output 'LOGIC PASS | 3 complete routes, 3639 inputs. For scene and display checks also use -Unity.'
    return
}
$Unity=(Resolve-Path -LiteralPath $Unity).Path
if((Split-Path -Leaf $Unity) -ine 'Unity.exe' -or (Get-Item -LiteralPath $Unity).VersionInfo.ProductVersion -notmatch '^6000\.7\.0f1(?:_|$)'){
    throw 'Choose the installed Windows Unity Editor 6000.7.0f1 Unity.exe.'
}
foreach ($n in $projectFiles) {
    $copy=Join-Path $dest $n
    [void][IO.Directory]::CreateDirectory((Split-Path -Parent $copy))
    Copy-Item -LiteralPath (Join-Path $root $n) -Destination $copy
    Assert-Digest $copy $paths[$n]
}
$project=Join-Path $dest 'Reference'
function Invoke-SkyrillEditor([string]$Action,[string[]]$Markers){
    $log=Join-Path $dest ($Action+'.log')
    $params=@('-batchmode','-nographics','-projectPath',('"'+$project+'"'),'-executeMethod',('Skyrill.PostCheck.'+$Action),'-logFile',('"'+$log+'"'))
    if($Action -eq 'Verify'){$params+='-quit'}
    $proc=Start-Process -FilePath $Unity -ArgumentList $params -PassThru -WindowStyle Hidden
    if(!$proc.WaitForExit(600000)){throw "Editor timeout. Inspect $log and close the test instance before retrying."}
    if($proc.ExitCode -ne 0){throw "Exit $($proc.ExitCode). Inspect $log"}
    $raw=[IO.File]::ReadAllText($log)
    if($raw -match 'error CS\d+|warning CS\d+|Exception:|REVIEW FAIL|SKYRILL: PLAY FAIL|Aborting batchmode'){throw "Editor diagnostic in $log"}
    $lines=$raw -split '\r?\n'
    foreach($expected in $Markers) {
        if($lines -cnotcontains $expected){throw "Missing $expected in $log"}
        Write-Output $expected
    }
    foreach($file in $projectFiles){Assert-Digest (Join-Path $dest $file) $paths[$file]}
    Write-Output "$Action PASS exit=0"
}
Invoke-SkyrillEditor 'Verify' @(
    'SKYRILL: PASS checks=1053 boundary=47 frames=997 gates=200,399,596,901 bolts=12 falls=0 flips=7 liveJet=194 grounded=274',
    'SKYRILL: RENDER OK screenshots=9 steps=997 ticks=901 bolts=12',
    'REVIEW PASS baseline inputs=997 gates=200,399,596,901 ticks=901 bolts=12 falls=0 enter=reset',
    'REVIEW PASS recovery inputs=1446 gates=318,593,817,1165 ticks=1165 bolts=12 falls=2 enter=reset',
    'REVIEW PASS fracture inputs=1196 gates=200,399,795,1100 ticks=1100 bolts=12 falls=1 enter=reset',
    'REVIEW PASS break=642 respawn=698 still_broken=761 restored=762 re_landed=812',
    'REVIEW PASS cadence=5/24/30/60/90/120/144/240 step=53 restore=paused input=tap focus=paused',
    'REVIEW PASS viewport=6 aspect=16/9',
    'REVIEW PASS bolt_boundaries=72 gate_cases=192 jet_phases=288 flag_respawns=4 rail_period=192 cooldown=9/10 pause=181',
    'SKYRILL: SUITE PASS 1.0.1 routes=3 inputs=3639 frames=32'
)
Assert-Traces (Join-Path $project 'ExtraProof')
$seen=@{}
foreach($line in (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'evidence/frames.sha256') -Encoding UTF8)) {
    if($line -cnotmatch '^([0-9a-f]{64})  ((?:ProofLocal|ExtraProof)/[a-z]+-[0-9]+\.png)$'){throw 'Invalid frame list.'}
    $f=$Matches[2]
    if($seen.ContainsKey($f)){throw 'Duplicate frame.'}
    $seen[$f]=$true
    Assert-Digest (Join-Path $project $f) $Matches[1]
}
if ($seen.Count -ne 32){throw 'Incomplete image verification.'}
Invoke-SkyrillEditor 'Play' @('SKYRILL: PLAY started Unity 6000.7.0f1','SKYRILL: PLAY PASS demo=997 userTicks=0 falls=0')
Write-Output 'UNITY PASS | 3 routes, 3639 inputs, 32 PNG files and 3 CSV files match.'
