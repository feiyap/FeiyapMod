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
using Scrolls;

namespace Morichika
{
    public class Morichika_Plugin: ChronoArkPlugin
    {
        public override void Dispose()
        {
            Harmony harmony = this.harmony;
            if (harmony != null)
            {
                harmony.UnpatchSelf();
            }
        }

        public override void Initialize()
        {
            this.harmony = new Harmony(base.GetGuid());
            this.harmony.PatchAll();
        }

        private Harmony harmony;
    }

    [HarmonyPatch(typeof(Scroll_UseDefult), "ScrollUseEffect")]
    class ScrollUseEffect_Patch
    {
        static void Postfix()
        {
            if (PlayData.TSavedata == null || PlayData.TSavedata.Party == null)
            {
                return;
            }
            List<IP_ScrollUse> list = new List<IP_ScrollUse>();
            foreach (Character chara in PlayData.TSavedata.Party)
            {
                if (chara != null && chara.Passive is IP_ScrollUse scrollUse)
                {
                    list.Add(scrollUse);
                }
            }
            foreach (IP_ScrollUse ip_ScrollUse in list)
            {
                ip_ScrollUse.ScrollUse();
            }
        }
    }

    [HarmonyPatch(typeof(FieldSystem), "StageStart")]
    class StageStart_Patch
    {
        static void Prefix(out bool __state)
        {
            __state = PlayData.TSavedata != null && PlayData.TSavedata.IsLoaded;
        }

        static void Postfix(bool __state)
        {
            if (PlayData.TSavedata == null || PlayData.TSavedata.Party == null)
            {
                return;
            }
            List<IP_StageStart> list = new List<IP_StageStart>();
            foreach (Character chara in PlayData.TSavedata.Party)
            {
                if (chara != null && chara.Passive is IP_StageStart stageStart)
                {
                    list.Add(stageStart);
                }
            }
            foreach (IP_StageStart ip_StageStart in list)
            {
                if (ip_StageStart is P_Morichika morichikaPassive)
                {
                    morichikaPassive.OnStageStart(__state);
                }
                else
                {
                    ip_StageStart.StageStart();
                }
            }
        }
    }

    [HarmonyPatch(typeof(Item_Scroll), "ToolTip")]
    class ScrollRecycleTooltip_Patch
    {
        static void Postfix(Item_Scroll __instance, ref string __result)
        {
            if (__instance == null)
            {
                return;
            }
            if (S_Morichika_Rare_1.ActiveRecycleUI == null
                || S_Morichika_Rare_1.ActiveRecycleUI.gameObject == null
                || !S_Morichika_Rare_1.ActiveRecycleUI.gameObject.activeInHierarchy)
            {
                return;
            }
            if (S_Morichika_Rare_1.TryGetRecycleTooltip(__instance.itemkey, out string recycleDesc))
            {
                __result = Misc.InputColor("<size=28><b>" + __instance.GetName + "</b></size>", __instance.ColorKey)
                    + "\n<color=#FFD700>" + ModLocalization.MorichikaRecycleTooltipHeader + "</color>\n"
                    + recycleDesc;
            }
        }
    }

    internal static class MorichikaSkillClone
    {
        private static string SafeSkillLabel(Skill src)
        {
            if (src == null) return "<null>";
            if (src.MySkill == null) return "<null MySkill>";
            string key = !string.IsNullOrEmpty(src.MySkill.KeyID) ? src.MySkill.KeyID : src.MySkill.Key;
            return (key ?? "<no-key>") + " (" + (src.MySkill.Name ?? "") + ")";
        }

        public static Skill SafePerfectClone(Skill src, BattleChar userOverride = null)
        {
            if (src == null)
            {
                return null;
            }

            BattleChar master = userOverride ?? src.Master;
            BattleTeam team = src.MyTeam ?? (BattleSystem.instance != null ? BattleSystem.instance.AllyTeam : null);

            // 1. 首选原版完美复制 (Perfect = true, NewCharinfo = true)
            try
            {
                Skill cloned = src.CloneSkill(true, master, null, true);
                if (cloned != null)
                {
                    cloned.MyButton = null;
                    return cloned;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Morichika] CloneSkill(true, NewCharinfo:true) failed for "
                    + SafeSkillLabel(src) + ": " + ex);
            }

            // 2. 降级尝试 NewCharinfo = false（绕过第三方 CharinfoSkilldata.SKillExtended.Clone() 异常）
            try
            {
                Skill cloned = src.CloneSkill(true, master, null, false);
                if (cloned != null)
                {
                    cloned.MyButton = null;
                    return cloned;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Morichika] CloneSkill(true, NewCharinfo:false) failed for "
                    + SafeSkillLabel(src) + ": " + ex);
            }

            // 3. 降级尝试非 Perfect 克隆 + 逐个安全补齐状态与额外强化（隔离单个异常 Skill_Extended）
            Skill fallback = null;
            try
            {
                fallback = src.CloneSkill(false, master, null, false);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Morichika] CloneSkill(false) failed for "
                    + SafeSkillLabel(src) + ": " + ex);
            }

            // 4. 最终兜底：按 KeyID / Key 重新构造 TempSkill
            if (fallback == null && src.MySkill != null)
            {
                string key = !string.IsNullOrEmpty(src.MySkill.KeyID) ? src.MySkill.KeyID : src.MySkill.Key;
                if (!string.IsNullOrEmpty(key))
                {
                    try
                    {
                        fallback = Skill.TempSkill(key, master, team);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[Morichika] TempSkill fallback failed for "
                            + SafeSkillLabel(src) + " (key=" + key + "): " + ex);
                    }
                }
            }

            if (fallback != null)
            {
                fallback.MyButton = null;
                CopyScalarStateAndMissingExtendeds(src, fallback, master);
            }

            return fallback;
        }

        private static void CopyScalarStateAndMissingExtendeds(Skill src, Skill dst, BattleChar master)
        {
            try
            {
                dst._AP = src._AP;
                dst.APChange = src.APChange;
                dst.AutoDelete = src.AutoDelete;
                dst._Counting = src._Counting;
                dst.NotCount = src.NotCount;
                dst.NoExchange = src.NoExchange;
                dst.Disposable = src.Disposable;
                dst.BasicOption = src.BasicOption;
                dst.SkillExtendedImage = src.SkillExtendedImage;
                dst.Enforce = src.Enforce;
                dst.Enforce_Weak = src.Enforce_Weak;
                dst.Enforce_CantUse = src.Enforce_CantUse;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Morichika] CopyScalarState failed for " + SafeSkillLabel(src) + ": " + ex);
            }

            if (src.AllExtendeds == null || dst.AllExtendeds == null)
            {
                return;
            }

            foreach (Skill_Extended ext in src.AllExtendeds)
            {
                if (ext == null || ext.isDestroy || ext.NoClone || ext.isDataExtended)
                {
                    continue;
                }

                bool alreadyExists = false;
                if (!ext.CanMultyStack)
                {
                    if (ext.Data != null && !string.IsNullOrEmpty(ext.Data.Key))
                    {
                        alreadyExists = dst.AllExtendeds.Any(e => e != null && e.Data != null && e.Data.Key == ext.Data.Key);
                    }
                    else
                    {
                        alreadyExists = dst.AllExtendeds.Any(e => e != null && e.GetType() == ext.GetType());
                    }
                }
                if (alreadyExists)
                {
                    continue;
                }

                try
                {
                    Skill_Extended clonedExt = Skill_Extended.ExtendedClone(master, ext, dst);
                    if (clonedExt != null)
                    {
                        if (ext.BattleExtended)
                        {
                            dst.ExtendedAdd_Battle(clonedExt);
                        }
                        else
                        {
                            dst.ExtendedAdd(clonedExt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[Morichika] Skip broken Skill_Extended " + ext.GetType().Name
                        + " on " + SafeSkillLabel(src) + ": " + ex);
                    if (ext.Data != null && !string.IsNullOrEmpty(ext.Data.Key))
                    {
                        try
                        {
                            Skill_Extended freshExt = Skill_Extended.DataToExtended(ext.Data);
                            if (freshExt != null)
                            {
                                if (ext.BattleExtended)
                                {
                                    dst.ExtendedAdd_Battle(freshExt);
                                }
                                else
                                {
                                    dst.ExtendedAdd(freshExt);
                                }
                            }
                        }
                        catch (Exception ex2)
                        {
                            Debug.LogWarning("[Morichika] Fresh DataToExtended fallback failed for "
                                + ext.Data.Key + ": " + ex2);
                        }
                    }
                }
            }
        }
    }
}