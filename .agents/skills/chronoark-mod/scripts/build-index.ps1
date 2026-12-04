<#
.SYNOPSIS
    为超时空方舟模组建立轻量索引。

.DESCRIPTION
    索引本仓库 gdata、C# 类、本地化键，并用 Mono.Cecil 提取游戏钩子签名。
    不复制方法体。索引写到 cache/indexes/，这是本机缓存，不要随 Skill 发布。
#>
param(
    [string]$ProjectRoot = ""
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$skillRoot = Split-Path -Parent $scriptDir

& (Join-Path $scriptDir "discover-roots.ps1") -OutputFormat text -ProjectRoot $ProjectRoot | Out-Host
$config = Get-Content (Join-Path $skillRoot "config.json") -Raw -Encoding UTF8 | ConvertFrom-Json

function New-IndexDir {
    param([string]$Path)
    if (-not (Test-Path $Path)) {
        New-Item -ItemType Directory -Path $Path -Force | Out-Null
    }
}

$indexDirs = @(
    (Join-Path $skillRoot "cache/indexes")
)
foreach ($dir in $indexDirs) { New-IndexDir $dir }

function Escape-JsonText {
    param([string]$Value)
    if ($null -eq $Value) { return "" }
    $builder = New-Object System.Text.StringBuilder
    foreach ($ch in $Value.ToCharArray()) {
        switch ($ch) {
            '\' { [void]$builder.Append('\\') }
            '"' { [void]$builder.Append('\"') }
            "`n" { [void]$builder.Append('\n') }
            "`r" { [void]$builder.Append('\r') }
            "`t" { [void]$builder.Append('\t') }
            default { [void]$builder.Append($ch) }
        }
    }
    return $builder.ToString()
}

function ConvertTo-FlatJson {
    param($Records)
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append('[')
    $first = $true
    foreach ($rec in $Records) {
        if (-not $first) { [void]$sb.Append(',') }
        $first = $false
        [void]$sb.Append('{')
        $firstField = $true
        foreach ($key in @($rec.Keys)) {
            if (-not $firstField) { [void]$sb.Append(',') }
            $firstField = $false
            [void]$sb.Append('"')
            [void]$sb.Append((Escape-JsonText ([string]$key)))
            [void]$sb.Append('":')
            $value = $rec[$key]
            $asList = $value -is [System.Array] -or ($value -is [System.Collections.IList] -and -not ($value -is [string]))
            if ($asList) {
                [void]$sb.Append('[')
                $firstItem = $true
                foreach ($item in $value) {
                    if (-not $firstItem) { [void]$sb.Append(',') }
                    $firstItem = $false
                    [void]$sb.Append('"')
                    [void]$sb.Append((Escape-JsonText ([string]$item)))
                    [void]$sb.Append('"')
                }
                [void]$sb.Append(']')
            }
            elseif ($value -is [int] -or $value -is [long]) {
                [void]$sb.Append([string]$value)
            }
            else {
                [void]$sb.Append('"')
                [void]$sb.Append((Escape-JsonText ([string]$value)))
                [void]$sb.Append('"')
            }
        }
        [void]$sb.Append('}')
    }
    [void]$sb.Append(']')
    return $sb.ToString()
}

function Write-Index {
    param([string]$Name, $Data)
    $json = ConvertTo-FlatJson $Data
    foreach ($dir in $indexDirs) {
        [System.IO.File]::WriteAllText((Join-Path $dir $Name), $json, [System.Text.Encoding]::UTF8)
    }
}

function Read-LocalizationCsv {
    param([string]$Path)
    Add-Type -AssemblyName Microsoft.VisualBasic
    $parser = New-Object Microsoft.VisualBasic.FileIO.TextFieldParser($Path, [System.Text.Encoding]::UTF8)
    $parser.TextFieldType = [Microsoft.VisualBasic.FileIO.FieldType]::Delimited
    $parser.SetDelimiters(',')
    $parser.HasFieldsEnclosedInQuotes = $true
    $rows = New-Object System.Collections.Generic.List[object]
    try {
        $header = $parser.ReadFields()
        $names = @()
        $seen = @{}
        foreach ($column in $header) {
            $name = [string]$column
            if ([string]::IsNullOrWhiteSpace($name)) { $name = "Column" }
            if ($seen.ContainsKey($name)) {
                $suffix = 2
                while ($seen.ContainsKey("$name$suffix")) { $suffix++ }
                $name = "$name$suffix"
            }
            $seen[$name] = $true
            $names += $name
        }
        while (-not $parser.EndOfData) {
            $fields = $parser.ReadFields()
            $row = @{}
            for ($i = 0; $i -lt $names.Count; $i++) {
                $cell = ""
                if ($null -ne $fields -and $i -lt $fields.Length) { $cell = [string]$fields[$i] }
                $row[$names[$i]] = $cell
            }
            $rows.Add($row)
        }
    }
    finally {
        $parser.Close()
    }
    return ,$rows
}

$content = New-Object System.Collections.Generic.List[object]
$classes = New-Object System.Collections.Generic.List[object]
$localization = New-Object System.Collections.Generic.List[object]

if ($config.modRoot -and (Test-Path $config.modRoot)) {
    Write-Host "[INFO] 扫描模组数据: $($config.modRoot)"
    $mods = Get-ChildItem -Path $config.modRoot -Directory
    foreach ($mod in $mods) {
        $manifest = Join-Path $mod.FullName "ChronoArkMod.json"
        if (-not (Test-Path $manifest)) { continue }
        $gdata = Join-Path $mod.FullName "gdata/Add"
        if (Test-Path $gdata) {
            Get-ChildItem -Path $gdata -Filter "*.json" | ForEach-Object {
                $jsonPath = $_.FullName
                try {
                    $obj = Get-Content -Path $jsonPath -Raw -Encoding UTF8 | ConvertFrom-Json
                    $prop = $obj.PSObject.Properties | Select-Object -First 1
                    if ($null -eq $prop) { return }
                    $body = $prop.Value
                    $display = $body.Name
                    if ([string]::IsNullOrWhiteSpace([string]$display)) { $display = $body.name }
                    $content.Add(@{
                        schema = [string]$body._gdeSchema
                        id = [string]$prop.Name
                        name = [string]$display
                        mod = $mod.Name
                        user = [string]$body.User
                        className = [string]$body.ClassName
                        skillExtended = @($body.SkillExtended) -join ","
                        path = $jsonPath
                    })
                }
                catch {
                    Write-Host "[WARN] 跳过 ${jsonPath}: $($_.Exception.Message)"
                }
            }
        }
        $csv = Join-Path $mod.FullName "Localization/LangDataDB.csv"
        if (Test-Path $csv) {
            try {
                $rows = Read-LocalizationCsv $csv
                foreach ($row in $rows) {
                    $chinese = [string]$row["Chinese"]
                    if ($chinese.Length -gt 180) { $chinese = $chinese.Substring(0, 180) }
                    $localization.Add(@{
                        key = [string]$row["Key"]
                        chinese = $chinese
                        english = [string]$row["English"]
                        mod = $mod.Name
                        path = $csv
                    })
                }
            }
            catch {
                Write-Host "[WARN] 跳过本地化 $csv : $($_.Exception.Message)"
            }
        }
    }

    $projectRoot = Join-Path $config.modRoot "Mod Projects"
    if (Test-Path $projectRoot) {
        Write-Host "[INFO] 扫描 C# 工程"
        $pattern = '^\s*public\s+(?:(?:sealed|static|abstract|partial)\s+)*(class|interface)\s+(\w+)(?:\s*:\s*([^{]+))?'
        Get-ChildItem -Path $projectRoot -Filter "*.cs" -Recurse | Where-Object {
            $_.FullName -notmatch '\\(obj|bin|\.vs)\\'
        } | ForEach-Object {
            $lineNo = 0
            $ns = ""
            $full = $_.FullName
            $modName = $_.Directory.Name
            $marker = "\Mod Projects\"
            $markerAt = $full.IndexOf($marker)
            if ($markerAt -ge 0) {
                $modName = $full.Substring($markerAt + $marker.Length).Split('\')[0]
            }
            foreach ($line in [System.IO.File]::ReadLines($full)) {
                $lineNo++
                if ($line -match '^\s*namespace\s+([\w\.]+)') { $ns = $Matches[1] }
                if ($line -match $pattern) {
                    $classes.Add(@{
                        kind = $Matches[1]
                        name = $Matches[2]
                        namespace = $ns
                        bases = ([string]$Matches[3]).Trim()
                        mod = $modName
                        path = $full
                        line = $lineNo
                    })
                }
            }
        }
    }
}

$api = New-Object System.Collections.Generic.List[object]
$cecil = $null
if ($config.modLoaderDir) {
    $cecil = Join-Path $config.modLoaderDir "Assemblies/Mono.Cecil.dll"
}
if ($config.gameAssembly -and $cecil -and (Test-Path $cecil) -and (Test-Path $config.gameAssembly)) {
    Write-Host "[INFO] 用 Mono.Cecil 读取钩子签名"
    try {
        Add-Type -Path $cecil
        $reader = New-Object Mono.Cecil.ReaderParameters
        $reader.InMemory = $true
        $reader.ReadWrite = $false
        $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly([string]$config.gameAssembly, $reader)
        $wanted = @{
            "Buff" = $true
            "Skill" = $true
            "Skill_Extended" = $true
            "Passive_Char" = $true
            "BattleChar" = $true
            "BattleAlly" = $true
            "SkillParticle" = $true
            "GDESkillData" = $true
            "BattleSystem" = $true
        }
        $queue = New-Object System.Collections.Generic.Queue[object]
        foreach ($type in $assembly.MainModule.Types) { $queue.Enqueue($type) }
        while ($queue.Count -gt 0) {
            $type = $queue.Dequeue()
            foreach ($nested in $type.NestedTypes) { $queue.Enqueue($nested) }
            $isHook = $type.IsInterface -and $type.Name.StartsWith("IP_")
            $isCore = $wanted.ContainsKey($type.Name)
            if (-not $isHook -and -not $isCore) { continue }
            $methods = New-Object System.Collections.Generic.List[string]
            foreach ($method in $type.Methods) {
                if ($method.IsSpecialName) { continue }
                if (-not $isHook -and -not $method.IsPublic) { continue }
                $args = @()
                foreach ($param in $method.Parameters) {
                    $args += ($param.ParameterType.Name + " " + $param.Name)
                }
                $methods.Add($method.Name + "(" + ($args -join ", ") + ")")
            }
            $api.Add(@{
                kind = $(if ($isHook) { "interface" } else { "class" })
                name = $type.Name
                fullName = $type.FullName
                methods = $methods.ToArray()
                source = "Assembly-CSharp.dll"
            })
        }
        $assembly.Dispose()
    }
    catch {
        Write-Host "[WARN] 程序集索引失败，查询 API 前需要反编译: $($_.Exception.Message)"
    }
}

Write-Index "content.json" $content
Write-Index "classes.json" $classes
Write-Index "localization.json" $localization
Write-Index "api.json" $api
Write-Host "[INFO] 内容 $($content.Count)，类 $($classes.Count)，本地化 $($localization.Count)，API $($api.Count)"
