using System;
using UnityEngine;

namespace ChronoArkATBCoop.Core
{
    /// <summary>
    /// 行动条核心数值常量与计算公式（内部采用 0~10000 微点制防浮点误差，UI 显示除以 10 即 0~1000）
    /// </summary>
    public static class AtbConfig
    {
        public const int MaxAtb = 10000;
        public const int DisplayScale = 10;

        public const int BaseSpeed = 100;
        public const int SpeedPerStatSpd = 15;
        public const int MinSpeed = 30;

        /// <summary>玩家倒计时技能节点的全游戏统一固定跑速</summary>
        public const int CountdownFixedSpeed = 100;

        /// <summary>基础行动条消耗：10 显示点 = 100 微点</summary>
        public const int ActionCostBase = 100;

        /// <summary>每 1 点基础费用额外消耗：200 显示点 = 2000 微点</summary>
        public const int ActionCostPerBaseAp = 2000;

        /// <summary>每 1 点倒计时对应的读条距离：100 显示点 = 1000 微点</summary>
        public const int CountdownDistancePerStep = 1000;

        /// <summary>敌方 CastSpeed 映射到跑道的间距：150 显示点 = 1500 微点</summary>
        public const int EnemyCastSpeedSpacing = 1500;

        /// <summary>敌方红点最低初始位置：50 显示点 = 500 微点</summary>
        public const int EnemyMinStartAtb = 500;

        /// <summary>延后待机 / 思考超时统一扣除：120 显示点 = 1200 微点</summary>
        public const int DelayAtbCost = 1200;

        /// <summary>单机/默认是否开启思考倒计时自动延后（M1 默认开启提示，超时可配置）</summary>
        public static bool EnableThinkTimeout = false;
        public static float ThinkTimeoutSeconds = 20f;

        /// <summary>1~4 号位玩家/角色区分色</summary>
        public static readonly Color[] SlotColors =
        {
            new Color(0.22f, 0.91f, 1.00f, 1f), // 1号位 青色
            new Color(0.96f, 0.73f, 0.26f, 1f), // 2号位 金色
            new Color(0.20f, 0.83f, 0.60f, 1f), // 3号位 翠绿
            new Color(0.65f, 0.55f, 0.98f, 1f)  // 4号位 淡紫
        };

        public static Color GetSlotColor(int slotIndex)
        {
            if (slotIndex < 0)
            {
                return Color.white;
            }
            return SlotColors[slotIndex % SlotColors.Length];
        }

        public static int ToDisplay(int microAtb)
        {
            return Mathf.RoundToInt(microAtb / (float)DisplayScale);
        }

        /// <summary>
        /// 直接复用原版 Stat.spd 映射行动条跑速，兼容全部装备/遗物/Buff
        /// </summary>
        public static int ComputeSpeed(BattleChar battleChar)
        {
            if (battleChar == null)
            {
                return BaseSpeed;
            }
            int statSpd = 0;
            try
            {
                statSpd = battleChar.GetStat.spd;
            }
            catch
            {
                statSpd = 0;
            }
            return Math.Max(MinSpeed, BaseSpeed + statSpd * SpeedPerStatSpd);
        }

        /// <summary>
        /// 计算不含 Master.Overload 增费的基础费用（保留 FreeUse、固定技+1、减费卡与扩展修正）
        /// </summary>
        public static int ComputeBaseApWithoutOverload(Skill skill)
        {
            if (skill == null || skill.FreeUse)
            {
                return 0;
            }

            int num = skill._AP;
            if (skill.BasicSkill)
            {
                num++;
            }

            if (BattleSystem.instance != null && skill.Master != null)
            {
                try
                {
                    if (skill.BasicSkill)
                    {
                        num += skill.Master.GetStat.PlusMPUse.PlusMP_Fixed;
                    }
                    else
                    {
                        num += skill.Master.GetStat.PlusMPUse.PlusMP_Skills;
                        int plusHand = skill.Master.GetStat.PlusMPUse.PlusMP_OnlyHand;
                        if (plusHand != 0 && skill.GetIsSkillinHand)
                        {
                            num += plusHand;
                        }
                        else
                        {
                            int plusDeck = skill.Master.GetStat.PlusMPUse.PlusMP_Deck;
                            if (plusDeck != 0 && skill.GetIsSkillinDeck)
                            {
                                num += plusDeck;
                            }
                            else
                            {
                                int plusUsed = skill.Master.GetStat.PlusMPUse.PlusMP_UsedDeck;
                                if (plusUsed != 0 && skill.GetIsSkillinUsedDeck)
                                {
                                    num += plusUsed;
                                }
                            }
                        }
                    }
                }
                catch
                {
                    // 容错：若部分临时技能未绑定完整 Stat，直接保留基础 _AP
                }
            }

            num += skill.APChange;
            if (skill.AllExtendeds != null)
            {
                for (int i = 0; i < skill.AllExtendeds.Count; i++)
                {
                    if (skill.AllExtendeds[i] != null)
                    {
                        num += skill.AllExtendeds[i].APChange;
                    }
                }
            }

            return Math.Max(0, num);
        }

        /// <summary>
        /// 计算技能行动条微点消耗：10 + 基础费用 * 200（显示值）= 100 + 基础费用 * 2000（微点）
        /// </summary>
        public static int ComputeSkillAtbCost(Skill skill)
        {
            int baseAp = ComputeBaseApWithoutOverload(skill);
            return ActionCostBase + baseAp * ActionCostPerBaseAp;
        }

        /// <summary>
        /// 将敌方 CastSpeed 映射为本回合跑道初始微点位置
        /// </summary>
        public static int ComputeEnemyStartAtb(int castSpeed)
        {
            int clampedCast = Math.Max(1, castSpeed);
            int raw = MaxAtb - clampedCast * EnemyCastSpeedSpacing;
            return Mathf.Clamp(raw, EnemyMinStartAtb, MaxAtb - 500);
        }

        /// <summary>
        /// 将玩家技能倒计时 X 映射为独立读条节点初始微点位置
        /// </summary>
        public static int ComputeCountdownStartAtb(int counting)
        {
            int clamped = Math.Max(1, counting);
            int raw = MaxAtb - clamped * CountdownDistancePerStep;
            return Mathf.Clamp(raw, 0, MaxAtb - 100);
        }
    }
}
