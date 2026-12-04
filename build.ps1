# 用 Unity batchmode 构建 Windows x64
#   .\build.ps1
#   .\build.ps1 -Unity "E:\UnityGroup\2020.3.10f1\Editor\Unity.exe"
param(
    [string]$Unity = 'C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$log = Join-Path $root 'build.log'

if (-not (Test-Path $Unity)) {
    throw "找不到 Unity 编辑器：$Unity`n用 -Unity 指定路径，或先安装 Unity 2019.3.2f1。"
}

Write-Host "==> Unity: $Unity"
Write-Host "==> 工程: $root"

& $Unity -batchmode -quit -nographics `
    -projectPath $root `
    -executeMethod BuildAngryBird.BuildWindows `
    -buildTarget Win64 `
    -logFile $log

$exe = Join-Path $root 'Build\AngryBird.exe'
if (-not (Test-Path $exe)) {
    Write-Host '==> 构建失败，build.log 末尾：'
    Get-Content $log -Tail 40 -ErrorAction SilentlyContinue
    throw '没有生成 Build\AngryBird.exe'
}

Write-Host "完成：$exe"