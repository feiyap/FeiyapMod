using System;
using System.Collections;
using System.Reflection;
using ChronoArkMod.Plugin;
using Dialogical;
using HarmonyLib;
using UnityEngine;

namespace BossRush
{
    [PluginConfig("BossRush", "BossRush", "1.0.0")]
    public class BossRush_Plugin : ChronoArkPlugin
    {
        Harmony harmony;

        public override void Initialize()
        {
            this.harmony = new Harmony(base.GetGuid());
            this.harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public override void Dispose()
        {
            if (this.harmony != null)
            {
                this.harmony.UnpatchSelf();
            }
        }
    }

    /// <summary>
    /// 记住城镇里钢铁之心的对话，点开时改为打开挑战界面。
    /// </summary>
    public static class BossRushTown
    {
        public static Dialogue Bound;

        public static void Bind(ArkCode ark)
        {
            Bound = null;
            if (ark == null)
            {
                return;
            }
            Dialogue named = null;
            Dialogue byTree = null;
            Dialogue[] dialogues = ark.GetComponentsInChildren<Dialogue>(true);
            for (int i = 0; i < dialogues.Length; i++)
            {
                Consider(dialogues[i], ref named, ref byTree);
            }
            if (named == null && byTree == null && ark.UnlockMainNPCList != null)
            {
                for (int i = 0; i < ark.UnlockMainNPCList.Count; i++)
                {
                    GameObject npc = ark.UnlockMainNPCList[i];
                    if (npc == null)
                    {
                        continue;
                    }
                    Dialogue dialogue = npc.GetComponent<Dialogue>();
                    if (dialogue == null)
                    {
                        dialogue = npc.GetComponentInChildren<Dialogue>(true);
                    }
                    Consider(dialogue, ref named, ref byTree);
                }
            }
            if (named == null && byTree == null)
            {
                Dialogue[] all = UnityEngine.Object.FindObjectsOfType<Dialogue>();
                for (int i = 0; i < all.Length; i++)
                {
                    Consider(all[i], ref named, ref byTree);
                }
            }
            Bound = named != null ? named : byTree;
            if (Bound == null)
            {
                Debug.LogWarning("[BossRush] 没有找到钢铁之心的城镇对话。");
            }
            else
            {
                Debug.Log("[BossRush] 已绑定钢铁之心: " + Bound.gameObject.name);
            }
        }

        static void Consider(Dialogue dialogue, ref Dialogue named, ref Dialogue byTree)
        {
            if (dialogue == null || named != null)
            {
                return;
            }
            string objectName = dialogue.gameObject.name;
            string parentName = dialogue.transform.parent != null ? dialogue.transform.parent.name : "";
            string treeName = dialogue.tree != null ? dialogue.tree.name : "";
            bool nameHit = objectName == "Prime" || objectName == "IronHeart" || parentName == "Prime" || parentName == "IronHeart";
            bool treeHit = treeName.IndexOf("IronHeart", StringComparison.OrdinalIgnoreCase) >= 0
                || treeName.IndexOf("Ark_Iron", StringComparison.OrdinalIgnoreCase) >= 0;
            if (nameHit)
            {
                named = dialogue;
            }
            else if (treeHit && byTree == null)
            {
                byTree = dialogue;
            }
        }
    }

    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.ClearUnlock))]
    public static class BossRushClearPatch
    {
        static bool skip;

        public static bool Prefix()
        {
            if (BossRushLaunch.Active)
            {
                skip = true;
                return false;
            }
            skip = false;
            BossRushRecordStore.MarkBefore();
            return true;
        }

        public static void Postfix()
        {
            if (skip || BossRushLaunch.Active)
            {
                return;
            }
            BossRushRecordStore.CaptureIfNew();
        }
    }

    [HarmonyPatch(typeof(ArkCode), "Start")]
    public static class BossRushArkPatch
    {
        public static void Postfix(ArkCode __instance)
        {
            BossRushTown.Bind(__instance);
        }
    }

    [HarmonyPatch(typeof(Dialogue), "Activate")]
    public static class BossRushDialoguePatch
    {
        public static bool Prefix(Dialogue __instance)
        {
            if (BossRushTown.Bound == null || __instance != BossRushTown.Bound)
            {
                return true;
            }
            if (!BossRushLaunch.Active)
            {
                BossRushUi.Open();
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(UIManager), "PauseWindowOpenCheck")]
    public static class BossRushPausePatch
    {
        public static bool Prefix(ref bool __result)
        {
            if (BossRushUi.IsOpen || BossRushUi.BlockPauseFrame == Time.frameCount)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(FieldSystem), nameof(FieldSystem.BattleEnd))]
    public static class BossRushBattleEndPatch
    {
        public static bool Prefix(ref IEnumerator __result)
        {
            if (!BossRushLaunch.Active)
            {
                return true;
            }
            __result = BossRushLaunch.ReturnHome();
            return false;
        }
    }
}
