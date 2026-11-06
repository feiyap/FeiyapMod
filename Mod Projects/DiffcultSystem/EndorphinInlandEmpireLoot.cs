using System;
using System.Collections.Generic;
using HarmonyLib;

namespace DiffcultSystem
{
    /// <summary>
    /// 内陆帝国：战斗结束额外 4 个随机战利品（非 4 份 RewardKey 整包）。
    /// 每次独立抽取 1 件物品，共追加 itemCount 件。
    /// </summary>
    public static class EndorphinInlandEmpireLoot
    {
        internal static string SeedSuffix;

        public static void AddExtraBattleRewards(int itemCount = 4)
        {
            if (BattleSystem.instance == null || string.IsNullOrEmpty(PlayData.BattleReward) || itemCount <= 0)
            {
                return;
            }

            try
            {
                for (int i = 0; i < itemCount; i++)
                {
                    SeedSuffix = "_EndorphinInlandEmpire_" + i;
                    List<ItemBase> rolled = InventoryManager.RewardKey(PlayData.BattleReward, false);
                    if (rolled == null || rolled.Count == 0)
                    {
                        continue;
                    }

                    ItemBase item = rolled.Random(BattleRandom.PassiveItem);
                    if (item != null)
                    {
                        BattleSystem.instance.Reward.Add(item);
                    }
                }
            }
            finally
            {
                SeedSuffix = null;
            }
        }
    }

    [HarmonyPatch(typeof(RandomManager))]
    public static class RandomManager_InlandEmpireSeed_Patch
    {
        [HarmonyPrefix]
        [HarmonyPatch("RandomInt", new Type[] { typeof(string), typeof(int), typeof(int) })]
        static void RandomInt_SeedPrefix(ref string RandomKey)
        {
            if (EndorphinInlandEmpireLoot.SeedSuffix != null)
            {
                RandomKey += EndorphinInlandEmpireLoot.SeedSuffix;
            }
        }
    }
}
