# Unity를 열지 않고 C# 코드 컴파일 오류만 빠르게 확인하는 스크립트 (AI 작업 확인용)
# 사용: powershell -File Tools\compile-check.ps1
# Unity 에디터에 포함된 C# 컴파일러(Roslyn)를 사용한다. 실제 판정은 항상 Unity 에디터가 기준이다.
param(
    [string]$UnityVersion = "6000.6.12f1"
)

$ErrorActionPreference = "Stop"
$project = Split-Path -Parent $PSScriptRoot
$ed = "C:\Program Files\Unity\Hub\Editor\$UnityVersion\Editor\Data"
$dotnet = "$ed\NetCoreRuntime\dotnet.exe"
$csc = Get-ChildItem "$ed\DotNetSdk\sdk" -Recurse -Filter csc.dll | Where-Object { $_.FullName -like "*Roslyn\bincore*" } | Select-Object -First 1 -ExpandProperty FullName
$work = Join-Path $env:TEMP "LastArkCompileCheck"
$out = Join-Path $work "build"
New-Item -ItemType Directory -Force $out | Out-Null

# Newtonsoft.Json (Unity 에디터에 포함된 패키지에서 추출)
$newtonsoft = Join-Path $work "newtonsoft\package\Runtime\Newtonsoft.Json.dll"
if (-not (Test-Path $newtonsoft)) {
    $tgz = Get-ChildItem "$ed\Resources\PackageManager\Editor" -Filter "com.unity.nuget.newtonsoft-json-*.tgz" | Select-Object -First 1 -ExpandProperty FullName
    New-Item -ItemType Directory -Force (Join-Path $work "newtonsoft") | Out-Null
    tar -xzf $tgz -C (Join-Path $work "newtonsoft")
}

# 기본 라이브러리: 프로젝트 설정(Api Compatibility Level)이 .NET Standard 2.1이므로 Unity와 같은 참조를 쓴다.
# (예전에는 .NET Framework 4.7.1 참조를 썼으나, Unity가 만든 패키지 dll이 netstandard 2.1을 요구해 CS1705가 났다)
$ns21 = "$ed\NetStandard\ref\2.1.0\netstandard.dll"
$shims = "$ed\NetStandard\compat\2.1.0\shims\netfx"
if (Test-Path $ns21) {
    $baseRefs = @($ns21, "$shims\mscorlib.dll", "$shims\System.dll", "$shims\System.Core.dll")
} else {
    $api = "$ed\MonoBleedingEdge\lib\mono\4.7.1-api"
    $baseRefs = @("$api\mscorlib.dll", "$api\System.dll", "$api\System.Core.dll", "$api\Facades\netstandard.dll")
}
$unityEngine = Get-ChildItem "$ed\Managed\UnityEngine" -Filter "UnityEngine*.dll" | ForEach-Object FullName
$unityEditor = Get-ChildItem "$ed\Managed\UnityEngine" -Filter "UnityEditor*.dll" | ForEach-Object FullName
$nunit = Get-ChildItem "$ed\Resources\PackageManager\BuiltInPackages\com.unity.ext.nunit" -Recurse -Filter nunit.framework.dll | Select-Object -First 1 -ExpandProperty FullName

$failed = $false
function Invoke-Csc($name, $sources, $refs, $defines = "") {
    $rsp = Join-Path $out "$name.rsp"
    $lines = @("-nologo", "-nostdlib", "-target:library", "-langversion:9.0", "-nowarn:1701,1702,0649", "-out:$(Join-Path $out "$name.dll")")
    if ($defines) { $lines += "-define:$defines" }
    $lines += $refs | ForEach-Object { "-r:`"$_`"" }
    $lines += $sources | ForEach-Object { "`"$_`"" }
    Set-Content -Path $rsp -Value $lines -Encoding utf8
    Write-Output "=== $name ==="
    & $dotnet $csc "@$rsp"
    if ($LASTEXITCODE -ne 0) { $script:failed = $true; Write-Output "FAILED" } else { Write-Output "OK" }
}

# 패키지 어셈블리 (uGUI, TextMeshPro, Input System): Unity 에디터가 한 번 컴파일해 둔 dll을 참조한다
$scriptAssemblies = "$project\Library\ScriptAssemblies"
$packages = @("UnityEngine.UI.dll", "Unity.TextMeshPro.dll", "Unity.InputSystem.dll") | ForEach-Object { Join-Path $scriptAssemblies $_ }
foreach ($p in $packages) {
    if (-not (Test-Path $p)) { Write-Output "없음: $p (Unity 에디터로 프로젝트를 한 번 열어야 생성됨)"; exit 1 }
}
$unityEngine = $unityEngine + $packages

$scripts = "$project\Assets\_Project\Scripts"
$runtimeSrc = Get-ChildItem $scripts -Recurse -Filter *.cs | Where-Object { $_.FullName -notlike "$scripts\Editor\*" } | ForEach-Object FullName
# 1) 게임 빌드 설정 (UNITY_EDITOR 없음): 에디터 전용 코드가 빌드를 깨지 않는지 확인
Invoke-Csc "LastArk.Runtime.Player" $runtimeSrc ($baseRefs + $unityEngine + $newtonsoft)

# 2) 에디터 설정 (UNITY_EDITOR 있음): 에디터 도구와 테스트가 이것을 참조한다
Invoke-Csc "LastArk.Runtime" $runtimeSrc ($baseRefs + $unityEngine + $newtonsoft) "UNITY_EDITOR"

$editorSrc = Get-ChildItem "$scripts\Editor" -Recurse -Filter *.cs | ForEach-Object FullName
Invoke-Csc "LastArk.Editor" $editorSrc ($baseRefs + $unityEngine + $unityEditor + $newtonsoft + (Join-Path $out "LastArk.Runtime.dll")) "UNITY_EDITOR"

$testSrc = @(Get-ChildItem "$project\Assets\_Project\Tests" -Recurse -Filter *.cs | ForEach-Object FullName) + "$PSScriptRoot\CompileCheckStubs\LogAssertStub.cs"
Invoke-Csc "LastArk.Tests" $testSrc ($baseRefs + $unityEngine + $newtonsoft + $nunit + (Join-Path $out "LastArk.Runtime.dll")) "UNITY_EDITOR"

if ($failed) { exit 1 }
