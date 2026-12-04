# gdata 字段

根对象只有一个属性，名字等于键。`_gdeSchema` 决定类型。

## 角色

```json
{
  "{ModId}": {
    "_gdeSchema": "Character",
    "Role": "Role_Tank",
    "Gender": 0,
    "name": "显示名",
    "PassiveClassName": "{ModId}.P_{ModId}",
    "PassiveUnlockLV1": true,
    "FirstSkill": "S_{ModId}_0",
    "face": "{ModId}\\{ModId}BattleFace.png",
    "PassiveName": "<sprite name=\"{ModId}_Mark\"><color=#C0392B>被动名</color>",
    "PassiveDes": "被动说明",
    "PassiveIcon": "{ModId}\\{ModId} passiveIcon.png",
    "MAXHP": { "x": 26, "y": 46 },
    "ATK": { "x": 14, "y": 24 },
    "CanFriendShip": false
  }
}
```

常用字段：`SelectInfo`、`CampSelectWord`、`Text_Battle_Start`、`Text_Battle_Idle`、`Text_Battle_Cri`、`Text_Battle_Kill`、`Text_Battle_ND`、`Text_Battle_AllyND`、`CampSD`（四张）、`CollectionSprite_Cover`、`CollectionSprite_SkillFace`、`StatView_Atk`、`StatView_Def`、`StatView_Dot`、`StatView_Debuff`、`StatView_Sup`、`StatView_CC`、`StatView_Difficult`。

成长属性还有 `REG`、`DODGE`、`DEF`、`HIT`、`CRI`、`RES_DEBUFF`、`RES_DOT`、`HIT_CC`、`RES_CC`、`HIT_DEBUFF`、`HIT_DOT`。

## 技能

点数是 `UseAp`。`Target` 用现成值：`enemy`、`ally`、`self`、`all_onetarget`、`Misc`（露西）。

`User`：

- 固定技、普通技、稀有技填角色键，这样才会进入该角色牌池。
- 只能被生成、不能被正常获取的衍生牌填 `""`。写成角色键后，升级和使用技能书时会把它抽出来。

| 字段 | 用法 |
|------|------|
| `SkillExtended` | `["{ModId}.S_{ModId}_0"]` |
| `Effect_Target` / `Effect_Self` | 技能效果键 |
| `Image_0` `Image_1` `Image_2` | 技能图、按钮图、固定技图 |
| `Rare` | 稀有 |
| `NoDrop` | 不进战斗奖励。不能代替 `User` 留空 |
| `Disposable` | 用后移除 |
| `Basic` | 基础固定技标记，和角色 `FirstSkill` 一起看现成牌 |
| `Track` | 攻击技一般为 true |
| `HealSkill` | 治疗 |
| `NotCount` `NotChuck` `IgnoreTaunt` `Except` `Fatal` `NODOD` | 先找一张已经这么设的牌再抄 |
| `PlusSkillView` | 挂上衍生牌。值是衍生牌的键 |
| `Category` | 露西牌是 `LucySkill`，`User` 改 `LucyDraw`，并设 `LucyPartyDraw` 为角色键 |
| `Particle` | 复用原版路径，例如 `Particle/LastBoss/S_LBossFirst_0` 或 `Particle/Buff` |

## 增益

```json
{
  "B_{ModId}_Mark": {
    "_gdeSchema": "Buff",
    "ClassName": "{ModId}.B_{ModId}_Mark",
    "MaxStack": 1,
    "LifeTime": 0,
    "Debuff": false,
    "Cantdisable": true,
    "TagPer": 100,
    "BuffTag": "null",
    "Name": "<sprite name=\"{ModId}_Mark\"><color=#C0392B>名字</color>",
    "Description": "只写属性表达不了的效果",
    "Icon": "B_{ModId}_Mark\\B_{ModId}_Mark_Icon.png"
  }
}
```

`LifeTime` 为 0 表示不按回合自己消失。永久被动再在 `Init` 里设 `CantDisable` 和 `OnePassive`。

`Description` 只写机制。`PlusStat`、`PlusPerStat`、`Cantdisable`、`IsFieldBuff`、`Tick`、层数上限会在显示时自动补上对应句子，例如 `PlusStat.DMGTaken` 生成「受到伤害量 +N%」。这些句子不要写进 `Description`。字段对照见 [localization-audio.md](localization-audio.md)。

## 技能效果

`Buffs` 和 `BuffPlusTagPer` 一一对应。`DMG_Per` 是攻击力百分比。同一增益写多次就是多层。

```json
{
  "SE_T_S_{ModId}_0": {
    "_gdeSchema": "SkillEffect",
    "HIT": 100,
    "DMG_Per": 100,
    "CRI": 0,
    "Buffs": ["目标增益键", "目标增益键"],
    "BuffPlusTagPer": [20, 20]
  }
}
```

给自己的效果用 `SE_S_`，`DMG_Per` 可以是 0。

技能说明里的「施加 XX 减益」用 `SE_T_`，「获得 / 自身获得 XX 增益」用 `SE_S_`，然后删掉这句说明。先列清单，确认后再改。带条件才获得的不改。完整规则见 [SKILL.md](../SKILL.md) 的「技能说明里的施加与获得」。

## 衍生牌

父技能用 `PlusSkillView` 指向衍生牌。衍生牌自己的 `User` 必须是空字符串。

```json
{
  "S_{ModId}_0": {
    "_gdeSchema": "Skill",
    "User": "{ModId}",
    "PlusSkillView": "S_{ModId}_0_Token"
  },
  "S_{ModId}_0_Token": {
    "_gdeSchema": "Skill",
    "User": "",
    "Name": "衍生牌名"
  }
}
```

实际 JSON 仍然一个键一个文件。上面只说明两个字段怎么配对。

## 清单

`ChronoArkMod.json`：`id` 等于文件夹名。角色模组 `TagList` 为 `Characters`。有前置模组时把模组 id 写进 `Dependencies`。`OnlyUploadFiles` 为 true。

`ChronoArkModEditor.json`：

```json
{
  "KeyIDWithModID": false,
  "CSProjectPath": "{ModId}\\{ModId}.csproj",
  "AssemblyName": "{ModId}",
  "Namespace": "{ModId}",
  "ModItemKeysPath": "{ModId}_ModItemKeys.cs",
  "TempAssemblyName": "{ModId}加时间戳"
}
```

`AssemblyName` 保持 `{ModId}`。游戏内编译才会把 `{ModId}` 加当前时间写入 `TempAssemblyName`，并同步改 csproj 的 `<AssemblyName>`。不要手改这两个字段去追时间戳。`Assemblies` 里只保留 `{ModId}.dll`。
