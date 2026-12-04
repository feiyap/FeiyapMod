# Chrono Ark 对话示例

## 线性四节点 Dia_City.cs（精简模板）

将 `{ModId}`、`{TreeId}`、`{DialogueKeyPrefix}` 替换为实际值。

```csharp
using System;
using ChronoArkMod;
using ChronoArkMod.DialogueCreate;
using ChronoArkMod.ModData;
using Dialogical;
using UnityEngine;

namespace {ModId}
{
    public class Dia_City
    {
        public static string DialogueTreePath_{TreeId}
        {
            get
            {
                if (Extensions.IsNullOrEmpty(Dia_City._DialogueTreePath_{TreeId}))
                {
                    ModInfo modInfo = ModManager.getModInfo("{ModId}");
                    DialogueTree dialogueTree = DialogueCreator.CreateDialogueTree<Dia_City.{TreeId}>();
                    Dia_City._DialogueTreePath_{TreeId} = modInfo.assetInfo.ConstructObjectByCode<DialogueTree>(dialogueTree);
                }
                return Dia_City._DialogueTreePath_{TreeId};
            }
        }

        public static string _DialogueTreePath_{TreeId};

        public class {TreeId} : DialogueCreator
        {
            public override Type FirstNodeCreatorType => typeof(Dia_City.{TreeId}_Node_1);

            public override DialogueParameter SetDialogueParameter(GameObject gameObject)
            {
                return new DialogueParameter
                {
                    AutoPlay = true,
                    UIOffDialogue = true,
                    StoryDialogue = true
                };
            }
        }

        public class {TreeId}_Node_1 : DialogueNodeCreator
        {
            public override DialogueNodeParameter SetDialogueNodeParameter()
            {
                return new DialogueNodeParameter
                {
                    Text = ModManager.getModInfo("{ModId}").localizationInfo.DialogueLocalizeUpdate("{DialogueKeyPrefix}/001"),
                    Standing_Path = ""
                };
            }

            public override Type NextDialogueNodeCreatorType => typeof(Dia_City.{TreeId}_Node_2);
        }

        // Node_2 ~ Node_N-1：同上，key 递增，Standing_Path 按需填写

        public class {TreeId}_Node_4 : DialogueNodeCreator
        {
            public override DialogueNodeParameter SetDialogueNodeParameter()
            {
                return new DialogueNodeParameter
                {
                    Text = ModManager.getModInfo("{ModId}").localizationInfo.DialogueLocalizeUpdate("{DialogueKeyPrefix}/004"),
                    Standing_Path = ModManager.getModInfo("{ModId}").assetInfo.ImageFromAsset("bundle", "Assets/Char/Standing/Normal.png")
                };
            }
        }
    }
}
```

PatchouliKnowledge 实例：`ModId=PatchouliKnowledge`，`TreeId=Patchouli_Ark`，`DialogueKeyPrefix=Dialogue/Patchouli_Ark`。

## DiaNormal.cs 三节点礼物对话（带立绘）

参考 `HakureiReimu/Dialogue/DiaNormal.cs`：

- 属性名：`DialogueTreePath_Gift_Normal`
- 树类：`Gift_Normal`
- Key 前缀：`Dialogue/Reimu_Gift_Normal`
- 每节点不同 `Standing_Path` 表情

## 角色 Character 挂载

```csharp
public class ReimuCharacter : CustomCharacterGDE<ReimuDialogue_Def>
{
    public override void SetValue()
    {
        base.Dialogue_NomalGiftTalk = Dia_Normal.DialogueTreePath_Gift_Normal;
        base.Dialogue_GoodGiftTalks = new List<string>
        {
            Dia_Sake.DialogueTreePath_Gift_Sake,
            Dia_Cake.DialogueTreePath_Gift_Cake,
        };
        base.Dialogue_FriendShipLVTalks = new List<string>
        {
            Dia_Reimu_Lv1.DialogueTreePath_Reimu_Lv1,
            Dia_Reimu_Lv2.DialogueTreePath_Reimu_Lv2,
        };
    }

    public override string Key() => "HakureiReimu";
}
```

## Plugin 城镇 NPC 挂载

```csharp
[HarmonyPatch(typeof(ArkCode))]
private class ArkCode_Plugin
{
    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    public static void ArkCode_Start_Patch(ArkCode __instance)
    {
        GameObject go = __instance.UnlockMainNPCList.FirstOrDefault(g => g.name == "PatchouliKnowledge");
        if (go == null)
        {
            // 克隆模板 NPC、设置 Spine、位置、名称...
            go.GetComponent<Dialogue>().tree =
                AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(
                    Dia_City.DialogueTreePath_Patchouli_Ark, 0);
            __instance.UnlockMainNPCList.Add(go);
        }
        go.SetActive(true);
    }
}
```

## CSV 批量写入规则

用户给出「角色：台词」列表时：

1. 按顺序编号 `001`…
2. 每句拆成 `*说话人\n台词` 写入 Chinese
3. 翻译 Korean / English / Japanese / Chinese-TW
4. 同步生成等数量 `DialogueNodeCreator` 节点

输入示例：

```
露西：帕秋莉小姐，今天身体状况怎么样？
帕秋莉：咳。没事。今天的状况还不错。要出发吗？寻找时光之影。
```

输出 Key：

- `Dialogue/Patchouli_Ark/001`（露西）
- `Dialogue/Patchouli_Ark/002`（帕秋莉）
