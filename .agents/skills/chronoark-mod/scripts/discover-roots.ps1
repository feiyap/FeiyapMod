<#
.SYNOPSIS
    发现超时空方舟模组开发用到的目录。

.DESCRIPTION
    优先级：项目 .chronoark-mod.json、Skill config.json、Steam 库、创意工坊模组加载器。
    发现结果写回 config.json。

.EXAMPLE
    pwsh -File scripts/discover-roots.ps1
    pwsh -File scripts/discover-roots.ps1 -OutputFormat json
#>
param(
    [ValidateSet("json", "text")]
    [string]$OutputFormat = "text",
    [string]$ProjectRoot = ""
)

$ErrorActionPreference = "Stop"

function Test-IsWindows {
    if (Test-Path variable:IsWindows) {
        return [bool]$IsWindows
    }
    return $env:OS -eq "Windows_NT"
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$skillRoot = Split-Path -Parent $scriptDir
$configPath = Join-Path $skillRoot "config.json"
$cacheDir = Join-Path $skillRoot "cache"

function Read-JsonFile {
    param([string]$Path)
    if (-not (Test-Path $Path)) {
        return $null
    }
    return Get-Content -Path $Path -Raw -Encoding UTF8 | ConvertFrom-Json
}

function Test-FilledPath {
    param($Value)
    if ($null -eq $Value) {
        return $false
    }
    $text = [string]$Value
    return -not [string]::IsNullOrWhiteSpace($text) -and (Test-Path $text)
}

$config = Read-JsonFile $configPath
if ($null -eq $config) {
    $config = [pscustomobject]@{
        gameManagedDir = ""
        gameAssembly = ""
        gameSourceRoot = ""
        modLoaderDir = ""
        modRoot = ""
        steamAppId = "1188930"
        modLoaderWorkshopId = "3345774100"
    }
}

$result = [ordered]@{
    gameManagedDir = $null
    gameAssembly = $null
    gameSourceRoot = $null
    modLoaderDir = $null
    modRoot = $null
    steamAppId = "1188930"
    modLoaderWorkshopId = "3345774100"
    sources = @{}
}

if ($config.steamAppId) { $result.steamAppId = [string]$config.steamAppId }
if ($config.modLoaderWorkshopId) { $result.modLoaderWorkshopId = [string]$config.modLoaderWorkshopId }

function Use-ConfigValue {
    param($Name, $Value, $Source)
    if (Test-FilledPath $Value) {
        $result[$Name] = [string]$Value
        $result.sources[$Name] = $Source
    }
}

Use-ConfigValue "gameManagedDir" $config.gameManagedDir "config"
Use-ConfigValue "gameAssembly" $config.gameAssembly "config"
Use-ConfigValue "gameSourceRoot" $config.gameSourceRoot "config"
Use-ConfigValue "modLoaderDir" $config.modLoaderDir "config"
Use-ConfigValue "modRoot" $config.modRoot "config"

if ([string]::IsNullOrWhiteSpace($ProjectRoot)) {
    $ProjectRoot = (Get-Location).Path
}
$projectConfigPath = Join-Path $ProjectRoot ".chronoark-mod.json"
$projectConfig = Read-JsonFile $projectConfigPath
if ($null -ne $projectConfig) {
    Write-Host "[INFO] 读取项目配置: $projectConfigPath"
    Use-ConfigValue "gameManagedDir" $projectConfig.gameManagedDir "project-config"
    Use-ConfigValue "gameAssembly" $projectConfig.gameAssembly "project-config"
    Use-ConfigValue "gameSourceRoot" $projectConfig.gameSourceRoot "project-config"
    Use-ConfigValue "modLoaderDir" $projectConfig.modLoaderDir "project-config"
    Use-ConfigValue "modRoot" $projectConfig.modRoot "project-config"
}

function Find-SteamPath {
    $candidates = @()
    if (Test-IsWindows) {
        $regPaths = @(
            "HKLM:\SOFTWARE\WOW6432Node\Valve\Steam",
            "HKLM:\SOFTWARE\Valve\Steam"
        )
        foreach ($regPath in $regPaths) {
            if (Test-Path $regPath) {
                $installPath = (Get-ItemProperty $regPath -ErrorAction SilentlyContinue).InstallPath
                if ($installPath) { $candidates += $installPath }
            }
        }
        $candidates += @(
            "${env:ProgramFiles(x86)}\Steam",
            "$env:ProgramFiles\Steam"
        )
    }
    else {
        $candidates += @(
            "$env:HOME/Library/Application Support/Steam",
            "$env:HOME/.steam/steam",
            "$env:HOME/.local/share/Steam"
        )
    }
    foreach ($path in $candidates) {
        if ($path -and (Test-Path $path)) {
            return $path
        }
    }
    return $null
}

function Get-LibraryPaths {
    param([string]$SteamPath)
    $paths = @()
    if ($SteamPath) { $paths += $SteamPath }
    $vdf = Join-Path $SteamPath "steamapps/libraryfolders.vdf"
    if (-not (Test-Path $vdf)) {
        return $paths
    }
    $content = Get-Content $vdf -Raw -Encoding UTF8
    $matches = [regex]::Matches($content, '"path"\s+"([^"]+)"')
    foreach ($match in $matches) {
        $lib = $match.Groups[1].Value -replace '\\\\', '\'
        if (Test-Path $lib) { $paths += $lib }
    }
    return $paths | Select-Object -Unique
}

function Find-Game {
    param([string[]]$Libraries, [string]$AppId, [string]$WorkshopId)
    $found = @{}
    foreach ($lib in $Libraries) {
        $game = Join-Path $lib "steamapps/common/Chrono Ark"
        $managed = Join-Path $game "ChronoArk_Data/Managed"
        $assembly = Join-Path $managed "Assembly-CSharp.dll"
        if (Test-Path $assembly) {
            $found.managed = $managed
            $found.assembly = $assembly
            $found.game = $game
        }
        $loader = Join-Path $lib "steamapps/workshop/content/$AppId/$WorkshopId"
        if (Test-Path $loader) {
            $found.loader = $loader
        }
        if ($found.assembly -and $found.loader) {
            break
        }
    }
    return $found
}

if (-not $result.gameAssembly -or -not $result.modLoaderDir) {
    Write-Host "[INFO] 从 Steam 库查找超时空方舟..."
    $steam = Find-SteamPath
    if ($steam) {
        $libs = Get-LibraryPaths $steam
        $found = Find-Game -Libraries $libs -AppId $result.steamAppId -WorkshopId $result.modLoaderWorkshopId
        if ($found.managed -and -not $result.gameManagedDir) {
            $result.gameManagedDir = $found.managed
            $result.sources.gameManagedDir = "auto-discover"
        }
        if ($found.assembly -and -not $result.gameAssembly) {
            $result.gameAssembly = $found.assembly
            $result.sources.gameAssembly = "auto-discover"
        }
        if ($found.loader -and -not $result.modLoaderDir) {
            $result.modLoaderDir = $found.loader
            $result.sources.modLoaderDir = "auto-discover"
        }
        if ($found.game -and -not $result.modRoot) {
            $guess = Join-Path $found.game "Mod"
            if (Test-Path $guess) {
                $result.modRoot = $guess
                $result.sources.modRoot = "auto-discover"
            }
        }
    }
}

$decompiled = Join-Path $cacheDir "decompiled/chronoark"
if (-not $result.gameSourceRoot -and (Test-Path $decompiled)) {
    $cs = Get-ChildItem -Path $decompiled -Filter "*.cs" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($cs) {
        $result.gameSourceRoot = $decompiled
        $result.sources.gameSourceRoot = "cache"
    }
}

$save = [ordered]@{
    gameManagedDir = [string]$result.gameManagedDir
    gameAssembly = [string]$result.gameAssembly
    gameSourceRoot = [string]$result.gameSourceRoot
    modLoaderDir = [string]$result.modLoaderDir
    modRoot = [string]$result.modRoot
    steamAppId = [string]$result.steamAppId
    modLoaderWorkshopId = [string]$result.modLoaderWorkshopId
}
($save | ConvertTo-Json -Depth 4) | Set-Content -Path $configPath -Encoding UTF8
Write-Host "[INFO] 已写入 $configPath"

if ($OutputFormat -eq "json") {
    $result | ConvertTo-Json -Depth 4
}
else {
    Write-Host ""
    Write-Host "游戏托管目录: $($result.gameManagedDir)"
    Write-Host "游戏程序集:   $($result.gameAssembly)"
    Write-Host "反编译源码:   $($result.gameSourceRoot)"
    Write-Host "模组加载器:   $($result.modLoaderDir)"
    Write-Host "模组仓库:     $($result.modRoot)"
    $missing = @()
    foreach ($key in @("gameAssembly", "modLoaderDir", "modRoot")) {
        if (-not $result[$key]) { $missing += $key }
    }
    if ($missing.Count -gt 0) {
        Write-Host "[WARN] 未找到: $($missing -join ', ')"
    }
}
