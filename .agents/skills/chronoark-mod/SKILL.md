---
name: chronoark-mod
description: >-
  Build and maintain Chrono Ark (超时空方舟) character mods: dual-folder gdata plus
  C# projects, skills, buffs, passives, localization, and audio. Use when working
  on Chrono Ark modding, 时空方舟模组, 超时空方舟, creating or editing characters, skills,
  buffs, or scaffolding a character mod. Dialogue trees stay in chronoark-mod-dialogue.
---

# Chrono Ark Mod Skill

为超时空方舟角色模组提供路径发现、索引查询和脚手架。数据放在模组目录，行为放在 C# 工程，两边的键必须一致。

对话树不在这里做。城镇、礼物、好感度对话改用 `chronoark-mod-dialogue`。

## 触发条件

- 用户提到超时空方舟、时空方舟、Chrono Ark 模组
- 新建或修改角色、技能、增益、被动、露西技能、本地化、战斗语音
- 需要查原版钩子（`IP_*`、`Skill_Extended`、`Buff`）或已安装模组里的写法

## 目录契约

同一个模组拆成两处，名字必须一致：

| 位置 | 内容 |
|------|------|
| `{modRoot}/{ModId}/` | 游戏加载的数据：`ChronoArkMod.json`、`gdata/`、`Localization/`、`Assets/`、`Audio/`、`TMP_SpriteAssets/`、`Assemblies/` |
| `{modRoot}/Mod Projects/{ModId}/` | C# 工程。编译后的 DLL 只进 `{ModId}/Assemblies/` |

物品少时，一个技能或增益一个 `.cs`。物品多、计算要共用时，技能和增益可以各自合成一个文件，共用逻辑放在 `Core`。

## 配置优先级

```
1. 模组仓库根目录 .chronoark-mod.json
2. 本 Skill 的 config.json（从 config.example.json 复制）
3. Steam 库自动发现（AppId 1188930）
4. 创意工坊 3345774100（模组加载器，提供 Harmony）
```

发现到的路径写回 `config.json`。用户写明的路径优先，不要改游戏安装目录。`config.json`、`cache/` 是本机文件，不要随 Skill 发布。

## 每次任务

```
1. config.json 为空或路径失效时，运行 scripts/discover-roots.ps1
2. cache/indexes/ 里没有目标时，运行 scripts/build-index.ps1
3. 先 query-index.ps1，再打开它给出的文件。不要凭记忆发明 API
4. 行为对不上 gdata 字段时，再运行 scripts/decompile-chronoark.ps1，只读缓存里的反编译源码
5. 新角色用 scripts/create-character.ps1 生成空壳，再按 references/character-workflow.md 填内容
```

```powershell
pwsh -File scripts/discover-roots.ps1
pwsh -File scripts/build-index.ps1
pwsh -File scripts/query-index.ps1 -Type skill -Keyword "S_"
pwsh -File scripts/query-index.ps1 -Type api -Keyword "IP_Hit"
pwsh -File scripts/query-index.ps1 -Type class -Keyword "Passive_Char"
pwsh -File scripts/create-character.ps1 -Name "Example" -DisplayName "示例" -Role Role_Tank
```

索引只保存键、类型签名、文件路径和行号。源码按路径回读。索引扫描的是本机 `modRoot`，不要提交或打包 `cache/`。

## 编写顺序

新角色按这个顺序，细节在 [character-workflow.md](references/character-workflow.md)：

```
- [ ] 1. 对照同职业的现成角色定数值；有前置模组时再写 Dependencies
- [ ] 2. 脚手架：清单、工程、被动、固定技
- [ ] 3. gdata：角色、技能、增益、技能效果
- [ ] 4. C#：被动、Skill_Extended、Buff。类名等于 gdata 键
- [ ] 5. LangDataDB.csv 与 JSON 的 Name/Description 一起写
- [ ] 6. 占位图、TMP 图标、需要时再加 Audio
- [ ] 7. ModItemKeys 补齐，编译进 Assemblies
```

字段表见 [gdata.md](references/gdata.md)。类骨架见 [code-patterns.md](references/code-patterns.md)。战斗接口见 [interfaces.md](references/interfaces.md)。文本、图标、语音见 [localization-audio.md](references/localization-audio.md)。

## 查询时读哪类实现

| 需求 | 在索引里找 |
|------|------------|
| 标准技能、伤害和层数走技能效果 | `schema` 为 Skill 的固定技，以及它的 `Effect_Target` |
| 某个时机要做事 | [interfaces.md](references/interfaces.md) 里对应的 `IP_*`，实现在被动、增益或技能扩展上都可以 |
| 只能生成、不能抽到的衍生牌 | 父技能的 `PlusSkillView`，衍生牌自己的 `User` 留空 |
| 闪避判定改结果 | `BattleChar.DodgeCheck` 的后缀补丁 |
| 临时打出另一张牌 | `Skill.TempSkill` |
| 已有的持续伤害或减益 | 原版或别的模组已经注册的 Buff 键。嘲讽用原版 `B_Taunt`（发怒！），不要重写同一种状态 |

## 关键原则

- 键一致：gdata 键、`SkillExtended` / `ClassName`、C# 类名、`ModItemKeys` 字符串是同一套名字。`SkillExtended` 写成 `命名空间.类名`。
- 伤害、命中、暴击、附带的增益优先写在 `SE_T_` / `SE_S_`。C# 只写数据表达不了的行为。说明里手写的施加、获得按下一节改，先列清单再动文件。
- 增益说明只写属性表达不了的效果。`PlusStat` / `PlusPerStat` 以及无法解除、领域、每回合伤害治疗、层数上限，会在显示时自动补上。例如 `PlusStat.DMGTaken` 会生成「受到伤害量 +N%」，不要再写入 `Description`。对照见 [localization-audio.md](references/localization-audio.md)。
- 原版或别的模组已经提供的状态，用它的键，不要在角色模组里再实现一份。别的模组还要写进 `Dependencies`。钢铁之心「信赖突击」的「发怒！」是原版 `B_Taunt`，技能效果的 `Buffs` 写这一键、加 1 层；不要再继承 `B_Taunt` 做一份名为「发怒」的角色增益。
- 只能生成、不能正常获得的衍生牌：父技能用 `PlusSkillView` 指向它，它自己的 `User` 留空。`User` 写成角色键就会进该角色牌池，升级和技能书会把它抽出来。
- Harmony 只在现有接口改不了结算结果时使用。插件保持 `PatchAll`。
- 游戏内热更新会把 `{ModId}` 加当前时间写进 `TempAssemblyName` 和 csproj 的 `AssemblyName`。`Assemblies` 里只放正式文件名 `{ModId}.dll`，不要留下临时 DLL。细节见下方「构建」。
- 反编译源码放在本 Skill 的 `cache/decompiled/`，不放进模组目录，不随模组或 Skill 分发。
- 代码注释用简体中文。
- 用户没要礼物或好感度时，不要做对话树。要做时改用 `chronoark-mod-dialogue`。

## 技能说明里的施加与获得

技能说明里手写的「施加 XX 减益」「获得 XX 增益」「自身获得 XX 增益」，改由技能效果赋予，并删掉这句说明。引擎会按 `Buffs` 自动写出施加或获得，删句之后卡面仍会显示。

做这件事时先给出修改清单，确认后再改文件。清单写明每张技能要删的句子，以及对应的 `SE_T_` / `SE_S_`、增益键和层数。

- 「施加 XX 减益」写进 `SE_T_` 的 `Buffs`。目标是自己时，减益仍落在自己身上。
- 「获得 / 自身获得 XX 增益」写进 `SE_S_` 的 `Buffs`。同一键写多次就是多层。`Buffs` 和 `BuffPlusTagPer` 一一对应；要保持必中时，沿用原来的成功率加成。
- 中文、英文、日语、韩语、繁体和 gdata 的 `Description` 删同一句。降费、消耗、生成牌留下。
- 代码里对应的 `BuffAdd` 去掉，避免和技能效果各加一次。`SkillUseSingle` 先于技能效果执行。要先清掉旧状态时，清状态留在 `SkillUseSingle`，新状态交给 `SE_S_`。没有这句说明的其他入口仍由代码赋予。
- 已经处于更高阶段时，无条件的 `SE_S_` 仍会加上较低的状态。粒子结束后把这次多出来的较低状态拿掉，避免降阶。
- 这些不改：击杀、只给已受伤队友一类条件才获得，技能效果会打在技能目标全体上，表达不了这个判断；增益说明和被动说明；说明里本来就没写、已经由技能效果赋予的状态。

## 构建

在 `Mod Projects/{ModId}/` 下：

```powershell
dotnet msbuild "{ModId}.csproj" /p:Configuration=Debug
```

热更新不能覆盖已经加载的同名程序集，所以编辑器每次编译都换一个临时程序集名：`{ModId}` 加当前时间，例如 `Valentina2026111302702`。它写进 `ChronoArkModEditor.json` 的 `TempAssemblyName`，并同步写成 csproj 的 `<AssemblyName>`。`AssemblyName` 字段本身保持 `{ModId}`，不要手改。

编完后，编辑器把 `bin/Debug/{TempAssemblyName}.dll` 复制并覆盖为 `{modRoot}/{ModId}/Assemblies/{ModId}.dll`。放进 `Assemblies`、给其他模组引用的是这个正式文件名。

`CopyToModAssemblies` 必须做同样的事：覆盖 `Assemblies/{ModId}.dll`，再删除同目录其他 `{ModId}*.dll`。不要按临时文件名拷进 `Assemblies`，也不要删除 `{ModId}.dll`。游戏会加载该目录里的每一个 DLL，留下临时文件就会把同一模组加载两次。

`{ModId}.dll` 的文件名是稳定的，内部程序集名仍是上次编译的临时名。其他模组引用它时，编译器绑定的是这个内部名。前置模组重新热更新后，依赖它的模组要再编译一次。

确认 `{ModId}/Assemblies/` 里只有 `{ModId}.dll`，没有 `{ModId}` 加时间戳的第二份。
