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
    /// Role_Sage（贤者）最小必要兼容补丁：
    /// 1. 补齐 Set_AllyData 时贤者职业的初始基础牌与血雾2级追加牌，避免开局缺牌；
    /// 2. 拦截原版 SkillAutoRemove_DefultSkill 避免未识别职业进入死循环；
    /// 3. 补全模组编辑器职业下拉框。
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
}
