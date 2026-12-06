[CmdletBinding()]
param([string]$GameRoot,[string]$ModsRoot,[switch]$CheckOnly,[switch]$Rollback)
$ErrorActionPreference='Stop'
$scriptDir=Split-Path -Parent $MyInvocation.MyCommand.Path
$cases=Get-Content -LiteralPath (Join-Path $scriptDir 'known-mod-cases.json') -Raw -Encoding UTF8|ConvertFrom-Json
if(-not $GameRoot -and -not $ModsRoot){throw 'Specify -GameRoot and/or -ModsRoot. See README.md.'}
$roots=@()
if($ModsRoot){$roots+=[IO.Path]::GetFullPath($ModsRoot)}
if($GameRoot){$roots+=[IO.Path]::GetFullPath((Join-Path $GameRoot 'BepInEx\plugins\BrownDustX\mods\BD2MM'))}
$roots=@($roots|Select-Object -Unique)
function Hash([string]$path){(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()}
$pending=[Collections.Generic.List[object]]::new()
$seen=@{}
foreach($root in $roots){
    if(-not (Test-Path -LiteralPath $root -PathType Container)){throw "Missing mod root: $root"}
    foreach($case in $cases){
        $suffix=if($Rollback){'.bdx-disabled'}else{''}
        $files=@(Get-ChildItem -LiteralPath $root -File -Recurse -Filter ($case.json_name+$suffix))
        foreach($file in $files){
            $path=[IO.Path]::GetFullPath($file.FullName)
            if(-not $path.StartsWith(($root.TrimEnd('\')+'\'),[StringComparison]::OrdinalIgnoreCase)){throw 'File escaped the selected mod root.'}
            if($seen.ContainsKey($path)){continue};$seen[$path]=$true
            if((Hash $path) -ne $case.json_sha256){Write-Output "SKIPPED different version: $path";continue}
            $folder=$file.DirectoryName
            $skel=Join-Path $folder $case.skel_name
            $atlas=Join-Path $folder $case.atlas_name
            if(-not $Rollback){
                if(-not (Test-Path -LiteralPath $skel) -or -not (Test-Path -LiteralPath $atlas)){Write-Output "SKIPPED missing companion files: $folder";continue}
                if((Hash $skel) -ne $case.skel_sha256 -or (Hash $atlas) -ne $case.atlas_sha256){Write-Output "SKIPPED unverified skeleton/atlas: $folder";continue}
                if(@(Get-ChildItem -LiteralPath $folder -File -Filter '*.json'|Where-Object{$_.FullName -ne $path}).Count -gt 0){Write-Output "SKIPPED multiple JSON files: $folder";continue}
            }
            $target=if($Rollback){Join-Path $folder $case.json_name}else{$path+'.bdx-disabled'}
            if(Test-Path -LiteralPath $target){throw "Destination already exists; preserving both files: $target"}
            $pending.Add([pscustomobject]@{source=$path;target=$target;sha256=$case.json_sha256})
        }
    }
}
foreach($item in $pending){Write-Output ('MATCH '+$item.source)}
if($CheckOnly){Write-Output ('CHECKED: matched='+$pending.Count+'; no files changed.');return}
if(@(Get-Process -Name 'BrownDust II','BD2ModManager' -ErrorAction SilentlyContinue).Count -gt 0){throw 'Exit BrownDust II and BD2ModManager, then run again.'}
$changed=[Collections.Generic.List[object]]::new()
try{
    foreach($item in $pending){
        # Recheck after preflight in case a sync or symlink already changed this path.
        if(-not (Test-Path -LiteralPath $item.source) -and (Test-Path -LiteralPath $item.target) -and (Hash $item.target) -eq $item.sha256){continue}
        if((Hash $item.source) -ne $item.sha256 -or (Test-Path -LiteralPath $item.target)){throw 'File changed during repair; stopping.'}
        Rename-Item -LiteralPath $item.source -NewName ([IO.Path]::GetFileName($item.target))
        $changed.Add($item)
        if((Hash $item.target) -ne $item.sha256){throw 'Post-write verification failed.'}
    }
}catch{
    foreach($item in $changed){if((Test-Path -LiteralPath $item.target) -and -not (Test-Path -LiteralPath $item.source)){Rename-Item -LiteralPath $item.target -NewName ([IO.Path]::GetFileName($item.source))}}
    throw
}
Write-Output ('COMPLETED: '+$(if($Rollback){'rollback'}else{'repair'})+'; changed='+$changed.Count)
Write-Output 'Original data is preserved. Restart the game and verify appearance and animations.'
