using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace YakumoYukari
{
    /// <summary>
    /// 任意技能扩展或 Buff 实现此接口即可监听【越界】与我方倒计时结算事件。
    /// </summary>
    public interface IYukariCrossObserver
    {
        void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari);
    }

    public interface IYukariCastResolveObserver
    {
        void OnAllyCastSkillResolved(CastingSkill resolvedSkill, BattleChar yukari);
    }

    /// <summary>
    /// 八云紫核心战斗机制管理器：
    /// - 维护【表界 / 里界（倒计时冻结 + 跨回合保留）】
    /// - 统一调度【越界】触发（方案 A 通用 Buff + A/B/C 天赋树节点 + 单卡专属越界）
    /// - 顶部倒计时栏「里」字紫色隙间视觉标记
    /// - 战斗胜利/推图发放境界点与锁敌倒计时 1 保护
    /// </summary>
    public static class BoundaryManager
    {
        private class SavedInnerEntry
        {
            public CastingSkill Cast;
            public int RemainingSpeed;
        }

        private static readonly HashSet<CastingSkill> InnerRefs = new HashSet<CastingSkill>();
        private static readonly HashSet<int> InnerSeeds = new HashSet<int>();
        private static readonly Dictionary<int, int> TurnCrossCount = new Dictionary<int, int>();
        private static readonly Dictionary<int, int> TotalCrossCount = new Dictionary<int, int>();
        private static readonly Dictionary<int, int> InnerStayTurns = new Dictionary<int, int>();
        private static readonly HashSet<int> B8BoostedSeeds = new HashSet<int>();
        private static readonly List<SavedInnerEntry> TurnEndSavedInner = new List<SavedInnerEntry>();

        public static int LastTurnActionNum;
        public static int TurnFixedUses;
        public static bool TurnA3Ready;
        public static bool TurnA3Consumed;
        public static bool TurnA7Used;
        public static bool TurnA4DrawUsed;
        public static int TurnLanHits;
        public static bool TurnLanGenChen;
        public static int PerpetualCounter;
        public static bool TurnPerpetualApUsed;
        public static int WardRotateIndex;
        public static bool BattleWinRewarded;
        public static bool IsInternalProjectile;

        public static void ResetBattle()
        {
            InnerRefs.Clear();
            InnerSeeds.Clear();
            TurnCrossCount.Clear();
            TotalCrossCount.Clear();
            InnerStayTurns.Clear();
            B8BoostedSeeds.Clear();
            TurnEndSavedInner.Clear();

            LastTurnActionNum = 0;
            TurnFixedUses = 0;
            TurnA3Ready = false;
            TurnA3Consumed = false;
            TurnA7Used = false;
            TurnA4DrawUsed = false;
            TurnLanHits = 0;
            TurnLanGenChen = false;
            PerpetualCounter = 0;
            TurnPerpetualApUsed = false;
            WardRotateIndex = 0;
            BattleWinRewarded = false;
            IsInternalProjectile = false;
        }

        public static void ResetTurn()
        {
            TurnCrossCount.Clear();
            LastTurnActionNum = 0;
            TurnFixedUses = 0;
            TurnA3Ready = false;
            TurnA3Consumed = false;
            TurnA7Used = false;
            TurnA4DrawUsed = false;
            TurnLanHits = 0;
            TurnLanGenChen = false;
            TurnPerpetualApUsed = false;
        }

        public static BattleChar GetYukari()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyList == null)
            {
                return null;
            }
            return BattleSystem.instance.AllyList.FirstOrDefault(a => a != null && !a.IsDead && a.Info != null && a.Info.KeyData == ModItemKeys.Character_YakumoYukari);
        }

        public static int GetMaxFixedUsesPerTurn()
        {
            return YukariTalentTree.Has("B2") ? 3 : 2;
        }

        public static int GetMaxCrossPerSkillPerTurn()
        {
            return YukariTalentTree.Has("B7") ? 3 : 2;
        }

        public static int GetMaxBoundaryStack()
        {
            return YukariTalentTree.Has("B1") ? 16 : 10;
        }

        public static int GetBoundaryStacks(BattleChar yukari = null)
        {
            yukari = yukari ?? GetYukari();
            if (yukari == null)
            {
                return 0;
            }
            Buff b = yukari.BuffReturn(ModItemKeys.Buff_B_YakumoYukari_Boundary, false);
            return b != null ? b.StackNum : 0;
        }

        public static int GetSkillSeed(CastingSkill cs)
        {
            if (cs == null || cs.skill == null || cs.skill.CharinfoSkilldata == null)
            {
                return 0;
            }
            return cs.skill.CharinfoSkilldata.Seed;
        }

        public static int GetSkillSeed(Skill skill)
        {
            if (skill == null || skill.CharinfoSkilldata == null)
            {
                return 0;
            }
            return skill.CharinfoSkilldata.Seed;
        }

        public static bool IsAllyCastSkill(CastingSkill cs)
        {
            return cs != null && cs.skill != null && cs.skill.Master != null && cs.skill.Master.Info != null && cs.skill.Master.Info.Ally;
        }

        public static bool IsInInner(CastingSkill cs)
        {
            if (!IsAllyCastSkill(cs))
            {
                return false;
            }
            if (InnerRefs.Contains(cs))
            {
                return true;
            }
            int seed = GetSkillSeed(cs);
            return seed != 0 && InnerSeeds.Contains(seed);
        }

        public static int GetInnerCount()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                return 0;
            }
            return BattleSystem.instance.CastSkills.Count(IsInInner);
        }

        public static int GetOtherAllyCastCount(Skill selfSkill)
        {
            if (BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                return 0;
            }
            int selfSeed = GetSkillSeed(selfSkill);
            int count = 0;
            foreach (CastingSkill cs in BattleSystem.instance.CastSkills)
            {
                if (IsAllyCastSkill(cs) && cs.skill != selfSkill && (selfSeed == 0 || GetSkillSeed(cs) != selfSeed))
                {
                    count++;
                }
            }
            return count;
        }

        public static int GetTotalCrossCount(Skill skill)
        {
            int seed = GetSkillSeed(skill);
            int val;
            if (seed != 0 && TotalCrossCount.TryGetValue(seed, out val))
            {
                return val;
            }
            return 0;
        }

        public static int GetInnerStayBonusPercent(Skill skill)
        {
            if (!YukariTalentTree.Has("A2"))
            {
                return 0;
            }
            int seed = GetSkillSeed(skill);
            int turns;
            if (seed != 0 && InnerStayTurns.TryGetValue(seed, out turns))
            {
                return Math.Min(3, turns) * 15;
            }
            return 0;
        }

        public static bool ConsumeB8Boost(Skill skill)
        {
            int seed = GetSkillSeed(skill);
            return seed != 0 && B8BoostedSeeds.Remove(seed);
        }

        public static bool HasB8Boost(Skill skill)
        {
            int seed = GetSkillSeed(skill);
            return seed != 0 && B8BoostedSeeds.Contains(seed);
        }

        /// <summary>
        /// 获取当前处于倒计时栏中的全部我方技能。
        /// </summary>
        public static List<CastingSkill> GetAllAllyCastSkills()
        {
            List<CastingSkill> result = new List<CastingSkill>();
            if (BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                return result;
            }
            foreach (CastingSkill cs in BattleSystem.instance.CastSkills)
            {
                if (IsAllyCastSkill(cs))
                {
                    result.Add(cs);
                }
            }
            return result;
        }

        /// <summary>
        /// 按 Seed 在当前倒计时栏中查找对应的我方 CastingSkill。
        /// </summary>
        public static CastingSkill FindAllyCastBySkill(Skill selectedSkill)
        {
            if (selectedSkill == null || BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                return null;
            }
            int seed = GetSkillSeed(selectedSkill);
            foreach (CastingSkill cs in BattleSystem.instance.CastSkills)
            {
                if (!IsAllyCastSkill(cs))
                {
                    continue;
                }
                if (cs.skill == selectedSkill || (seed != 0 && GetSkillSeed(cs) == seed))
                {
                    return cs;
                }
            }
            return null;
        }

        /// <summary>
        /// 反转目标我方倒计时技能的表/里界状态并触发【越界】。
        /// </summary>
        public static bool ToggleInner(CastingSkill cs, BattleChar actor = null)
        {
            if (!IsAllyCastSkill(cs))
            {
                return false;
            }
            return SetInner(cs, !IsInInner(cs), actor);
        }

        /// <summary>
        /// 精确将我方倒计时技能放入或拿出【里界】。敌方技能永远不可进入里界。
        /// </summary>
        public static bool SetInner(CastingSkill cs, bool toInner, BattleChar actor = null)
        {
            if (!IsAllyCastSkill(cs))
            {
                return false;
            }
            bool current = IsInInner(cs);
            if (current == toInner)
            {
                return false;
            }
            int seed = GetSkillSeed(cs);
            if (toInner)
            {
                InnerRefs.Add(cs);
                if (seed != 0)
                {
                    InnerSeeds.Add(seed);
                }
            }
            else
            {
                InnerRefs.Remove(cs);
                if (seed != 0)
                {
                    InnerSeeds.Remove(seed);
                }
            }

            UpdateCastButtonVisual(cs);
            TriggerCrossBoundary(cs, toInner, actor ?? GetYukari());
            return true;
        }

        /// <summary>
        /// 调整倒计时技能的剩余倒计时；若降至 0 及以下则立刻安全释放。
        /// </summary>
        public static void ModifyCastCountdown(CastingSkill cs, int delta, bool triggerImmediateIfZero = true)
        {
            if (cs == null || BattleSystem.instance == null)
            {
                return;
            }
            if (cs.CastButton != null)
            {
                cs.CastButton.CountingLeft += delta;
            }
            else
            {
                cs._CastSpeed += delta;
            }
            if (triggerImmediateIfZero && cs.CastSpeed <= 0 && BattleSystem.instance.CastSkills.Contains(cs))
            {
                ForceReleaseCastSkill(cs);
            }
        }

        /// <summary>
        /// 将指定倒计时技能立即从倒计时栏安全结算释放。
        /// </summary>
        public static void ForceReleaseCastSkill(CastingSkill cs)
        {
            if (cs == null || BattleSystem.instance == null)
            {
                return;
            }
            BattleSystem.instance.CastSkills.Remove(cs);
            BattleSystem.instance.SaveSkill.Remove(cs);
            ClearCastTracking(cs);
            BattleSystem.DelayInput(CoForceRelease(cs));
        }

        private static IEnumerator CoForceRelease(CastingSkill cs)
        {
            if (cs == null || BattleSystem.instance == null)
            {
                yield break;
            }
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyCastingSkillUse(cs, false));
        }

        /// <summary>
        /// 清理已离开倒计时栏的技能状态记录。
        /// </summary>
        public static void ClearCastTracking(CastingSkill cs)
        {
            if (cs == null)
            {
                return;
            }
            InnerRefs.Remove(cs);
            int seed = GetSkillSeed(cs);
            if (seed != 0)
            {
                InnerSeeds.Remove(seed);
                InnerStayTurns.Remove(seed);
            }
            UpdateCastButtonVisual(cs);
        }

        /// <summary>
        /// 触发一次统一的【越界】结算（不区分里→表或表→里，仅限我方倒计时技能）。
        /// </summary>
        private static void TriggerCrossBoundary(CastingSkill cs, bool enteredInner, BattleChar yukari)
        {
            if (yukari == null || yukari.IsDead || BattleSystem.instance == null)
            {
                return;
            }
            int seed = GetSkillSeed(cs);
            int curTurnCount = 0;
            if (seed != 0)
            {
                TurnCrossCount.TryGetValue(seed, out curTurnCount);
                if (curTurnCount >= GetMaxCrossPerSkillPerTurn())
                {
                    return;
                }
                TurnCrossCount[seed] = curTurnCount + 1;
                int total = 0;
                TotalCrossCount.TryGetValue(seed, out total);
                TotalCrossCount[seed] = total + 1;
            }

            // 1. 统一基础收益（方案 A）：八云紫获得 1 层「境界」
            AddBoundaryStack(yukari, 1);

            // 2. A 支线响应
            if (YukariTalentTree.Has("A3") && !TurnA3Consumed)
            {
                TurnA3Ready = true;
            }
            if (enteredInner && YukariTalentTree.Has("A6"))
            {
                ModifyCastCountdown(cs, 1, false);
            }
            if (!enteredInner && YukariTalentTree.Has("A7") && !TurnA7Used)
            {
                TurnA7Used = true;
                BattleEnemy highest = BattleSystem.instance.EnemyList
                    .Where(e => e != null && !e.IsDead)
                    .OrderByDescending(e => e.HP)
                    .FirstOrDefault();
                if (highest != null)
                {
                    LockEnemyActionAtOne(highest, yukari);
                }
            }

            // 3. B 支线响应
            if (YukariTalentTree.Has("B6"))
            {
                FireRandomGapShot(yukari, 55);
            }
            if (!enteredInner && YukariTalentTree.Has("B8") && cs.skill != null && cs.skill.Master == yukari && cs.skill.IsDamage)
            {
                if (seed != 0)
                {
                    B8BoostedSeeds.Add(seed);
                }
                ModifyCastCountdown(cs, -1, true);
            }

            // 4. C 支线响应
            if (YukariTalentTree.Has("C2"))
            {
                yukari.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Taunt, yukari, false, 0, false, -1, false);
                AddBarrier(yukari, yukari, Mathf.Max(2, Mathf.RoundToInt(yukari.GetStat.reg * 0.45f)));
            }
            if (YukariTalentTree.Has("C3"))
            {
                GrantRotatingWardToAllAllies(yukari);
            }

            // 5. 通知越界技能自身、全在栏技能以及所有友方 Buff 上的越界观察者
            NotifyCrossObservers(cs, enteredInner, yukari);

            // 6. 稀有技「第一类永动机」计数
            TickPerpetualEngine(yukari);
        }

        private static void NotifyCrossObservers(CastingSkill cs, bool enteredInner, BattleChar yukari)
        {
            HashSet<object> notified = new HashSet<object>();

            // 先通知越界技能自身
            if (cs != null && cs.skill != null && cs.skill.AllExtendeds != null)
            {
                foreach (Skill_Extended ex in cs.skill.AllExtendeds.ToList())
                {
                    if (ex is IYukariCrossObserver obs && notified.Add(obs))
                    {
                        obs.OnBoundaryCross(cs, enteredInner, yukari);
                    }
                }
            }

            // 再通知当前所有在倒计时栏的技能（如八云蓝、橙、废弃车站、生与死的境界等）
            if (BattleSystem.instance != null && BattleSystem.instance.CastSkills != null)
            {
                foreach (CastingSkill other in BattleSystem.instance.CastSkills.ToList())
                {
                    if (other == null || other.skill == null || other.skill.AllExtendeds == null)
                    {
                        continue;
                    }
                    foreach (Skill_Extended ex in other.skill.AllExtendeds.ToList())
                    {
                        if (ex is IYukariCrossObserver obs && notified.Add(obs))
                        {
                            obs.OnBoundaryCross(cs, enteredInner, yukari);
                        }
                    }
                }
            }

            // 通知所有友军身上的 Buff 观察者
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList.ToList())
                {
                    if (ally == null || ally.IsDead || ally.Buffs == null)
                    {
                        continue;
                    }
                    foreach (Buff buff in ally.Buffs.ToList())
                    {
                        if (buff is IYukariCrossObserver obs && notified.Add(obs))
                        {
                            obs.OnBoundaryCross(cs, enteredInner, yukari);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 任意我方倒计时技能结算完成时调用（驱动 A8 表界推进、八云蓝追击与第一类永动机）。
        /// </summary>
        public static void OnAllyCastResolved(CastingSkill resolvedSkill)
        {
            BattleChar yukari = GetYukari();
            if (yukari == null || yukari.IsDead || !IsAllyCastSkill(resolvedSkill))
            {
                return;
            }
            ClearCastTracking(resolvedSkill);

            // A8：任意我方倒计时技能结算时，使倒计时栏中另 1 个表界技能倒计时 -1
            if (YukariTalentTree.Has("A8"))
            {
                CastingSkill otherOuter = BattleSystem.instance.CastSkills
                    .FirstOrDefault(c => c != null && c != resolvedSkill && IsAllyCastSkill(c) && !IsInInner(c));
                if (otherOuter != null)
                {
                    ModifyCastCountdown(otherOuter, -1, true);
                }
            }

            // 通知所有在栏技能观察者（例如式神「八云蓝」）
            if (BattleSystem.instance != null && BattleSystem.instance.CastSkills != null)
            {
                foreach (CastingSkill cs in BattleSystem.instance.CastSkills.ToList())
                {
                    if (cs == null || cs == resolvedSkill || cs.skill == null || cs.skill.AllExtendeds == null)
                    {
                        continue;
                    }
                    foreach (Skill_Extended ex in cs.skill.AllExtendeds.ToList())
                    {
                        if (ex is IYukariCastResolveObserver obs)
                        {
                            obs.OnAllyCastSkillResolved(resolvedSkill, yukari);
                        }
                    }
                }
            }

            // 永动机计数
            TickPerpetualEngine(yukari);
        }

        public static void TickPerpetualEngine(BattleChar yukari)
        {
            if (yukari == null || yukari.IsDead || !yukari.BuffFind(ModItemKeys.Buff_B_YakumoYukari_Perpetual, false))
            {
                return;
            }
            PerpetualCounter++;
            if (PerpetualCounter >= 2)
            {
                PerpetualCounter = 0;
                FireRandomGapShot(yukari, 80);
                AddBoundaryStack(yukari, 1);
                if (!TurnPerpetualApUsed && BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
                {
                    TurnPerpetualApUsed = true;
                    BattleSystem.instance.AllyTeam.AP += 1;
                }
            }
        }

        public static void AddBoundaryStack(BattleChar yukari, int stacks)
        {
            if (yukari == null || yukari.IsDead || stacks <= 0)
            {
                return;
            }
            int cap = GetMaxBoundaryStack();
            int cur = GetBoundaryStacks(yukari);
            int toAdd = Math.Min(stacks, Math.Max(0, cap - cur));
            for (int i = 0; i < toAdd; i++)
            {
                yukari.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Boundary, yukari, false, 0, false, -1, false);
            }
        }

        public static void AddBarrier(BattleChar target, BattleChar user, int amount)
        {
            if (target == null || target.IsDead || amount <= 0)
            {
                return;
            }
            Buff b = target.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Barrier, user ?? target, false, 0, false, -1, false);
            if (b != null)
            {
                b.BarrierHP += amount;
            }
        }

        public static void GrantRotatingWardToAllAllies(BattleChar yukari)
        {
            string[] wards =
            {
                ModItemKeys.Buff_B_YakumoYukari_Ward_Surface,
                ModItemKeys.Buff_B_YakumoYukari_Ward_Inner,
                ModItemKeys.Buff_B_YakumoYukari_Ward_Gap
            };
            string key = wards[WardRotateIndex % wards.Length];
            WardRotateIndex++;
            if (BattleSystem.instance == null || BattleSystem.instance.AllyList == null)
            {
                return;
            }
            foreach (BattleChar ally in BattleSystem.instance.AllyList)
            {
                if (ally != null && !ally.IsDead)
                {
                    ally.BuffAdd(key, yukari, false, 0, false, -1, false);
                }
            }
        }

        /// <summary>
        /// 为目标友军赋予至多 count 个尚未持有的独立结界增益（完美契合博丽灵梦的多增益种类机制）。
        /// </summary>
        public static void GrantMissingWards(BattleChar target, BattleChar yukari, int count, bool preferHighTier = false)
        {
            if (target == null || target.IsDead || count <= 0)
            {
                return;
            }
            string[] pool = preferHighTier
                ? new[]
                {
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Dream,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Spirit,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Surface,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Inner,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Gap
                }
                : new[]
                {
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Surface,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Inner,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Gap,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Dream,
                    ModItemKeys.Buff_B_YakumoYukari_Ward_Spirit
                };

            int added = 0;
            foreach (string key in pool)
            {
                if (!target.BuffFind(key, false))
                {
                    target.BuffAdd(key, yukari, false, 0, false, -1, false);
                    added++;
                    if (added >= count)
                    {
                        return;
                    }
                }
            }
            // 若全部已持有，则刷新持续时间
            for (int i = 0; i < count - added && i < pool.Length; i++)
            {
                target.BuffAdd(pool[i], yukari, false, 0, false, -1, false);
            }
        }

        /// <summary>
        /// 使目标友军身上所有正面增益持续时间延长 1 回合（C4 强化）。
        /// </summary>
        public static void ExtendAllPositiveBuffs(BattleChar target, int plusTurn)
        {
            if (target == null || target.IsDead || target.Buffs == null || plusTurn <= 0)
            {
                return;
            }
            foreach (Buff b in target.Buffs)
            {
                if (b == null || b.BuffData == null || b.BuffData.Debuff || b.BuffData.Hide)
                {
                    continue;
                }
                if (b.StackInfo == null)
                {
                    continue;
                }
                foreach (StackBuff sb in b.StackInfo)
                {
                    if (sb.RemainTime > 0)
                    {
                        sb.RemainTime += plusTurn;
                    }
                }
            }
        }

        /// <summary>
        /// 按弱化 / 痛苦 / 干扰顺序为目标敌人补齐尚未持有的减益类型（供 C5 / C7 支援博丽灵梦）。
        /// </summary>
        public static void ApplyMissingDebuffTriad(BattleChar enemy, BattleChar yukari, bool applyAllThree)
        {
            if (enemy == null || enemy.IsDead)
            {
                return;
            }
            if (applyAllThree)
            {
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Weak, yukari, false, 0, false, -1, false);
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Pain, yukari, false, 0, false, -1, false);
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_CC, yukari, false, 0, false, -1, false);
                return;
            }
            bool hasWeak = enemy.Buffs.Any(b => b != null && b.BuffData != null && b.BuffData.Debuff && b.BuffData.BuffTag != null && b.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff);
            bool hasPain = enemy.Buffs.Any(b => b != null && b.BuffData != null && b.BuffData.Debuff && b.BuffData.BuffTag != null && b.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT);
            bool hasCC = enemy.Buffs.Any(b => b != null && b.BuffData != null && b.BuffData.Debuff && b.BuffData.BuffTag != null && b.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl);

            if (!hasWeak)
            {
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Weak, yukari, false, 0, false, -1, false);
            }
            else if (!hasPain)
            {
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Pain, yukari, false, 0, false, -1, false);
            }
            else if (!hasCC)
            {
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_CC, yukari, false, 0, false, -1, false);
            }
            else
            {
                enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Weak, yukari, false, 0, false, -1, false);
            }
        }

        /// <summary>
        /// 将敌人的最靠前行动倒计时锁定为 1（本回合不会因行动推进而归 0 出手），完美服务宇佐见莲子必暴。
        /// </summary>
        public static void LockEnemyActionAtOne(BattleChar target, BattleChar yukari)
        {
            BattleEnemy enemy = target as BattleEnemy;
            if (enemy == null || enemy.IsDead || BattleSystem.instance == null)
            {
                return;
            }
            enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Lock1, yukari, false, 0, false, -1, false);
            EnforceEnemyLockOne(enemy);
        }

        public static void EnforceEnemyLockOne(BattleEnemy enemy)
        {
            if (enemy == null || enemy.IsDead || BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            if (enemy.SkillQueue != null && enemy.SkillQueue.Count > 0 && enemy.SkillQueue[0] != null)
            {
                int targetSpeed = BattleSystem.instance.AllyTeam.TurnActionNum + 1;
                enemy.SkillQueue[0]._CastSpeed = targetSpeed;
                if (enemy.SkillQueue[0].CastButton != null)
                {
                    enemy.SkillQueue[0].CastButton.CountingLeft = targetSpeed;
                }
            }
        }

        public static void DelayEnemyActions(BattleChar target, int plusCount)
        {
            BattleEnemy enemy = target as BattleEnemy;
            if (enemy == null || enemy.IsDead || enemy.SkillQueue == null)
            {
                return;
            }
            foreach (CastingSkill cs in enemy.SkillQueue)
            {
                if (cs == null)
                {
                    continue;
                }
                cs._CastSpeed += plusCount;
                if (cs.CastButton != null)
                {
                    cs.CastButton.CountingLeft += plusCount;
                }
            }
        }

        /// <summary>
        /// 发射 1 枚无视嘲讽的随机单体隙间弹幕（指定攻击力百分比）。
        /// </summary>
        public static void FireRandomGapShot(BattleChar yukari, int atkPercent, BattleChar forcedTarget = null)
        {
            if (yukari == null || yukari.IsDead || BattleSystem.instance == null)
            {
                return;
            }
            BattleChar target = forcedTarget;
            if (target == null || target.IsDead)
            {
                List<BattleEnemy> alive = BattleSystem.instance.EnemyList.Where(e => e != null && !e.IsDead).ToList();
                if (alive.Count == 0)
                {
                    return;
                }
                target = alive[UnityEngine.Random.Range(0, alive.Count)];
            }
            Skill shot = Skill.TempSkill(ModItemKeys.Skill_S_YakumoYukari_Token_Shot, yukari, yukari.MyTeam);
            shot.PlusHit = true;
            shot.FreeUse = true;
            shot.IgnoreTaunt = true;
            if (shot.MySkill != null && shot.MySkill.Effect_Target != null)
            {
                shot.MySkill.Effect_Target.DMG_Per = atkPercent;
            }
            BattleSystem.DelayInput(CoUseToken(shot, target));
        }

        /// <summary>
        /// 发射 1 次全体隙间冲击（指定攻击力百分比）。
        /// </summary>
        public static void FireAoEGapWave(BattleChar yukari, int atkPercent)
        {
            if (yukari == null || yukari.IsDead || BattleSystem.instance == null)
            {
                return;
            }
            if (!BattleSystem.instance.EnemyList.Any(e => e != null && !e.IsDead))
            {
                return;
            }
            Skill wave = Skill.TempSkill(ModItemKeys.Skill_S_YakumoYukari_Token_AoE, yukari, yukari.MyTeam);
            wave.PlusHit = true;
            wave.FreeUse = true;
            if (wave.MySkill != null && wave.MySkill.Effect_Target != null)
            {
                wave.MySkill.Effect_Target.DMG_Per = atkPercent;
            }
            BattleSystem.DelayInput(CoUseToken(wave, null));
        }

        private static IEnumerator CoUseToken(Skill tokenSkill, BattleChar target)
        {
            if (tokenSkill == null || BattleSystem.instance == null)
            {
                yield break;
            }
            IsInternalProjectile = true;
            try
            {
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(tokenSkill, target, false, false, false, null));
            }
            finally
            {
                IsInternalProjectile = false;
            }
        }

        /// <summary>
        /// 路线 A 核心：每当 TurnActionNum 增加，立即给所有【里界】我方技能补齐同等 CountingLeft，使其绝对冻结。
        /// </summary>
        public static void SyncInnerFreezeOnActionAdvance()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            int now = BattleSystem.instance.AllyTeam.TurnActionNum;
            int delta = now - LastTurnActionNum;
            if (delta > 0)
            {
                LastTurnActionNum = now;
                foreach (CastingSkill cs in BattleSystem.instance.CastSkills)
                {
                    if (IsInInner(cs))
                    {
                        if (cs.CastButton != null)
                        {
                            cs.CastButton.CountingLeft += delta;
                        }
                        else
                        {
                            cs._CastSpeed += delta;
                        }
                    }
                }
            }

            // 同时维护所有持有「刹那定格」的敌人倒计时锁定为 1
            if (BattleSystem.instance.EnemyList != null)
            {
                foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
                {
                    if (enemy != null && !enemy.IsDead && enemy.BuffFind(ModItemKeys.Buff_B_YakumoYukari_Lock1, false))
                    {
                        EnforceEnemyLockOne(enemy);
                    }
                }
            }
        }

        /// <summary>
        /// 回合结束前将处于【里界】的我方技能暂存移出 CastSkills，防止被回合末强行释放。
        /// </summary>
        public static void StashInnerSkillsBeforeTurnEnd()
        {
            TurnEndSavedInner.Clear();
            if (BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                return;
            }
            for (int i = BattleSystem.instance.CastSkills.Count - 1; i >= 0; i--)
            {
                CastingSkill cs = BattleSystem.instance.CastSkills[i];
                if (IsInInner(cs))
                {
                    int rem = Math.Max(1, cs.CastSpeed);
                    TurnEndSavedInner.Add(new SavedInnerEntry { Cast = cs, RemainingSpeed = rem });
                    BattleSystem.instance.CastSkills.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 新回合开始（TurnActionNum 归 0 后）将暂存的【里界】技能恢复回 CastSkills，并累加里界驻留回合数。
        /// </summary>
        public static void RestoreInnerSkillsOnNewTurn()
        {
            LastTurnActionNum = 0;
            if (BattleSystem.instance == null || BattleSystem.instance.CastSkills == null)
            {
                TurnEndSavedInner.Clear();
                return;
            }
            for (int i = TurnEndSavedInner.Count - 1; i >= 0; i--)
            {
                SavedInnerEntry entry = TurnEndSavedInner[i];
                if (entry == null || entry.Cast == null || entry.Cast.skill == null)
                {
                    continue;
                }
                if (entry.Cast.Usestate != null && entry.Cast.Usestate.IsDead)
                {
                    ClearCastTracking(entry.Cast);
                    continue;
                }
                int rem = Math.Max(1, entry.RemainingSpeed);
                entry.Cast._CastSpeed = rem;
                if (entry.Cast.CastButton != null)
                {
                    entry.Cast.CastButton.CountingLeft = rem;
                }
                if (!BattleSystem.instance.CastSkills.Contains(entry.Cast))
                {
                    BattleSystem.instance.CastSkills.Add(entry.Cast);
                }
                int seed = GetSkillSeed(entry.Cast);
                if (seed != 0)
                {
                    int turns = 0;
                    InnerStayTurns.TryGetValue(seed, out turns);
                    InnerStayTurns[seed] = turns + 1;
                }
                UpdateCastButtonVisual(entry.Cast);
            }
            TurnEndSavedInner.Clear();
        }

        /// <summary>
        /// 顶部倒计时栏中为处于【里界】的技能按钮绘制深紫色「里」角标与边框高亮。
        /// </summary>
        public static void UpdateCastButtonVisual(CastingSkill cs)
        {
            if (cs == null || cs.CastButton == null)
            {
                return;
            }
            UpdateSkillButtonInnerTag(cs.CastButton, IsInInner(cs));
        }

        public static void UpdateSkillButtonInnerTag(SkillButton btn, bool isInner)
        {
            if (btn == null || btn.gameObject == null)
            {
                return;
            }
            Transform tagTr = btn.transform.Find("YukariInnerTag");
            if (!isInner)
            {
                if (tagTr != null && tagTr.gameObject.activeSelf)
                {
                    tagTr.gameObject.SetActive(false);
                }
                return;
            }

            if (tagTr == null)
            {
                GameObject tagObj = new GameObject("YukariInnerTag", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                tagObj.transform.SetParent(btn.transform, false);
                RectTransform rt = tagObj.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 1f);
                rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(44f, 20f);
                rt.anchoredPosition = new Vector2(0f, 6f);

                Image bg = tagObj.GetComponent<Image>();
                bg.color = new Color(0.42f, 0.14f, 0.72f, 0.95f);
                bg.raycastTarget = false;

                GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer));
                txtObj.transform.SetParent(tagObj.transform, false);
                RectTransform trt = txtObj.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = Vector2.zero;
                trt.offsetMax = Vector2.zero;

                TextMeshProUGUI srcTmp = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (srcTmp != null)
                {
                    TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
                    tmp.font = srcTmp.font;
                    tmp.fontSharedMaterial = srcTmp.fontSharedMaterial;
                    tmp.fontSize = 14f;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = new Color(1f, 0.92f, 0.55f, 1f);
                    tmp.raycastTarget = false;
                    tmp.text = "隙间";
                }
                else
                {
                    Text t = txtObj.AddComponent<Text>();
                    t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                    t.fontSize = 13;
                    t.alignment = TextAnchor.MiddleCenter;
                    t.color = new Color(1f, 0.92f, 0.55f, 1f);
                    t.raycastTarget = false;
                    t.text = "隙间";
                }
                tagTr = tagObj.transform;
            }

            if (!tagTr.gameObject.activeSelf)
            {
                tagTr.gameObject.SetActive(true);
            }
            tagTr.SetAsLastSibling();
        }
    }

    // ==================== Harmony 底层引擎补丁 ====================

    [HarmonyPatch(typeof(BattleAlly), "UseSkillAfter")]
    public static class Yukari_UseSkillAfter_Patch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            BoundaryManager.SyncInnerFreezeOnActionAdvance();
        }
    }

    [HarmonyPatch(typeof(WaitButton), "WaitAct")]
    public static class Yukari_WaitAct_Patch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            BoundaryManager.SyncInnerFreezeOnActionAdvance();
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "EnemyTurn")]
    public static class Yukari_EnemyTurn_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(bool EndButton)
        {
            if (EndButton)
            {
                BoundaryManager.StashInnerSkillsBeforeTurnEnd();
            }
            else
            {
                BoundaryManager.SyncInnerFreezeOnActionAdvance();
            }
        }
    }

    [HarmonyPatch(typeof(BattleTeam), "MyTurn")]
    public static class Yukari_MyTurn_Patch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            BoundaryManager.RestoreInnerSkillsOnNewTurn();
        }
    }

    [HarmonyPatch(typeof(BattleSystem), "AllyCastingSkillUse")]
    public static class Yukari_AllyCastingSkillUse_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(CastingSkill Casting)
        {
            BoundaryManager.OnAllyCastResolved(Casting);
        }
    }

    [HarmonyPatch(typeof(SkillButton), "Update")]
    public static class Yukari_SkillButtonInnerVisual_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(SkillButton __instance)
        {
            if (__instance == null || !__instance.IsNowCasting || __instance.castskill == null)
            {
                return;
            }
            BoundaryManager.UpdateSkillButtonInnerTag(__instance, BoundaryManager.IsInInner(__instance.castskill));
        }
    }

    /// <summary>
    /// 记录遗忘技能前的目标角色与技能数量，确保仅在实际遗忘八云紫自己的技能时发放 1 点【境界点】。
    /// </summary>
    public struct YukariForgetSkillState
    {
        public Character Owner;
        public int BeforeCount;
    }

    [HarmonyPatch(typeof(CharStatV4), "ForgetSkill", new Type[] { typeof(SkillButton) })]
    public static class Yukari_ForgetSkill_CharStatV4_Btn_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(SkillButton Mybutton, out YukariForgetSkillState __state)
        {
            Character owner = Mybutton != null && Mybutton.CharData != null ? Mybutton.CharData.Info : null;
            __state = new YukariForgetSkillState
            {
                Owner = owner,
                BeforeCount = owner != null && owner.SkillDatas != null ? owner.SkillDatas.Count : -1
            };
        }

        [HarmonyPostfix]
        public static void Postfix(YukariForgetSkillState __state)
        {
            if (__state.Owner != null && __state.Owner.SkillDatas != null && __state.BeforeCount > 0
                && __state.Owner.SkillDatas.Count < __state.BeforeCount)
            {
                YukariTalentTree.GrantForgetSkill(__state.Owner);
            }
        }
    }

    [HarmonyPatch(typeof(CharStatV4), "ForgetSkill", new Type[0])]
    public static class Yukari_ForgetSkill_CharStatV4_Confirm_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(CharStatV4 __instance, out YukariForgetSkillState __state)
        {
            SkillButton btn = __instance != null ? __instance.NowSelectButton : null;
            Character owner = btn != null && btn.CharData != null ? btn.CharData.Info : null;
            __state = new YukariForgetSkillState
            {
                Owner = owner,
                BeforeCount = owner != null && owner.SkillDatas != null ? owner.SkillDatas.Count : -1
            };
        }

        [HarmonyPostfix]
        public static void Postfix(YukariForgetSkillState __state)
        {
            if (__state.Owner != null && __state.Owner.SkillDatas != null && __state.BeforeCount > 0
                && __state.Owner.SkillDatas.Count < __state.BeforeCount)
            {
                YukariTalentTree.GrantForgetSkill(__state.Owner);
            }
        }
    }

    [HarmonyPatch(typeof(CharacterWindow), "ForgetSkillSet", new Type[] { typeof(SkillButton) })]
    public static class Yukari_ForgetSkill_CharacterWindow_Patch
    {
        [HarmonyPrefix]
        public static void Prefix(SkillButton Mybutton, out YukariForgetSkillState __state)
        {
            Character owner = Mybutton != null && Mybutton.CharData != null ? Mybutton.CharData.Info : null;
            __state = new YukariForgetSkillState
            {
                Owner = owner,
                BeforeCount = owner != null && owner.SkillDatas != null ? owner.SkillDatas.Count : -1
            };
        }

        [HarmonyPostfix]
        public static void Postfix(YukariForgetSkillState __state)
        {
            if (__state.Owner != null && __state.Owner.SkillDatas != null && __state.BeforeCount > 0
                && __state.Owner.SkillDatas.Count < __state.BeforeCount)
            {
                YukariTalentTree.GrantForgetSkill(__state.Owner);
            }
        }
    }
}
