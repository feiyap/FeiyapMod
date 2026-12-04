---
name: chronoark-mod-dialogue
description: >-
  Build Chrono Ark mod dialogue localization (LangDialogueDB.csv) and code-generated
  dialogue trees (DialogueCreator / Dia_*.cs). Use when working on Chrono Ark modding,
  时空方舟模组, LangDialogueDB, DialogueCreate, 对话树, 城镇对话, gift talk, friendship dialogue,
  or wiring Dialogue.tree in Plugin / CustomCharacterGDE.
---

# Chrono Ark 模组对话 Skill

为 Chrono Ark Mod 提供 **本地化 CSV + C# 对话树** 的标准工作流。参考实现：`HakureiReimu`（`Dialogue/DiaNormal.cs`）、`PatchouliKnowledge`（`Dialogue/Dia_City.cs`）。

## 触发条件

- 新建或修改 `LangDialogueDB.csv`
- 编写 `Dialogue/Dia_*.cs` 对话树
- 城镇 NPC / 角色礼物 / 好感度对话
- 在 `Plugin` 或 `*Character.cs` 中挂载 `DialogueTree`

## 工作流清单

```
- [ ] 1. 确定对话 ID（如 Dialogue/Patchouli_Ark）
- [ ] 2. 编写 LangDialogueDB.csv（001 起递增）
- [ ] 3. 创建 Dia_*.cs（节点数 = CSV 条目数）
- [ ] 4. csproj 加入 Compile Include
- [ ] 5. 挂载对话树（Plugin 或 Character GDE）
- [ ] 6. 编译 DLL 并测试
```

## Step 1：命名约定

| 用途 | Key 格式 | C# 类名示例 |
|------|----------|-------------|
| 城镇 Ark NPC | `Dialogue/{Name}_Ark/001` | `Dia_City` → `Patchouli_Ark` |
| 普通礼物 | `Dialogue/{Char}_Gift_Normal/001` | `Dia_Normal` → `Gift_Normal` |
| 特定礼物 | `Dialogue/{Char}_Gift_{Item}/001` | `Dia_Sake` |
| 好感度 | `Dialogue/{Char}_Lv{N}/001` | `Dia_Reimu_Lv1` |

- Key 末段三位数字：`001`、`002`… 与节点顺序一一对应
- `Type` 固定为 `Text`
- CSV 与 C# 中的 key 字符串必须完全一致

## Step 2：LangDialogueDB.csv

路径：`{ModFolder}/Localization/LangDialogueDB.csv`

表头（固定）：

```csv
Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]
```

正文格式（仿 HakureiReimu）：

- 每行一条台词；多行文本用引号包裹
- 说话人：`*角色名` + 换行 + 台词
- 至少填 `Chinese`；建议同步 `English`、`Korean`、`Japanese`、`Chinese-TW`
- 专有名词与同模组其他 CSV 保持一致（如「时光之影」→ `Time Shade` / `タイムシェイド` / `시간의 그림자`）

示例：

```csv
Dialogue/Patchouli_Ark/001,Text,,"*Lucy
Miss Patchouli, how are you feeling today?","*Lucy
Miss Patchouli, how are you feeling today?","*ルシー
パチュリーさん、今日の体調はいかがですか？","*露西
帕秋莉小姐，今天身体状况怎么样？","*露西
帕秋莉小姐，今天身體狀況怎麼樣？"
```

## Step 3：Dia_*.cs 对话树

路径：`Mod Projects/{ModName}/Dialogue/Dia_*.cs`

### 骨架（每个对话文件）

1. 外层类：`Dia_{Purpose}`，含 lazy 静态属性 `DialogueTreePath_{Id}` 与缓存字段
2. 内层 `DialogueCreator` 子类：定义 `FirstNodeCreatorType`、`SetDialogueParameter`
3. 内层 `DialogueNodeCreator` 子类：每节点一条 CSV key；末节点无 `NextDialogueNodeCreatorType`

### 必选 using

```csharp
using System;
using ChronoArkMod;
using ChronoArkMod.DialogueCreate;
using ChronoArkMod.ModData;
using Dialogical;
using UnityEngine;
```

### 对话参数（礼物/城镇/好感度通用）

```csharp
return new DialogueParameter
{
    AutoPlay = true,
    UIOffDialogue = true,
    StoryDialogue = true
};
```

### 节点文本绑定

```csharp
Text = ModManager.getModInfo("{ModId}").localizationInfo.DialogueLocalizeUpdate("Dialogue/{Id}/001")
```

### 立绘 Standing_Path

| 场景 | 做法 |
|------|------|
| 角色礼物/好感度 | `assetInfo.ImageFromAsset("bundle", "Assets/.../Standing.png")` |
| 城镇 Spine NPC | 露西等无立绘节点用 `""`；角色台词可用 Standing PNG |
| 参考 | `HakureiReimu/Dialogue/DiaNormal.cs` 各节点不同表情 |

### 树路径生成（固定模式）

```csharp
ModInfo modInfo = ModManager.getModInfo("{ModId}");
DialogueTree tree = DialogueCreator.CreateDialogueTree<Dia_X.{TreeClass}>();
return modInfo.assetInfo.ConstructObjectByCode<DialogueTree>(tree);
```

分支对话：在节点上 override `NextDialogueNodeCreatorTypes`（返回 `Type[]`），参考 `Dia_Reimu_Lv2.cs`。

完整模板见 [examples.md](examples.md)。

## Step 4：csproj

在 `PatchouliKnowledge.csproj`（或对应项目）的 Compile ItemGroup 添加：

```xml
<Compile Include="Dialogue\Dia_City.cs" />
```

## Step 5：挂载对话树

### A.  playable 角色（礼物 / 好感度）

在 `{Char}Character.cs`（继承 `CustomCharacterGDE`）的 `SetValue()`：

```csharp
base.Dialogue_NomalGiftTalk = Dia_Normal.DialogueTreePath_Gift_Normal;
base.Dialogue_GoodGiftTalks = new List<string> { Dia_Sake.DialogueTreePath_Gift_Sake, ... };
base.Dialogue_FriendShipLVTalks = new List<string> { Dia_Reimu_Lv1.DialogueTreePath_Reimu_Lv1, ... };
```

参考：`HakureiReimu/Dialogue/ReimuCharacter.cs`

### B. 城镇 Ark NPC（Plugin Harmony）

在 `ArkCode_Start_Patch` 中，**只**赋值一次：

```csharp
gameObject.GetComponent<Dialogue>().tree =
    AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(
        Dia_City.DialogueTreePath_Patchouli_Ark, 0);
```

常见错误：

- ❌ 先加载 `.asset` 再被代码树覆盖（重复赋值）
- ❌ `Dia_City.DialogueTreePath_Xxx.Dialogue_NomalGiftTalk`（路径属性已是 `string`）
- ✅ 直接用 `Dia_*.DialogueTreePath_{Id}`

## Step 6：验证

1. Visual Studio 编译 `Mod Projects/{ModName}` → DLL 输出到模组目录
2. 进游戏触发对应对话（城镇点击 NPC / 送礼 / 好感度升级）
3. 若文本显示 key 原文：检查 CSV 路径、ModId、`DialogueLocalizeUpdate` key 是否一致

## 参考模组路径

| 内容 | 路径 |
|------|------|
| CSV 范例 | `Mod/HakureiReimu/Localization/LangDialogueDB.csv` |
| 简单线性树 | `Mod Projects/HakureiReimu/Dialogue/DiaNormal.cs` |
| 分支树 | `Mod Projects/HakureiReimu/Dialogue/Dia_Reimu_Lv2.cs` |
| 角色挂载 | `Mod Projects/HakureiReimu/Dialogue/ReimuCharacter.cs` |
| 城镇 Ark | `Mod Projects/PatchouliKnowledge/Dialogue/Dia_City.cs` |

## 扩展资源

- 多文件对话模板与 Plugin 片段：[examples.md](examples.md)
