using ChronoArkMod;
using ChronoArkMod.ModData;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using DarkTonic.MasterAudio;
using GameDataEditor;
using HarmonyLib;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
namespace HiHouClab
{
    public class HiHouClab_Plugin: ChronoArkPlugin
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

    // 莲子被动：暴击率转化为暴击伤害。
    // 必须挂在 GetStatUpdate 之后。get_stat 每次读取都会走一遍，补丁若改返回值，选人界面会拿到空的 Stat。
    [HarmonyPatch(typeof(Character))]
    class Character_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch("GetStatUpdate")]
        public static void GetStatUpdate_Postfix(Character __instance)
        {
            if (__instance == null || __instance.KeyData != "UsamiRenko")
            {
                return;
            }

            Stat stat = __instance.G_get_stat;
            if (stat == null || stat.cri <= 0f)
            {
                return;
            }

            stat.PlusCriDmg += stat.cri;
        }
    }

    //复制体：不再进行SkillSelect
    [HarmonyPatch(typeof(BattleEnemy))]
    class BattleEnemy_Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch("NewTurn")]
        public static bool NewTurnPrefix(BattleEnemy __instance)
        {
            if (__instance.BuffFind("B_Renko_Rare_2_0"))
            {
                return false;
            }

            return true;
        }
    }
}