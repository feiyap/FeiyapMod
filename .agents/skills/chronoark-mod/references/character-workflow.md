# 角色制作流程

物品不多时，一个技能或增益一个 `.cs`。物品多、计算要共用时，技能和增益可以各自合成一个文件，共用逻辑放在 `Core`。键规则相同。

## 1. 开工前先定口径

对照同职业的现成角色，而不是从空类开始猜：

- 职业只使用已经出现过的 `Role_DPS`、`Role_Tank`、`Role_Support`、`Role_Mage`。
- 性别：`Gender` 0 男，1 女。
- 数值写成长区间。`x` 是 1 级，`y` 是满级。坦克和输出不要共用一套数。
- 原版已经有的状态直接用原版键。嘲讽用 `B_Taunt`，也就是钢铁之心「信赖突击」的「发怒！」，技能效果里写这一键、加 1 层，不要再做一份「发怒」。
- 别的模组已经提供的流血、烧伤、麻痹、震颤一类状态，把那个模组写进 `Dependencies`，直接用它的增益键。
- 固定技和普通技能进卡池，`User` 填角色键。
- 没点名要礼物、好感、城镇对话时，`CanFriendShip` 用 `false`，对话列表留空。

输出起步：体力 23–42，攻击 16–28，恢复 5–9，闪避 2–14，防御 0–2，命中 95–115，暴击 3–15，减益抵抗 0–25，持续伤害抵抗 0–15，控制命中 0–10，控制抵抗 0–20，减益命中 5–30，持续伤害命中 10–40。

坦克起步：体力 26–46，攻击 14–24，恢复 6–12，闪避 0–5，防御 0–15，命中 100–110，暴击 0–5，减益抵抗 10–40，持续伤害抵抗 10–30，控制命中 0–20，控制抵抗 10–40，减益命中 10–40，持续伤害命中 15–50。

设计稿里的额外攻击力用增益做，不要改角色的 `ATK` 区间来冒充临时加成。

## 2. 脚手架

```powershell
pwsh -File scripts/create-character.ps1 -Name "Example" -DisplayName "示例" -Role Role_Tank -Gender 0
```

脚本会生成：

- `{ModId}/ChronoArkMod.json`、`ChronoArkModEditor.json`
- 角色 JSON、一张固定技、一条目标技能效果
- `Mod Projects/{ModId}` 下的插件、`ModDefinition`、`ModItemKeys`、被动、固定技
- 引用游戏程序集和模组加载器，并把 DLL 覆盖为 `Assemblies/{ModId}.dll`
- 1×1 占位图，保证缺正式图时还能进编辑器

已存在的目录不会覆盖，除非加上 `-Force`。有前置模组时再加 `-Dependency "前置模组Id"`。

生成出来的被动只继承 `Passive_Char`。要开战、回合开始或受伤时做事，再按 [interfaces.md](interfaces.md) 加上对应接口。

## 3. 数据

每个物品一个 JSON，放在 `{ModId}/gdata/Add/{键}.json`。键就是文件名和根属性名。

| 种类 | 键 |
|------|----|
| 角色 | `{ModId}` |
| 固定技与普通技 | `S_{ModId}_{n}` |
| 衍生牌 | `S_{ModId}_{n}_{后缀}` |
| 稀有 | `S_{ModId}_Rare_{n}` |
| 露西 | `S_{ModId}_LucyD` |
| 增益 | `B_{ModId}_{名字}` |
| 打在目标上的效果 | `SE_T_S_{...}` |
| 打在自己上的效果 | `SE_S_S_{...}` |

角色的 `PassiveClassName` 指向 `命名空间.P_{ModId}`，`FirstSkill` 指向固定技。技能的 `SkillExtended` 指向 `命名空间.类名`。增益的 `ClassName` 同样。

能被正常抽到的牌，`User` 填角色键。只能被生成、不能被正常获取的衍生牌，`User` 填 `""`。`User` 一旦写成角色键，这张牌就进入该角色牌池，升级和使用技能书时会被抽到。

衍生牌挂在父技能上：父技能的 `PlusSkillView` 填衍生牌的键。

```json
"PlusSkillView": "S_{ModId}_0_Token"
```

衍生牌自己的 JSON 里 `"User": ""`。

立绘路径相对 `Assets/`，反斜杠写成 JSON 转义，例如 `{ModId}\\{ModId}BattleFace.png`。选人立绘、战斗立绘和营地 SD 还要在 `gdata/ModEditorJson/` 里各有一份。

## 4. 代码怎么拆

物品不多时：`Skill/S_*.cs`、`Buff/B_*.cs` 一类一文件，并在 csproj 的 `Compile Include` 里逐个加上。

物品多时：

- `Skill/{ModId}Skills.cs` 放全部 `Skill_Extended`
- `Buff/{ModId}Buffs.cs` 放全部 `Buff`
- `Core/{ModId}Util.cs` 放多张牌共用的计算

类名仍然必须等于 gdata 键。命名空间等于模组 id。

被动继承 `Passive_Char`，`Init` 里 `OnePassive = true`。接口按需要的时机另加，被动和 `IP_BattleStart_Ones` 没有绑定关系。开战给增益、回合开始、受伤，可以写在被动上，也可以写在增益上。

## 5. 文本和图

玩家看到的是 `Localization/LangDataDB.csv` 的 `Chinese` 列。gdata 里的 `Name`、`Description` 也要写上同一句中文。需要英文时同时填 `English`。增益的 `Description` 不要重复程序会从 `PlusStat` 等属性补上的句子，规则见 [localization-audio.md](localization-audio.md)。技能说明里的「施加 XX 减益」「获得 / 自身获得 XX 增益」不要手写，交给 `SE_T_` / `SE_S_`，规则见 [SKILL.md](../SKILL.md) 的「技能说明里的施加与获得」。

`<sprite name="{ModId}_{短名}">` 对应 `TMP_SpriteAssets/{短名}.png`。

语音是可选项。有台词再加 `Audio/*.json` 和 `AudioFiles/*.ogg`，用 `MasterAudio.PlaySound`。攻击语音跳过 `PlusHit` 和 `FreeUse`，避免临时牌也喊一嗓子。

## 6. 收尾

- `ModItemKeys` 为每个 gdata 键加一条 `public static string`。增益、技能、技能效果的前缀分别是 `Buff_`、`Skill_`、`SkillEffect_`。
- `dotnet msbuild` 编译。
- DLL 只留带时间戳的那一份。
- 进游戏看选人、开战、固定技和衍生牌描述是否还是键名。显示键名说明 CSV 键和 gdata 键不一致。
- 衍生牌不能出现在升级和技能书的候选里。出现了就是 `User` 写成了角色键。
