<#
.SYNOPSIS
    把 Assembly-CSharp.dll 反编译到 Skill 缓存。

.DESCRIPTION
    只有索引里的签名不够、需要看方法体时才运行。
    输出在 cache/decompiled/chronoark，不写入游戏目录或模组目录。
#>
param(
    [string]$ProjectRoot = ""
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$skillRoot = Split-Path -Parent $scriptDir
& (Join-Path $scriptDir "discover-roots.ps1") -OutputFormat text -ProjectRoot $ProjectRoot | Out-Host
$configPath = Join-Path $skillRoot "config.json"
$config = Get-Content $configPath -Raw -Encoding UTF8 | ConvertFrom-Json
if (-not $config.gameAssembly -or -not (Test-Path $config.gameAssembly)) {
    throw "没有可用的 Assembly-CSharp.dll。先运行 discover-roots.ps1。"
}

$ilspy = Get-Command ilspycmd -ErrorAction SilentlyContinue
if (-not $ilspy) {
    throw "未找到 ilspycmd。安装: dotnet tool install -g ilspycmd"
}

$out = Join-Path $skillRoot "cache/decompiled/chronoark"
if (-not (Test-Path $out)) {
    New-Item -ItemType Directory -Path $out -Force | Out-Null
}

Write-Host "[INFO] 反编译到 $out"
& ilspycmd -p -o $out $config.gameAssembly
if ($LASTEXITCODE -ne 0) {
    throw "ilspycmd 退出码 $LASTEXITCODE"
}

$config.gameSourceRoot = $out
$config | ConvertTo-Json -Depth 4 | Set-Content -Path $configPath -Encoding UTF8
Write-Host "[INFO] gameSourceRoot 已更新。不要把这个目录拷进模组。"
