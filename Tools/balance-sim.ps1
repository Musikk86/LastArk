# Unity를 열지 않고 난이도 모의 전투를 돌리는 스크립트 (AI 작업용 밸런스 확인 도구)
# 사용: powershell -File Tools\balance-sim.ps1 [-Battles 20] [-SeedSet 0] [-Styles]
#   -Talents: 재능 발견 조건을 전투 한 번에 채우는 비율
#   -Styles: 무직 전투 방식을 섞은 파티(근접 2·원거리·마법·치유)의 적정 레벨 승률·행동 횟수
# 게임 코드(정의 데이터·전투·영웅)를 Tools\BalanceSim\UnityStubs.cs와 함께 .NET으로 컴파일해 실행한다.
# 결과는 Unity의 StageDifficultyReportTests와 같은 조건이지만, 실제 판정은 항상 Unity 에디터가 기준이다.
param(
    [int]$Battles = 20,
    [int]$SeedSet = 0,
    [switch]$Styles,
    [switch]$Talents,
    [string]$UnityVersion = "6000.6.12f1"
)

$ErrorActionPreference = "Stop"
$project = Split-Path -Parent $PSScriptRoot
$ed = "C:\Program Files\Unity\Hub\Editor\$UnityVersion\Editor\Data"
$dotnet = "$ed\NetCoreRuntime\dotnet.exe"
$csc = Get-ChildItem "$ed\DotNetSdk\sdk" -Recurse -Filter csc.dll | Where-Object { $_.FullName -like "*Roslyn\bincore*" } | Select-Object -First 1 -ExpandProperty FullName
$framework = Get-ChildItem "$ed\NetCoreRuntime\shared\Microsoft.NETCore.App" -Directory | Sort-Object Name | Select-Object -Last 1
$out = Join-Path $env:TEMP "LastArkBalanceSim"
New-Item -ItemType Directory -Force $out | Out-Null

$scripts = "$project\Assets\_Project\Scripts"
$sources = @()
$sources += Get-ChildItem "$scripts\Data" -Recurse -Filter *.cs | ForEach-Object FullName
$sources += Get-ChildItem "$scripts\Systems\Combat", "$scripts\Systems\Heroes" -Recurse -Filter *.cs | ForEach-Object FullName
$sources += "$scripts\Systems\Expedition\ExpeditionRecords.cs" # 재능 발견 기록 (게임과 같은 규칙)
$sources += @("IRandom.cs", "SeededRandom.cs", "WeightedRandom.cs", "IClock.cs") | ForEach-Object { "$scripts\Core\$_" }
$sources += Get-ChildItem "$PSScriptRoot\BalanceSim" -Filter *.cs | ForEach-Object FullName

$refs = Get-ChildItem $framework.FullName -Filter *.dll | Where-Object { ($_.Name -like "System*.dll" -and $_.Name -notlike "*.Native.dll") -or $_.Name -in @("mscorlib.dll", "netstandard.dll") } | ForEach-Object FullName
$newtonsoft = Join-Path $env:TEMP "LastArkCompileCheck\newtonsoft\package\Runtime\Newtonsoft.Json.dll"
if (Test-Path $newtonsoft) { $refs += $newtonsoft; Copy-Item $newtonsoft $out -Force }

$rsp = Join-Path $out "build.rsp"
$lines = @("-nologo", "-nostdlib", "-target:exe", "-langversion:9.0", "-nowarn:1701,1702,0649,0414", "-define:UNITY_EDITOR", "-out:$(Join-Path $out 'BalanceSim.dll')")
$lines += $refs | ForEach-Object { "-r:`"$_`"" }
$lines += $sources | ForEach-Object { "`"$_`"" }
Set-Content -Path $rsp -Value $lines -Encoding utf8
& $dotnet $csc "@$rsp"
if ($LASTEXITCODE -ne 0) { Write-Output "컴파일 실패"; exit 1 }

$config = @{ runtimeOptions = @{ tfm = "net8.0"; framework = @{ name = "Microsoft.NETCore.App"; version = $framework.Name } } } | ConvertTo-Json -Depth 5
Set-Content -Path (Join-Path $out "BalanceSim.runtimeconfig.json") -Value $config -Encoding utf8
$mode = if ($Talents) { "talents" } elseif ($Styles) { "styles" } else { "table" }
& $dotnet (Join-Path $out "BalanceSim.dll") $Battles $SeedSet $mode
