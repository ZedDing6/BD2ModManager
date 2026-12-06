[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$GameRoot,[Parameter(Mandatory=$true)][string]$SourceZip,[string]$Python='python',[string]$OutputRoot)
$ErrorActionPreference='Stop'
$scriptDir=Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot=Split-Path -Parent $scriptDir
if(-not $OutputRoot){$OutputRoot=Join-Path $repoRoot 'build'}
$OutputRoot=[IO.Path]::GetFullPath($OutputRoot)
$GameRoot=[IO.Path]::GetFullPath($GameRoot)
$SourceZip=(Resolve-Path -LiteralPath $SourceZip).Path
$compat=Get-Content -LiteralPath (Join-Path $repoRoot 'compatibility.json') -Raw -Encoding UTF8|ConvertFrom-Json
$assembly=Join-Path $GameRoot 'BrownDust II_Data\Managed\Assembly-CSharp.dll'
if((Get-FileHash -LiteralPath $assembly).Hash.ToLowerInvariant() -ne $compat.game_assembly_sha256){throw 'Unsupported game build; do not port by version number alone.'}
if((Get-FileHash -LiteralPath $SourceZip).Hash.ToLowerInvariant() -ne $compat.baseline_archive_sha256){throw 'Unexpected baseline archive.'}
New-Item -ItemType Directory -Path $OutputRoot -Force|Out-Null
$env:TEMP=$OutputRoot
$env:TMP=$OutputRoot
$env:PYTHONDONTWRITEBYTECODE='1'
$env:PYTHONUTF8='1'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=[IO.Compression.ZipFile]::OpenRead($SourceZip)
try{
    $entry=$zip.GetEntry('BepInEx/plugins/BrownDustX/lynesth.bd2.browndustx.dll')
    if($null -eq $entry){throw 'Baseline DLL missing.'}
    [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,(Join-Path $OutputRoot 'original.dll'),$true)
}finally{$zip.Dispose()}
Copy-Item -LiteralPath (Join-Path $GameRoot 'BepInEx\core\Mono.Cecil.dll') -Destination (Join-Path $OutputRoot 'Mono.Cecil.dll') -Force
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
foreach($tool in @('PortCore','ValidateCore')){
    & $compiler /nologo "/reference:$OutputRoot\Mono.Cecil.dll" "/out:$OutputRoot\$tool.exe" (Join-Path $scriptDir "$tool.cs")
    if($LASTEXITCODE -ne 0){throw "Compilation failed: $tool"}
}
$patched=Join-Path $OutputRoot 'lynesth.bd2.browndustx.dll'
& (Join-Path $OutputRoot 'PortCore.exe') (Join-Path $OutputRoot 'original.dll') $assembly $patched|Tee-Object -FilePath (Join-Path $OutputRoot 'port-report.txt')
if($LASTEXITCODE -ne 0){throw 'Port failed.'}
& $Python (Join-Path $scriptDir 'package_bdx.py') --source-zip $SourceZip --patched-dll $patched --output (Join-Path $OutputRoot 'BrownDustX-2.40.16.1.zip')
if($LASTEXITCODE -ne 0){throw 'Version-resource update or packaging failed.'}
& (Join-Path $OutputRoot 'ValidateCore.exe') $patched $assembly (Join-Path $OutputRoot 'original.dll')|Tee-Object -FilePath (Join-Path $OutputRoot 'validation.txt')
if($LASTEXITCODE -ne 0){throw 'Core validation failed; do not install.'}
if((Get-Item -LiteralPath $patched).VersionInfo.FileVersion -ne '2.40.16.1'){throw 'Windows version resource mismatch.'}
Write-Output "BUILD PASSED: $OutputRoot. No game files modified."
