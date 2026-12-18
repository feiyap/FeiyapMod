using System.Collections.Generic;
using ChronoArkATBCoop.Core;
using GameDataEditor;
using HarmonyLib;
using UnityEngine;

namespace ChronoArkATBCoop.Patches
{
    /// <summary>
    /// 固定 4 人满编开局（无论 1~4 人联机）与满编营火补偿奖励补丁
    /// </summary>
    public static class PartyStartPatches
    {
        private static readonly HashSet<string> _grantedCampBonusKeys = new HashSet<string>();

        /// <summary>
        /// 新局选角时将默认 2 人选角强制改为 4 人满编开局（原版 StartPartySelect 已原生支持 SelectNum == 4）
        /// </summary>
        [HarmonyPatch(typeof(StartPartySelect), nameof(StartPartySelect.Init))]
        public static class StartPartySelectInitPatch
        {
            [HarmonyPrefix]
            public static void Prefix(ref int select, int locked, Camp CampEvent)
            {
                if (CampEvent == null && locked == 0 && select == 2)
                {
                    select = 4;
                    Debug.Log("[ChronoArkATBCoop] 已启用固定 4 人满编开局模式 (select = 4)。");
                }
            }
        }

        /// <summary>
        /// 当已满 4 人进入 Stage 1 / Stage 3 营火时，原版隐藏招募按钮；
        /// 自动补偿发放 1 本自选角色技能书 + 2 灵魂石进公共背包，保持中后期成长节奏
        /// </summary>
        [HarmonyPatch(typeof(CampUI), nameof(CampUI.Init))]
        public static class CampUIFullPartyBonusPatch
        {
            [HarmonyPostfix]
            public static void Postfix()
            {
                if (PlayData.TSavedata == null || PlayData.TSavedata.Party == null)
                {
                    return;
                }
                if (PlayData.TSavedata.Party.Count < 4)
                {
                    return;
                }

                int stageNum = PlayData.TSavedata.StageNum;
                if (stageNum != 1 && stageNum != 3)
                {
                    return;
                }

                // 联机时仅由房主触发一次资源发放，防止客机重复发放（后续通过同步广播一致）
                if (PartyOwnershipManager.Instance.IsCoopSession && !PartyOwnershipManager.Instance.IsLocalHost)
                {
                    return;
                }

                int seed = PlayData.TSavedata.randomSave != null ? PlayData.TSavedata.randomSave._seed : 0;
                string key = $"{seed}_{stageNum}";
                if (_grantedCampBonusKeys.Contains(key))
                {
                    return;
                }
                _grantedCampBonusKeys.Add(key);

                if (PartyInventory.InvenM != null)
                {
                    ItemBase skillBook = ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 1);
                    if (skillBook != null)
                    {
                        PartyInventory.InvenM.AddNewItem(skillBook);
                    }
                    PlayData.Soul += 2;
                    Debug.Log($"[ChronoArkATBCoop] 第 {stageNum} 关满编营火补偿：已发放 1 本角色技能书与 2 灵魂石至公共背包。");
                }
            }
        }
    }
}
