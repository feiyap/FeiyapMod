using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData;
using HarmonyLib;

namespace TouhouBasic
{
    /// <summary>
    /// 东方模组前置入口。
    /// </summary>
    [PluginConfig("TouhouBasic", "Feiyap", "1.0.0")]
    public class TouhouBasic_Plugin : ChronoArkPlugin
    {
        private Harmony harmony;

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
            }
        }

        public override void Initialize()
        {
            this.harmony = new Harmony(base.GetGuid());
            this.harmony.PatchAll();
        }

        public override void OnModLoaded()
        {
            base.OnModLoaded();
            this.OnModSettingUpdate();
        }
    }

    /// <summary>
    /// Role_Sage（贤者）职业兼容与专属能力补丁：
    /// 1. 补齐 Set_AllyData 时贤者职业的初始基础牌与血雾2级追加牌，避免开局缺牌；
    /// 2. 拦截原版 SkillAutoRemove_DefultSkill 避免未识别职业进入死循环；
    /// 3. 补全模组编辑器职业下拉框；
    /// 4. 贤者专属职业能力：每次升级时，额外获得 1 次获取技能的机会。
    /// </summary>
    [HarmonyPatch(typeof(Character))]
    public static class RoleSage_Character_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch("Set_AllyData")]
        public static void Set_AllyData_Postfix(Character __instance, GDECharacterData Data)
        {
            if (__instance == null || Data == null || Data.Role == null || Data.Role.Key != ModItemKeys.CharRole_Role_Sage)
            {
                return;
            }
            // 若角色未配置自定义固定技能，则使用贤者默认技能
            if (__instance.BasicSkill == null || __instance.BasicSkill.SkillInfo == null)
            {
                __instance.BasicSkill = new CharInfoSkillData(ModItemKeys.Skill_S_Sage_Default);
            }
            // 仅在尚未被外部机制填充默认牌时补齐 5 张基础牌（以及血雾2级额外1张）
            bool hasDefault = __instance.SkillDatas != null && __instance.SkillDatas.Any((CharInfoSkillData s) =>
                s != null && s.SkillInfo != null && s.SkillInfo.Category != null && s.SkillInfo.Category.Key == GDEItemKeys.SkillCategory_DefultSkill);
            if (!hasDefault && __instance.SkillDatas != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    __instance.SkillDatas.Add(new CharInfoSkillData(ModItemKeys.Skill_S_Sage_Default));
                }
                if (PlayData.TSavedata != null && PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.Level >= 2)
                {
                    __instance.SkillDatas.Add(new CharInfoSkillData(ModItemKeys.Skill_S_Sage_Default));
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch("SkillAutoRemove_DefultSkill")]
        public static bool SkillAutoRemove_DefultSkill_Prefix(Character __instance)
        {
            if (__instance == null || __instance.GetData == null || __instance.GetData.Role == null)
            {
                return true;
            }
            if (__instance.GetData.Role.Key != ModItemKeys.CharRole_Role_Sage)
            {
                return true;
            }
            if (PlayData.TSavedata == null || __instance.SkillDatas == null)
            {
                return false;
            }
            while (__instance.SkillDatas.Count > PlayData.TSavedata.SkillMinNum)
            {
                CharInfoSkillData defSkill = __instance.SkillDatas.Find((CharInfoSkillData s) =>
                    s != null && s.SkillInfo != null && s.SkillInfo.Category != null && s.SkillInfo.Category.Key == GDEItemKeys.SkillCategory_DefultSkill);
                if (defSkill == null)
                {
                    break;
                }
                __instance.SkillDatas.Remove(defSkill);
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(ChronoArkMod.ModEditor.ModEditorInfo), "GetGameKey")]
    public static class RoleSage_ModEditor_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(string Schema, ref List<string> __result)
        {
            if (Schema != GDESchemaKeys.CharRole || __result == null)
            {
                return;
            }
            string sageRole = ModItemKeys.CharRole_Role_Sage;
            if (!__result.Contains(sageRole))
            {
                List<string> merged = new List<string>(__result);
                merged.Add(sageRole);
                __result = merged;
            }
        }
    }

    /// <summary>
    /// 贤者职业专属能力：每次升级时，额外获得 1 次获取技能的机会。
    /// 通过在 FieldSystem.DelayInput 队尾追加协程实现，确保在首次选牌结算完成后再抽取额外候选技能。
    /// </summary>
    [HarmonyPatch(typeof(CharFace), "Upgrade", new Type[] { typeof(bool) })]
    public static class RoleSage_CharFaceUpgrade_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(CharFace __instance, out int __state)
        {
            __state = __instance != null && __instance.AllyCharacter != null && __instance.AllyCharacter.Info != null
                ? __instance.AllyCharacter.Info.LV
                : -1;
        }

        [HarmonyPostfix]
        public static void Postfix(CharFace __instance, int __state)
        {
            if (__state < 0 || __instance == null || __instance.AllyCharacter == null || __instance.AllyCharacter.Info == null)
            {
                return;
            }
            Character info = __instance.AllyCharacter.Info;
            if (info.LV <= __state)
            {
                return;
            }
            if (info.GetData == null || info.GetData.Role == null || info.GetData.Role.Key != ModItemKeys.CharRole_Role_Sage)
            {
                return;
            }
            if (FieldSystem.instance == null)
            {
                return;
            }
            FieldSystem.DelayInput(Co_SageExtraSkillSelect(__instance));
        }

        private static IEnumerator Co_SageExtraSkillSelect(CharFace face)
        {
            if (face == null || face.AllyCharacter == null || face.AllyCharacter.Info == null)
            {
                yield break;
            }
            List<Skill> choices = face.GetRandomSkill();
            if (choices == null || choices.Count == 0)
            {
                yield break;
            }
            yield return BattleSystem.I_OtherSkillSelect(
                choices,
                new SkillButton.SkillClickDel(face.SkillAdd),
                ScriptLocalization.System_Item.SkillAdd,
                false, true, true, true, false);
        }
    }

    [HarmonyPatch(typeof(CharacterWindow), "Upgrade", new Type[] { typeof(bool) })]
    public static class RoleSage_CharacterWindowUpgrade_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(CharacterWindow __instance, out int __state)
        {
            __state = __instance != null && __instance.AllyCharacter != null && __instance.AllyCharacter.Info != null
                ? __instance.AllyCharacter.Info.LV
                : -1;
        }

        [HarmonyPostfix]
        public static void Postfix(CharacterWindow __instance, int __state)
        {
            if (__state < 0 || __instance == null || __instance.AllyCharacter == null || __instance.AllyCharacter.Info == null)
            {
                return;
            }
            Character info = __instance.AllyCharacter.Info;
            if (info.LV <= __state)
            {
                return;
            }
            if (info.GetData == null || info.GetData.Role == null || info.GetData.Role.Key != ModItemKeys.CharRole_Role_Sage)
            {
                return;
            }
            if (FieldSystem.instance == null)
            {
                return;
            }
            FieldSystem.DelayInput(Co_SageExtraSkillSelect(__instance));
        }

        private static IEnumerator Co_SageExtraSkillSelect(CharacterWindow win)
        {
            if (win == null || win.AllyCharacter == null || win.AllyCharacter.Info == null)
            {
                yield break;
            }
            List<Skill> choices = win.GetRandomSkill();
            if (choices == null || choices.Count == 0)
            {
                yield break;
            }
            yield return BattleSystem.I_OtherSkillSelect(
                choices,
                new SkillButton.SkillClickDel(win.SkillAdd),
                ScriptLocalization.System_Item.SkillAdd,
                false, true, true, true, false);
        }
    }
}
