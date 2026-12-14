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
                    + "\n<color=#FFD700>" + ModLocalization.RecycleTooltipHeader + "</color>\n"
                    + recycleDesc;
            }
        }
    }
}