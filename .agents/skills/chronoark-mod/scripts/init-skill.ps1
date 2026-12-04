<#
.SYNOPSIS
    发现路径并重建索引。
#>
param(
    [string]$ProjectRoot = ""
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
& (Join-Path $scriptDir "discover-roots.ps1") -OutputFormat text -ProjectRoot $ProjectRoot
& (Join-Path $scriptDir "build-index.ps1") -ProjectRoot $ProjectRoot
