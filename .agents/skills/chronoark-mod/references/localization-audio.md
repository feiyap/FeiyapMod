# 本地化、图标、语音

## LangDataDB.csv

路径：`{ModId}/Localization/LangDataDB.csv`

表头固定：

```csv
Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]
```

`Type` 为 `Text`。键的形状：

| 物品 | 键 |
|------|----|
| 增益名 | `Buff/B_{ModId}_Mark_Name` |
| 增益说明 | `Buff/B_{ModId}_Mark_Description` |
| 技能名 | `Skill/S_{ModId}_0_Name` |
| 技能说明 | `Skill/S_{ModId}_0_Description` |

`Chinese` 和 gdata 的 `Name` / `Description` 保持同一句。带引号或换行的单元格按 CSV 规则加引号，内部引号加倍。

增益说明只写属性表达不了的效果。`Buff.DescInit` 会先把数值行拼上，再接 `Description`。非 0 的 `PlusStat` / `PlusPerStat` 走 `Misc.StatString`，数字格式是带正负号的 `{0}`（`+10`、`-10`）。例如 `PlusStat.DMGTaken = 15` 会自己变成「受到伤害量 +15%」，这句不要再写入 `Description` 或 `LangDataDB`。

| 字段 | 自动句子 |
|------|----------|
| `PlusStat.DMGTaken` | 受到伤害量 {0}% |
| `PlusStat.HEALTaken` | 受到治疗量 {0}% |
| `PlusStat.Penetration` | 防御穿透 {0}% |
| `PlusStat.atk` | 攻击力 {0} |
| `PlusPerStat.Damage` | 攻击力 {0}% |
| `PlusStat.reg` | 治疗力 {0} |
| `PlusPerStat.Heal` | 治疗力 {0}% |
| `PlusStat.maxhp` | 最大体力值 {0} |
| `PlusPerStat.MaxHP` | 最大体力值 {0}% |
| `PlusStat.def` | 防御力 {0}% |
| `PlusStat.MPR` | 额外MP {0} |
| `PlusStat.cri` | 暴击率 {0}% |
| `PlusStat.PlusCriDmg` | 暴击伤害 {0}% |
| `PlusStat.CRIGetDMG` | 受到暴击伤害 {0}% |
| `PlusStat.PlusCriHeal` | 暴击治疗 {0}% |
| `PlusStat.dod` | 闪避率 {0}% |
| `PlusStat.hit` | 命中率 {0}% |
| `PlusStat.spd` | 速度 {0} |
| `PlusStat.crihit` | 受到暴击率 {0}% |
| `PlusStat.DeadImmune` | 无法战斗抵抗 {0}% |
| `PlusStat.HIT_CC` / `HIT_DOT` / `HIT_DEBUFF` | 三者相等时合成「减益成功率 {0}%」，否则分别是干扰、痛苦、弱化成功率 |
| `PlusStat.RES_CC` / `RES_DOT` / `RES_DEBUFF` | 三者相等时合成「减益抵抗率 {0}%」，否则分别是干扰、痛苦、弱化抵抗力 |
| `PlusStat.invincible` | 伤害免疫 |
| `PlusStat.PerfectShield` | 完美防御 |
| `PlusStat.Strength` | 保护体力极限 |
| `PlusStat.Weak` | 无法减少体力极限 |
| `PlusStat.HitMaximum` | 解除命中率上限 |
| `PlusStat.AggroPer` | 按档位写「被攻击概率小幅/普通/大幅增加或减少」，不带数字 |

值为 0 或 false 的项不会出现。`AggroPer` 只认大约 ±33、±66、±100 三档。

同一套显示还会根据别的字段补句子，同样不要写进说明：

- `Cantdisable`：无法解除
- `IsFieldBuff`：在当前区域内有效
- `Debuff` 且 `BuffTag` 为 `Debuff` / `DOT` / `CrowdControl`：预览时显示对应图标和成功率
- `Tick` 的伤害、治疗、按最大体力百分比治疗：每回合伤害或治疗
- `MaxStack` 大于 1：名字后面带当前层数和上限
- 运行时的护盾值：保护罩

重写 `DescExtended` 时只返回机制句。数值行在它之前已经加上，不要在重写里再拼一遍。

`LangSystemDB.csv` 只用同一表头，没有系统文案时留空表。

角色选人介绍、战斗短句写在角色 JSON 的 `SelectInfo`、`Text_Battle_*`、`CampSelectWord`，不进这张表。

对话走 `LangDialogueDB.csv`，规则在 `chronoark-mod-dialogue`。

## 颜色和图标

名字用 TMP 富文本：`<sprite name="{ModId}_Mark"><color=#C0392B>标记</color>`。

`TMP_SpriteAssets/Mark.png` 在游戏里的精灵名是 `{ModId}_Mark`。别的模组已经注册的图标直接用它的精灵名，不要再拷一份同名机制图，除非这张图是角色自己的标记。

技能图三张：`Assets/S_{键}/S_{键}_Image_0.png`、`_Image_1.png`、`_Image_2.png`。增益图标：`Assets/B_{键}/B_{键}_Icon.png`。

角色图：

| 用途 | 路径 |
|------|------|
| 战斗头像 | `Assets/{ModId}/{ModId}BattleFace.png` |
| 被动图标 | `Assets/{ModId}/{ModId} passiveIcon.png` |
| 收藏封面 / 技能脸 | `CollectionSprite_Cover`、`CollectionSprite_SkillFace` |
| 战斗立绘 | `Assets/{ModId}/{ModId}BattleChar.png`，并写 `ModEditorJson` |
| 小头像 / 原头像 | `FaceSmallChar`、`FaceOriginChar` |
| 营地 | `CampSD0` 到 `CampSD3` |

脚手架会放 1×1 占位图。换正式图时保持文件名不变。

## 语音

`Audio/{名字}.json`：

```json
{
  "Name": "{ModId}_Hurt_1",
  "path": "AudioFiles\\{ModId}_Hurt_1.ogg",
  "AssetBundlePath": "",
  "Loop": false,
  "Bus": "SE"
}
```

播放：

```csharp
MasterAudio.PlaySound(name, 1f, null, 0f, null, null, false, false);
```

`PlayAttack` 遇到 `skill.PlusHit` 或 `skill.FreeUse` 直接返回。文件还没到位时不要调用播放。
