<#
.SYNOPSIS
    按数据目录加 C# 工程的契约生成角色模组空壳。
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$Name,
    [Parameter(Mandatory = $true)]
    [string]$DisplayName,
    [ValidateSet("Role_DPS", "Role_Tank", "Role_Support", "Role_Mage")]
    [string]$Role = "Role_DPS",
    [ValidateSet(0, 1)]
    [int]$Gender = 0,
    [string]$Author = "Author",
    [string]$Uploader = "Author",
    [string]$Description = "",
    [string]$Dependency = "",
    [string]$ModRoot = "",
    [switch]$Force
)

$ErrorActionPreference = "Stop"
if ($Name -notmatch '^[A-Za-z][A-Za-z0-9]*$') {
    throw "Name 只能是字母开头的英文标识，例如 Example。"
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$skillRoot = Split-Path -Parent $scriptDir
& (Join-Path $scriptDir "discover-roots.ps1") -OutputFormat text | Out-Null
$config = Get-Content (Join-Path $skillRoot "config.json") -Raw -Encoding UTF8 | ConvertFrom-Json
if ([string]::IsNullOrWhiteSpace($ModRoot)) { $ModRoot = [string]$config.modRoot }
if ([string]::IsNullOrWhiteSpace($ModRoot) -or -not (Test-Path $ModRoot)) {
    throw "找不到模组仓库。在 config.json 里填写 modRoot，或传入 -ModRoot。"
}

$utf8 = New-Object System.Text.UTF8Encoding $false
function Write-Utf8 {
    param([string]$Path, [string]$Text)
    $parent = Split-Path -Parent $Path
    if (-not (Test-Path $parent)) {
        New-Item -ItemType Directory -Path $parent -Force | Out-Null
    }
    $normalized = $Text -replace "`r`n", "`n" -replace "`r", "`n"
    [System.IO.File]::WriteAllText($Path, $normalized.Replace("`n", "`r`n"), $utf8)
}

function ConvertTo-CsvField {
    param([string]$Value)
    if ($null -eq $Value) { return "" }
    if ($Value -match '[",\r\n]') {
        return '"' + ($Value -replace '"', '""') + '"'
    }
    return $Value
}

$runtime = Join-Path $ModRoot $Name
$project = Join-Path $ModRoot "Mod Projects/$Name"
if ((Test-Path $runtime) -or (Test-Path $project)) {
    if (-not $Force) {
        throw "已存在 $Name。确认要覆盖时再加 -Force。"
    }
}

$stats = @{
    Role_DPS = @{ hp = @(23, 42); atk = @(16, 28); reg = @(5, 9); dodge = @(2, 14); def = @(0, 2); hit = @(95, 115); cri = @(3, 15); resDebuff = @(0, 25); resDot = @(0, 15); hitCc = @(0, 10); resCc = @(0, 20); hitDebuff = @(5, 30); hitDot = @(10, 40) }
    Role_Tank = @{ hp = @(26, 46); atk = @(14, 24); reg = @(6, 12); dodge = @(0, 5); def = @(0, 15); hit = @(100, 110); cri = @(0, 5); resDebuff = @(10, 40); resDot = @(10, 30); hitCc = @(0, 20); resCc = @(10, 40); hitDebuff = @(10, 40); hitDot = @(15, 50) }
    Role_Support = @{ hp = @(22, 40); atk = @(12, 20); reg = @(8, 16); dodge = @(0, 8); def = @(0, 8); hit = @(100, 110); cri = @(0, 8); resDebuff = @(5, 25); resDot = @(5, 20); hitCc = @(0, 15); resCc = @(5, 25); hitDebuff = @(10, 35); hitDot = @(5, 20) }
    Role_Mage = @{ hp = @(20, 36); atk = @(14, 26); reg = @(5, 10); dodge = @(0, 8); def = @(0, 4); hit = @(95, 115); cri = @(0, 10); resDebuff = @(0, 20); resDot = @(0, 15); hitCc = @(5, 25); resCc = @(0, 15); hitDebuff = @(10, 35); hitDot = @(15, 45) }
}
$s = $stats[$Role]
$stamp = Get-Date -Format "yyyyMMddHHmmss"
$assembly = "$Name$stamp"
$guid = ([guid]::NewGuid()).ToString("D").ToUpper()
$skillId = "S_${Name}_0"
$effectId = "SE_T_$skillId"

function ConvertTo-JsonString {
    param([string]$Value)
    if ($null -eq $Value) { return "" }
    return (($Value -replace '\\', '\\') -replace '"', '\"' -replace "`r", "" -replace "`n", "\n")
}
$DisplayName = ConvertTo-JsonString $DisplayName
$Author = ConvertTo-JsonString $Author
$Uploader = ConvertTo-JsonString $Uploader
$Description = ConvertTo-JsonString $Description

$deps = @()
if (-not [string]::IsNullOrWhiteSpace($Dependency)) { $deps += $Dependency }
$depJson = ($deps | ForEach-Object { '        "' + $_ + '"' }) -join ",`r`n"
if ($deps.Count -eq 0) { $depJson = "" }

Write-Utf8 (Join-Path $runtime "ChronoArkMod.json") @"
{
    "id": "$Name",
    "Uploader": "$Uploader",
    "Visibility": "Public",
    "Title": "$DisplayName",
    "Author": "$Author",
    "Version": "v1.0",
    "Cover": "${Name}Cover.png",
    "Description": "$Description",
    "TagList": [
        "Characters"
    ],
    "Dependencies": [
$depJson
    ],
    "OnlyUploadFiles": true,
    "ChangeNote": "",
    "WorkShopId": ""
}
"@

Write-Utf8 (Join-Path $runtime "ChronoArkModEditor.json") @"
{
    "KeyIDWithModID": false,
    "CSProjectPath": "$Name\\$Name.csproj",
    "AssemblyName": "$Name",
    "Namespace": "$Name",
    "ModItemKeysPath": "${Name}_ModItemKeys.cs",
    "TempAssemblyName": "$assembly"
}
"@

function Range-Json {
    param($Pair)
    return "{`r`n            `"x`": $($Pair[0]),`r`n            `"y`": $($Pair[1])`r`n        }"
}

Write-Utf8 (Join-Path $runtime "gdata/Add/$Name.json") @"
{
    "$Name": {
        "_gdeSchema": "Character",
        "Role": "$Role",
        "PassiveClassName": "$Name.P_$Name",
        "PassiveUnlockLV1": true,
        "face": "$Name\\${Name}BattleFace.png",
        "name": "$DisplayName",
        "SelectInfo": "",
        "Gender": $Gender,
        "CollectionSprite_Cover": "$Name\\${Name}CollectionSprite_Cover.png",
        "CollectionSprite_SkillFace": "$Name\\${Name}CollectionSprite_SkillFace.png",
        "MAXHP": $(Range-Json $s.hp),
        "ATK": $(Range-Json $s.atk),
        "REG": $(Range-Json $s.reg),
        "DODGE": $(Range-Json $s.dodge),
        "DEF": $(Range-Json $s.def),
        "HIT": $(Range-Json $s.hit),
        "CRI": $(Range-Json $s.cri),
        "RES_DEBUFF": $(Range-Json $s.resDebuff),
        "RES_DOT": $(Range-Json $s.resDot),
        "HIT_CC": $(Range-Json $s.hitCc),
        "RES_CC": $(Range-Json $s.resCc),
        "HIT_DEBUFF": $(Range-Json $s.hitDebuff),
        "HIT_DOT": $(Range-Json $s.hitDot),
        "PassiveName": "$DisplayName",
        "PassiveIcon": "$Name\\$Name passiveIcon.png",
        "PassiveDes": "",
        "FirstSkill": "$skillId",
        "CampSelectWord": "",
        "Text_Battle_Idle": [ "" ],
        "Text_Battle_ND": [ "" ],
        "Text_Battle_AllyND": [ "" ],
        "Text_Battle_Kill": [ "" ],
        "Text_Battle_Start": [ "" ],
        "Text_Battle_Cri": [ "" ],
        "Text_Field_Idle": [ "" ],
        "Text_Battle_Healed": [ "" ],
        "Text_Field_GetItem": [ "" ],
        "CampSD": [
            "$Name\\${Name}CampSD0.png",
            "$Name\\${Name}CampSD1.png",
            "$Name\\${Name}CampSD2.png",
            "$Name\\${Name}CampSD3.png"
        ],
        "GoodGift": [ "" ],
        "CanFriendShip": false,
        "_gdeType_GoodGift": "Item_Friendship",
        "_gdeIsList_GoodGift": 1,
        "Dialogue_FriendShipLVTalks": [ "" ],
        "Text_PharosLeader": [ "" ]
    }
}
"@

Write-Utf8 (Join-Path $runtime "gdata/Add/$skillId.json") @"
{
    "$skillId": {
        "_gdeSchema": "Skill",
        "Category": "null",
        "Particle": "Particle/LastBoss/S_LBossFirst_0",
        "Rare": false,
        "Target": "enemy",
        "NODOD": false,
        "NotCount": false,
        "NotChuck": false,
        "HealSkill": false,
        "Disposable": false,
        "NoDrop": false,
        "IgnoreTaunt": false,
        "Except": false,
        "NoBasicSkill": false,
        "Basic": false,
        "Track": true,
        "Fatal": false,
        "EnemyPreview": false,
        "UnknownTarget": false,
        "Name": "打击",
        "Description": "",
        "UseAp": 1,
        "User": "$Name",
        "Image_0": "$skillId\\${skillId}_Image_0.png",
        "Image_1": "$skillId\\${skillId}_Image_1.png",
        "Image_2": "$skillId\\${skillId}_Image_2.png",
        "SkillExtended": [
            "$Name.$skillId"
        ],
        "Effect_Target": "$effectId"
    }
}
"@

Write-Utf8 (Join-Path $runtime "gdata/Add/$effectId.json") @"
{
    "$effectId": {
        "_gdeSchema": "SkillEffect",
        "HIT": 100,
        "DMG_Per": 100,
        "CRI": 0,
        "Buffs": [],
        "BuffPlusTagPer": []
    }
}
"@

$header = "Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]"
$skillName = ConvertTo-CsvField $DisplayName
Write-Utf8 (Join-Path $runtime "Localization/LangDataDB.csv") @"
$header
Skill/${skillId}_Name,Text,,,,,$skillName,
Skill/${skillId}_Description,Text,,,,,,
"@
Write-Utf8 (Join-Path $runtime "Localization/LangSystemDB.csv") "$header`n"

function Write-PlaceholderPng {
    param([string]$Path)
    $parent = Split-Path -Parent $Path
    if (-not (Test-Path $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
    $png = [Convert]::FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==")
    [System.IO.File]::WriteAllBytes($Path, $png)
}

$assetRoot = Join-Path $runtime "Assets"
@(
    "$Name/${Name}BattleFace.png",
    "$Name/$Name passiveIcon.png",
    "$Name/${Name}CollectionSprite_Cover.png",
    "$Name/${Name}CollectionSprite_SkillFace.png",
    "$Name/${Name}BattleChar.png",
    "$Name/${Name}FaceSmallChar.png",
    "$Name/${Name}FaceOriginChar.png",
    "$Name/${Name}CampSD0.png",
    "$Name/${Name}CampSD1.png",
    "$Name/${Name}CampSD2.png",
    "$Name/${Name}CampSD3.png",
    "$skillId/${skillId}_Image_0.png",
    "$skillId/${skillId}_Image_1.png",
    "$skillId/${skillId}_Image_2.png"
) | ForEach-Object { Write-PlaceholderPng (Join-Path $assetRoot $_) }
Write-PlaceholderPng (Join-Path $runtime "${Name}Cover.png")

function Write-EditorJson {
    param([string]$Field, [string]$Body)
    Write-Utf8 (Join-Path $runtime "gdata/ModEditorJson/${Name}_$Field.json") @"
{
    "myKey": "$Name",
    "myField": "$Field",
    "myValues": $Body,
    "MyChangeType": "$Field",
    "myKeys": [ "" ]
}
"@
}
Write-EditorJson "BattleChar" @"
{
        "path": "$Name\\${Name}BattleChar.png",
        "pivot": { "x": 0.5, "y": 0.8 },
        "offsetMin": { "x": -640, "y": -1800 },
        "offsetMax": { "x": 640, "y": 400 }
    }
"@
Write-EditorJson "FaceSmallChar" @"
{
        "path": "$Name\\${Name}FaceSmallChar.png",
        "pivot": { "x": 0.5, "y": 0.85 },
        "offsetMin": { "x": -280, "y": -860 },
        "offsetMax": { "x": 280, "y": 140 }
    }
"@
Write-EditorJson "FaceOriginChar" @"
{
        "path": "$Name\\${Name}FaceOriginChar.png",
        "pivot": { "x": 0.5, "y": 0.85 },
        "offsetMin": { "x": -640, "y": -2000 },
        "offsetMax": { "x": 640, "y": 320 }
    }
"@
Write-EditorJson "CampSD" @"
{
        "pivot01": { "x": 0.5, "y": 0.02 },
        "pivot23": { "x": 0.5, "y": 0.02 }
    }
"@

$templatePath = Join-Path $skillRoot "templates/Character.csproj"
if (-not (Test-Path $templatePath)) {
    throw "缺少 templates/Character.csproj。"
}
if ([string]::IsNullOrWhiteSpace([string]$config.modLoaderDir) -or [string]::IsNullOrWhiteSpace([string]$config.gameManagedDir)) {
    throw "还没有游戏目录或模组加载器。先运行 scripts/discover-roots.ps1。"
}
$csproj = [System.IO.File]::ReadAllText($templatePath)
$loaderAsm = Join-Path ([string]$config.modLoaderDir) "Assemblies"
$managed = ([string]$config.gameManagedDir) -replace '\\', '/'
$csproj = $csproj.Replace("__ASSEMBLY__", $assembly)
$csproj = $csproj.Replace("__GUID__", $guid)
$csproj = $csproj.Replace("__REFERENCE_PATH__", $managed)
$csproj = $csproj.Replace("__LOADER_ASSEMBLIES__", $loaderAsm)
$csproj = $csproj.Replace("__SKILL_ID__", $skillId)
$csproj = $csproj.Replace("__MOD_ID__", $Name)
Write-Utf8 (Join-Path $project "$Name.csproj") $csproj
Write-Utf8 (Join-Path $project "$Name.slnx") @"
<Solution>
  <Configurations>
    <BuildType Name="Debug" />
  </Configurations>
  <Project Path="$Name.csproj" Id="$($guid.ToLower())" />
</Solution>
"@

Write-Utf8 (Join-Path $project "${Name}_Plugin.cs") @"
using System.Reflection;
using ChronoArkMod.Plugin;
using HarmonyLib;

namespace $Name
{
    [PluginConfig("$Name", "$Name", "0.1.0")]
    public class ${Name}_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
                this.harmony = null;
            }
        }

        public override void Initialize()
        {
            this.harmony = new Harmony(this.GetGuid());
            this.harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
"@

Write-Utf8 (Join-Path $project "${Name}_ModDefinition.cs") @"
using System;
using ChronoArkMod;

namespace $Name
{
    public class ${Name}_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
"@

Write-Utf8 (Join-Path $project "${Name}_ModItemKeys.cs") @"
namespace $Name
{
    public static class ModItemKeys
    {
        public static string Character_$Name = "$Name";
        public static string Skill_$skillId = "$skillId";
        public static string SkillEffect_$effectId = "$effectId";
    }
}
"@

Write-Utf8 (Join-Path $project "${Name}Audio.cs") @"
using DarkTonic.MasterAudio;

namespace $Name
{
    /// <summary>
    /// 战斗语音。名字对应 Audio 目录里的音效。没有文件时不要调用 Play。
    /// </summary>
    public static class ${Name}Audio
    {
        public static void Play(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            MasterAudio.PlaySound(name, 1f, null, 0f, null, null, false, false);
        }

        public static void PlayAttack(Skill skill)
        {
            if (skill == null || skill.PlusHit || skill.FreeUse)
            {
                return;
            }
        }
    }
}
"@

Write-Utf8 (Join-Path $project "Character/P_$Name.cs") @"
using ChronoArkMod.Template;

namespace $Name
{
    /// <summary>
    /// 角色被动。需要某个时机时再实现对应接口。
    /// </summary>
    public class P_$Name : Passive_Char
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
    }
}
"@

Write-Utf8 (Join-Path $project "Skill/$skillId.cs") @"
using System.Collections.Generic;
using ChronoArkMod.Template;

namespace $Name
{
    /// <summary>
    /// 固定技。伤害和附加状态放在技能效果里，这里只写数据表达不了的行为。
    /// </summary>
    public class $skillId : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
        }
    }
}
"@

New-Item -ItemType Directory -Path (Join-Path $runtime "Assemblies") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $runtime "Audio") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $runtime "TMP_SpriteAssets") -Force | Out-Null
Write-Host "已生成 $runtime"
Write-Host "已生成 $project"
Write-Host "下一步: dotnet msbuild `"$project\$Name.csproj`" /p:Configuration=Debug"
