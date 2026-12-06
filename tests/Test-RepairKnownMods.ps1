$ErrorActionPreference='Stop'
$repo=Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$fixture=Join-Path $repo 'build\test-repair'
if(Test-Path -LiteralPath $fixture){throw 'Fixture already exists. Use a fresh checkout or rename build/test-repair.'}
$support=Join-Path $fixture 'support'
$mods=Join-Path $fixture 'mods'
$game=Join-Path $fixture 'game'
$installed=Join-Path $game 'BepInEx\plugins\BrownDustX\mods\BD2MM'
New-Item -ItemType Directory -Path $support -Force|Out-Null
Copy-Item -LiteralPath (Join-Path $repo 'tools\Repair-KnownMods.ps1') -Destination (Join-Path $support 'Repair-KnownMods.ps1')
$cases=@()
foreach($name in @('one','two','three')){
    $case=@{name=$name;json_name="$name.json";skel_name="$name.skel";atlas_name="$name.atlas"}
    foreach($root in @($mods,$installed)){
        $folder=Join-Path $root $name
        New-Item -ItemType Directory -Path $folder -Force|Out-Null
        foreach($ext in @('json','skel','atlas')){
            $path=Join-Path $folder "$name.$ext"
            [IO.File]::WriteAllText($path,"test-$name-$ext")
            $case[$ext+'_sha256']=(Get-FileHash -LiteralPath $path).Hash.ToLowerInvariant()
        }
        [IO.File]::WriteAllText((Join-Path $folder 'preserve.txt'),'untouched')
    }
    $cases+=$case
}
$cases|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $support 'known-mod-cases.json') -Encoding UTF8
$script=Join-Path $support 'Repair-KnownMods.ps1'
& $script -GameRoot $game -ModsRoot $mods -CheckOnly
& $script -GameRoot $game -ModsRoot $mods
if(@(Get-ChildItem -LiteralPath $fixture -File -Recurse -Filter '*.json.bdx-disabled').Count -ne 6){throw 'Six backups expected.'}
& $script -GameRoot $game -ModsRoot $mods
& $script -GameRoot $game -ModsRoot $mods -Rollback
if(@(Get-ChildItem -LiteralPath $fixture -File -Recurse -Filter '*.json.bdx-disabled').Count -ne 0){throw 'Rollback failed.'}
foreach($root in @($mods,$installed)){foreach($case in $cases){
    $folder=Join-Path $root $case.name
    if((Get-FileHash -LiteralPath (Join-Path $folder $case.json_name)).Hash.ToLowerInvariant() -ne $case.json_sha256){throw 'Original JSON not restored.'}
    if((Get-Content -LiteralPath (Join-Path $folder 'preserve.txt') -Raw) -ne 'untouched'){throw 'Unrelated file changed.'}
}}
[IO.File]::WriteAllText((Join-Path $mods 'one\one.skel'),'different skeleton')
& $script -ModsRoot (Join-Path $mods 'one')
if(-not (Test-Path -LiteralPath (Join-Path $mods 'one\one.json'))){throw 'Unverified skeleton must not be selected.'}
Write-Output 'PASS: default file discovery, check-only, six repairs, repeat repair, rollback, preservation and unverified-version skip.'
