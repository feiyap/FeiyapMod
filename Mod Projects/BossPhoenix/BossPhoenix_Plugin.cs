using System;
using System.Collections.Generic;
using ChronoArkMod;
using ChronoArkMod.ModData.Settings;
using ChronoArkMod.Plugin;
using Dialogical;
using GameDataEditor;
using HarmonyLib;
using UnityEngine;

namespace BossPhoenix
{
    [PluginConfig("BossPhoenix", "BossPhoenix", "1.0.0")]
    public class BossPhoenix_Plugin : ChronoArkPlugin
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

        public override void OnModSettingUpdate()
        {
            base.OnModSettingUpdate();
            PhoenixSkillUtil.InvalidateCatalog();
        }
    }

    [HarmonyPatch(typeof(FieldEventSelect))]
    [HarmonyPatch("FieldEventSelectOpen")]
    public static class EventPlugin
    {
        [HarmonyPrefix]
        public static void FieldEventSelectOpen_patch(FieldEventSelect __instance, ref List<string> EventList)
        {
            bool alreadyChosen = false;
            bool alreadyListed = false;
            for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
            {
                if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == ModItemKeys.RandomEvent_RE_BossPhoenix)
                {
                    alreadyChosen = true;
                }
            }
            foreach (string str in EventList)
            {
                if (str == ModItemKeys.RandomEvent_RE_BossPhoenix)
                {
                    alreadyListed = true;
                }
            }

            ChronoArkMod.ModData.ModInfo info = ModManager.getModInfo("BossPhoenix");
            if (info == null)
            {
                return;
            }

            bool forceEvent = info.GetSetting<ToggleSetting>("BossPhoenix_Event").Value;
            if (PlayData.TSavedata.StageNum == 2 && forceEvent && !alreadyChosen && !alreadyListed && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo)
            {
                EventList.Insert(0, ModItemKeys.RandomEvent_RE_BossPhoenix);
            }
        }
    }

    [HarmonyPatch(typeof(BattleChar))]
    [HarmonyPatch("HPToZero")]
    public static class HPToZero_Plugin
    {
        [HarmonyPrefix]
        public static bool HPToZero_Prefix(BattleChar __instance)
        {
            if (__instance == null || __instance.Info == null || __instance.Info.KeyData != ModItemKeys.Enemy_Boss_Phoenix)
            {
                return true;
            }

            B_BossPhoenix_P passive = B_BossPhoenix_P.Get(__instance);
            if (passive == null || passive.Soothed)
            {
                return true;
            }

            __instance.IsDead = false;
            passive.SurviveAtOne();
            return false;
        }
    }

    /// <summary>
    /// 城镇凤凰：猜谜游戏=猜卡，猜图游戏=猜图，离开=原版对话。
    /// </summary>
    [HarmonyPatch(typeof(ArkCode))]
    [HarmonyPatch("Start")]
    public static class PhoenixTownArk_Plugin
    {
        [HarmonyPostfix]
        public static void Start_Postfix(ArkCode __instance)
        {
            PhoenixTownRiddle.BindFromArk(__instance);
        }
    }

    [HarmonyPatch(typeof(Dialogue))]
    [HarmonyPatch("Activate")]
    public static class PhoenixTownDialogue_Plugin
    {
        [HarmonyPrefix]
        public static bool Activate_Prefix(Dialogue __instance)
        {
            return PhoenixTownRiddle.HandleActivate(__instance);
        }
    }

    [HarmonyPatch(typeof(Dialogue))]
    [HarmonyPatch("CallOption")]
    public static class PhoenixTownOption_Plugin
    {
        [HarmonyPrefix]
        public static bool CallOption_Prefix(Dialogue __instance, ConversationOption option)
        {
            return PhoenixTownRiddle.HandleOption(__instance, option);
        }
    }

    [HarmonyPatch(typeof(Dialogue))]
    [HarmonyPatch("set_conversationIsOver")]
    public static class PhoenixTownOver_Plugin
    {
        [HarmonyPostfix]
        public static void SetOver_Postfix(Dialogue __instance, bool value)
        {
            PhoenixTownRiddle.HandleConversationOver(__instance, value);
        }
    }

    public static class PhoenixTownRiddle
    {
        private static Dialogue bound;
        private static DialogueTree originalTree;
        private static DialogueTree inviteTree;
        private static bool playingInvite;
        private static bool passthroughOriginal;
        private static int inviteChoice = -1;
        private static bool handlingOver;

        public static void BindFromArk(ArkCode ark)
        {
            bound = null;
            originalTree = null;
            inviteTree = null;
            playingInvite = false;
            passthroughOriginal = false;
            if (ark == null || ark.UnlockMainNPCList == null)
            {
                return;
            }

            GameObject npc = null;
            for (int i = 0; i < ark.UnlockMainNPCList.Count; i++)
            {
                GameObject go = ark.UnlockMainNPCList[i];
                if (go != null && string.Equals(go.name, "Phoenix", StringComparison.OrdinalIgnoreCase))
                {
                    npc = go;
                    break;
                }
            }
            if (npc == null && ark.UnlockMainNPCList.Count > 0)
            {
                npc = ark.UnlockMainNPCList[0];
            }
            if (npc == null)
            {
                return;
            }

            bound = npc.GetComponent<Dialogue>();
            if (bound == null)
            {
                bound = npc.GetComponentInChildren<Dialogue>(true);
            }
            if (bound != null)
            {
                originalTree = bound.tree;
            }
        }

        public static bool HandleActivate(Dialogue dialogue)
        {
            if (dialogue == null || dialogue != bound)
            {
                return true;
            }
            if (passthroughOriginal)
            {
                return true;
            }
            if (playingInvite)
            {
                return true;
            }
            if (PhoenixSkillUtil.AnyRiddleOpen)
            {
                return false;
            }

            if (inviteTree == null)
            {
                inviteTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(Dia_City.DialogueTreePath_Phoenix_Ark, 0);
            }
            if (originalTree == null)
            {
                originalTree = dialogue.tree;
            }
            if (inviteTree == null)
            {
                return true;
            }

            dialogue.tree = inviteTree;
            playingInvite = true;
            inviteChoice = -1;
            return true;
        }

        public static bool HandleOption(Dialogue dialogue, ConversationOption option)
        {
            if (!playingInvite || dialogue == null || dialogue != bound || option == null)
            {
                return true;
            }

            inviteChoice = ParseInviteChoice(option);
            AccessTools.Property(typeof(Dialogue), "conversationIsOver").SetValue(dialogue, true, null);
            return false;
        }

        private static int ParseInviteChoice(ConversationOption option)
        {
            string text = option.optionText ?? "";
            if (ContainsAny(text, "猜图", "猜圖", "Picture", "그림", "絵当て"))
            {
                return 1;
            }
            if (ContainsAny(text, "离开", "離開", "Leave", "떠나", "離れ"))
            {
                return 2;
            }
            if (option.id == 1)
            {
                return 1;
            }
            if (option.id == 2)
            {
                return 2;
            }
            return 0;
        }

        private static bool ContainsAny(string text, params string[] parts)
        {
            if (string.IsNullOrEmpty(text) || parts == null)
            {
                return false;
            }
            for (int i = 0; i < parts.Length; i++)
            {
                if (!string.IsNullOrEmpty(parts[i]) && text.IndexOf(parts[i], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static void HandleConversationOver(Dialogue dialogue, bool value)
        {
            if (!value || !playingInvite || handlingOver || dialogue == null || dialogue != bound)
            {
                return;
            }

            handlingOver = true;
            playingInvite = false;
            if (originalTree != null)
            {
                dialogue.tree = originalTree;
            }

            int choice = inviteChoice;
            inviteChoice = -1;
            handlingOver = false;

            if (choice == 0)
            {
                RiddleUI.OpenCasual();
                return;
            }
            if (choice == 1)
            {
                PictureRiddleUI.OpenCasual();
                return;
            }

            passthroughOriginal = true;
            try
            {
                dialogue.Activate();
            }
            finally
            {
                passthroughOriginal = false;
            }
        }
    }
}
