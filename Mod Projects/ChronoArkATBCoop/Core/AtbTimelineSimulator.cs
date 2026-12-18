using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 纯确定性行动条演算器（整数微点步进，保证单机与未来联机多端结果完全一致）
    /// 同帧撞线优先级：1号位 > 2号位 > 3号位 > 4号位（含对应归属倒计时节点）> 敌方红点（按入场顺序）
    /// </summary>
    public static class AtbTimelineSimulator
    {
        public static AtbHitEvent AdvanceToNextHit(
            List<AtbAllyTrack> allies,
            List<AtbCountdownTrack> countdowns,
            List<AtbEnemyActionTrack> enemyActions,
            bool fastForwardOnly)
        {
            // 先检查是否已有直接 >= MaxAtb 的待触发项
            AtbHitEvent immediate = PickHighestPriorityHit(allies, countdowns, enemyActions, fastForwardOnly);
            if (immediate.Kind != AtbEventKind.None)
            {
                immediate.StepTimeUnits = 0f;
                return immediate;
            }

            // 计算所有参与推进轨道到达 MaxAtb 所需的最小时间（单位：满条/速度）
            float minTime = float.MaxValue;
            bool anyEligible = false;

            if (!fastForwardOnly)
            {
                for (int i = 0; i < allies.Count; i++)
                {
                    AtbAllyTrack a = allies[i];
                    if (!a.IsAlive || a.IsReady)
                    {
                        continue;
                    }
                    int spd = Math.Max(1, a.Speed);
                    float t = (AtbConfig.MaxAtb - a.Atb) / (float)spd;
                    if (t < minTime)
                    {
                        minTime = t;
                    }
                    anyEligible = true;
                }
            }

            for (int i = 0; i < countdowns.Count; i++)
            {
                AtbCountdownTrack c = countdowns[i];
                if (!c.IsValid)
                {
                    continue;
                }
                float t = (AtbConfig.MaxAtb - c.Atb) / (float)AtbConfig.CountdownFixedSpeed;
                if (t < minTime)
                {
                    minTime = t;
                }
                anyEligible = true;
            }

            for (int i = 0; i < enemyActions.Count; i++)
            {
                AtbEnemyActionTrack e = enemyActions[i];
                if (!e.IsValid)
                {
                    continue;
                }
                int spd = Math.Max(1, e.Speed);
                float t = (AtbConfig.MaxAtb - e.Atb) / (float)spd;
                if (t < minTime)
                {
                    minTime = t;
                }
                anyEligible = true;
            }

            if (!anyEligible || minTime == float.MaxValue)
            {
                return default(AtbHitEvent);
            }

            // 推进全部参与轨道（快进模式下冻结友军余条以实现跨回合留条）
            if (!fastForwardOnly)
            {
                for (int i = 0; i < allies.Count; i++)
                {
                    AtbAllyTrack a = allies[i];
                    if (!a.IsAlive)
                    {
                        continue;
                    }
                    // Ready 角色最多跑到 10000 后停靠挂起
                    int delta = Mathf.CeilToInt(a.Speed * minTime - 0.0001f);
                    if (delta < 0)
                    {
                        delta = 0;
                    }
                    a.Atb = Math.Min(AtbConfig.MaxAtb, a.Atb + delta);
                }
            }

            for (int i = 0; i < countdowns.Count; i++)
            {
                AtbCountdownTrack c = countdowns[i];
                if (!c.IsValid)
                {
                    continue;
                }
                int delta = Mathf.CeilToInt(AtbConfig.CountdownFixedSpeed * minTime - 0.0001f);
                c.Atb = Math.Min(AtbConfig.MaxAtb, c.Atb + Math.Max(0, delta));
            }

            for (int i = 0; i < enemyActions.Count; i++)
            {
                AtbEnemyActionTrack e = enemyActions[i];
                if (!e.IsValid)
                {
                    continue;
                }
                int delta = Mathf.CeilToInt(e.Speed * minTime - 0.0001f);
                e.Atb = Math.Min(AtbConfig.MaxAtb, e.Atb + Math.Max(0, delta));
            }

            AtbHitEvent hit = PickHighestPriorityHit(allies, countdowns, enemyActions, fastForwardOnly);
            hit.StepTimeUnits = minTime;
            return hit;
        }

        private static AtbHitEvent PickHighestPriorityHit(
            List<AtbAllyTrack> allies,
            List<AtbCountdownTrack> countdowns,
            List<AtbEnemyActionTrack> enemyActions,
            bool fastForwardOnly)
        {
            // 1. 按 1号位 -> 2号位 -> 3号位 -> 4号位 顺序优先判定友方及其倒计时节点
            int maxSlot = 4;
            for (int i = 0; i < allies.Count; i++)
            {
                if (allies[i].SlotIndex + 1 > maxSlot)
                {
                    maxSlot = allies[i].SlotIndex + 1;
                }
            }

            for (int slot = 0; slot < maxSlot; slot++)
            {
                // 归属该站位的倒计时技能节点（按生成顺序 Id 升序）
                AtbCountdownTrack bestCd = null;
                for (int i = 0; i < countdowns.Count; i++)
                {
                    AtbCountdownTrack c = countdowns[i];
                    if (c.IsValid && c.CasterSlot == slot && c.Atb >= AtbConfig.MaxAtb)
                    {
                        if (bestCd == null || c.Id < bestCd.Id)
                        {
                            bestCd = c;
                        }
                    }
                }
                if (bestCd != null)
                {
                    return new AtbHitEvent { Kind = AtbEventKind.Countdown, CountdownTrack = bestCd };
                }

                // 该站位友方角色
                if (!fastForwardOnly)
                {
                    for (int i = 0; i < allies.Count; i++)
                    {
                        AtbAllyTrack a = allies[i];
                        if (a.IsAlive && !a.IsReady && a.SlotIndex == slot && a.Atb >= AtbConfig.MaxAtb)
                        {
                            return new AtbHitEvent { Kind = AtbEventKind.Ally, AllyTrack = a };
                        }
                    }
                }
            }

            // 兜底：任何未归入 0..maxSlot 的有效倒计时节点
            AtbCountdownTrack fallbackCd = null;
            for (int i = 0; i < countdowns.Count; i++)
            {
                AtbCountdownTrack c = countdowns[i];
                if (c.IsValid && c.Atb >= AtbConfig.MaxAtb)
                {
                    if (fallbackCd == null || c.Id < fallbackCd.Id)
                    {
                        fallbackCd = c;
                    }
                }
            }
            if (fallbackCd != null)
            {
                return new AtbHitEvent { Kind = AtbEventKind.Countdown, CountdownTrack = fallbackCd };
            }

            // 2. 敌方红点：按敌方入场顺序 -> 同敌方技能序号 -> Id 升序
            AtbEnemyActionTrack bestEnemy = null;
            for (int i = 0; i < enemyActions.Count; i++)
            {
                AtbEnemyActionTrack e = enemyActions[i];
                if (!e.IsValid || e.Atb < AtbConfig.MaxAtb)
                {
                    continue;
                }
                if (bestEnemy == null || CompareEnemyTrack(e, bestEnemy) < 0)
                {
                    bestEnemy = e;
                }
            }
            if (bestEnemy != null)
            {
                return new AtbHitEvent { Kind = AtbEventKind.EnemyAction, EnemyActionTrack = bestEnemy };
            }

            return default(AtbHitEvent);
        }

        private static int CompareEnemyTrack(AtbEnemyActionTrack a, AtbEnemyActionTrack b)
        {
            int cmp = a.EnemySpawnOrder.CompareTo(b.EnemySpawnOrder);
            if (cmp != 0)
            {
                return cmp;
            }
            cmp = a.SkillOrderInEnemy.CompareTo(b.SkillOrderInEnemy);
            if (cmp != 0)
            {
                return cmp;
            }
            return a.Id.CompareTo(b.Id);
        }
    }
}
