<#
.SYNOPSIS
    查询超时空方舟模组索引。

.EXAMPLE
    pwsh -File scripts/query-index.ps1 -Type skill -Keyword "S_"
    pwsh -File scripts/query-index.ps1 -Type api -Keyword "IP_Hit"
    pwsh -File scripts/query-index.ps1 -Type localization -Key "Skill/"
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("character", "skill", "buff", "effect", "localization", "class", "api")]
    [string]$Type,
    [string]$Name,
    [string]$Keyword,
    [string]$Key,
    [string]$Mod,
    [ValidateSet("json", "text")]
    [string]$OutputFormat = "text",
    [int]$Limit = 20
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$skillRoot = Split-Path -Parent $scriptDir

function Resolve-Index {
    param([string]$FileName)
    $cache = Join-Path $skillRoot "cache/indexes/$FileName"
    if (Test-Path $cache) { return $cache }
    throw "找不到 $FileName。先运行 scripts/build-index.ps1。索引是本机缓存，不要随 Skill 发布。"
}

function Load-Index {
    param([string]$FileName)
    $path = Resolve-Index $FileName
    $raw = Get-Content -Path $path -Raw -Encoding UTF8
    if ([string]::IsNullOrWhiteSpace($raw)) { return @() }
    return @($raw | ConvertFrom-Json)
}

function Test-Hit {
    param([string]$Haystack, [string]$Needle)
    if ([string]::IsNullOrWhiteSpace($Needle)) { return $true }
    if ($null -eq $Haystack) { return $false }
    return $Haystack.IndexOf($Needle, [StringComparison]::OrdinalIgnoreCase) -ge 0
}

$schemaMap = @{
    character = "Character"
    skill = "Skill"
    buff = "Buff"
    effect = "SkillEffect"
}

$hits = New-Object System.Collections.Generic.List[object]
if ($schemaMap.ContainsKey($Type)) {
    foreach ($item in (Load-Index "content.json")) {
        if ($item.schema -ne $schemaMap[$Type]) { continue }
        if ($Mod -and $item.mod -ne $Mod) { continue }
        $blob = "$($item.id) $($item.name) $($item.className) $($item.skillExtended) $($item.user)"
        if ((Test-Hit $item.id $Name) -or (Test-Hit $item.name $Name)) {
            if (Test-Hit $blob $Keyword) { $hits.Add($item) }
        }
        elseif ([string]::IsNullOrWhiteSpace($Name) -and (Test-Hit $blob $Keyword)) {
            $hits.Add($item)
        }
    }
}
elseif ($Type -eq "localization") {
    foreach ($item in (Load-Index "localization.json")) {
        if ($Mod -and $item.mod -ne $Mod) { continue }
        $blob = "$($item.key) $($item.chinese) $($item.english)"
        if (-not (Test-Hit $item.key $Key)) { continue }
        if (-not (Test-Hit $blob $Keyword) -and -not [string]::IsNullOrWhiteSpace($Keyword)) { continue }
        if (-not [string]::IsNullOrWhiteSpace($Name) -and -not (Test-Hit $blob $Name)) { continue }
        $hits.Add($item)
    }
}
elseif ($Type -eq "class") {
    foreach ($item in (Load-Index "classes.json")) {
        if ($Mod -and $item.mod -ne $Mod -and $item.namespace -ne $Mod) { continue }
        $blob = "$($item.namespace).$($item.name) $($item.bases) $($item.path)"
        if (-not [string]::IsNullOrWhiteSpace($Name) -and -not (Test-Hit $item.name $Name)) { continue }
        if (-not [string]::IsNullOrWhiteSpace($Keyword) -and -not (Test-Hit $blob $Keyword)) { continue }
        $hits.Add($item)
    }
}
else {
    foreach ($item in (Load-Index "api.json")) {
        $methodText = @($item.methods) -join " "
        $blob = "$($item.fullName) $methodText"
        if (-not [string]::IsNullOrWhiteSpace($Name) -and -not (Test-Hit $item.name $Name)) { continue }
        if (-not [string]::IsNullOrWhiteSpace($Keyword) -and -not (Test-Hit $blob $Keyword)) { continue }
        $hits.Add($item)
    }
}

$shown = @($hits | Select-Object -First $Limit)
if ($OutputFormat -eq "json") {
    $shown | ConvertTo-Json -Depth 5
    return
}

Write-Host "命中 $($hits.Count) 条，显示 $($shown.Count) 条"
foreach ($item in $shown) {
    if ($schemaMap.ContainsKey($Type)) {
        Write-Host "$($item.mod)  $($item.schema)  $($item.id)  $($item.name)"
        Write-Host "  $($item.path)"
    }
    elseif ($Type -eq "localization") {
        Write-Host "$($item.mod)  $($item.key)"
        Write-Host "  $($item.chinese)"
    }
    elseif ($Type -eq "class") {
        Write-Host "$($item.namespace).$($item.name) : $($item.bases)"
        Write-Host "  $($item.path):$($item.line)"
    }
    else {
        Write-Host "$($item.kind)  $($item.fullName)"
        $preview = @($item.methods) | Select-Object -First 8
        foreach ($method in $preview) { Write-Host "  $method" }
    }
}
