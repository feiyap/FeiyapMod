using System;
using System.Collections.Generic;

namespace FeiyapDestination
{
    /// <summary>技能标记：优先消耗真法力。</summary>
    public interface IPreferTrueAp
    {
    }

    /// <summary>技能组公共逻辑：剑痕撕裂、真法力结算、描述替换等。</summary>
    public static class SkillUtil
    {
        public static int AtkPer(BattleChar bc, float per)
        {
            if (bc == null)
            {
                return 0;
            }
            return (int)(bc.GetStat.atk * per);
        }

        /// <summary>将层数上限显示为 ∞（引擎仅支持数字 MaxStack，故用 NameExtended 替换）。</summary>
        public static string InfiniteStackName(Buff buff, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return name;
            }
            if (buff != null && buff.BuffData != null)
            {
                name = name.Replace("/" + buff.BuffData.MaxStack.ToString() + ")", "/∞)");
            }
            // 兜底：常见无限层配置
            return name.Replace("/999)", "/∞)");
        }

        public static void ApplyPozhan(BattleChar target, BattleChar user, int stacks, int maxStackHint = 7)
        {
            if (target == null || user == null || stacks <= 0)
            {
                return;
            }
            for (int i = 0; i < stacks; i++)
            {
                // 100% 弱化；永久
                target.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Pozhan, user, false, 100, false, -1, false);
            }
            // 無我·免许：额外 1 层
            if (user.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Muga, false))
            {
                B_FeiyapDestination_Muga muga = user.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Muga, false) as B_FeiyapDestination_Muga;
                if (muga != null && muga.IsOffenseMode)
                {
                    target.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Pozhan, user, false, 100, false, -1, false);
                }
            }
        }

        /// <summary>撕裂伤口：每层剑痕造成攻击力 10% 痛苦伤害。</summary>
        public static void TearWounds(BattleChar user, BattleChar target)
        {
            if (user == null || target == null || target.IsDead)
            {
                return;
            }
            if (!target.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Pozhan, false))
            {
                return;
            }
            Buff pozhan = target.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Pozhan, false);
            if (pozhan == null || pozhan.StackNum <= 0)
            {
                return;
            }
            int per = AtkPer(user, 0.10f);
            int total = per * pozhan.StackNum;
            if (total > 0)
            {
                target.Damage(user, total, false, true, false, 0, false, false, false);
            }
        }

        public static void GainKenshin(BattleChar self, int stacks, int lifeTime = 2)
        {
            if (self == null || stacks <= 0)
            {
                return;
            }
            for (int i = 0; i < stacks; i++)
            {
                self.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Kenshin, self, false, 0, false, lifeTime, false);
            }
        }

        public static int KenshinStacks(BattleChar self)
        {
            if (self == null || !self.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Kenshin, false))
            {
                return 0;
            }
            Buff b = self.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Kenshin, false);
            return b != null ? b.StackNum : 0;
        }

        public static void ClearAllKenshin(BattleChar self)
        {
            if (self == null || !self.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Kenshin, false))
            {
                return;
            }
            Buff b = self.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Kenshin, false);
            if (b != null)
            {
                b.SelfDestroy();
            }
        }

        public static Skill MakeKushanshui(BattleChar master)
        {
            Skill s = Skill.TempSkill(ModItemKeys.Skill_S_FeiyapDestination_P, master, master.MyTeam);
            s.isExcept = true;
            s.AutoDelete = 1;
            return s;
        }

        public static void AddKushanshuiToHand(BattleChar master)
        {
            if (master == null || BattleSystem.instance == null)
            {
                return;
            }
            BattleSystem.instance.AllyTeam.Add(MakeKushanshui(master), true);
        }

        public static void AddBarrier(BattleChar target, BattleChar user, int hp)
        {
            if (target == null || user == null || hp <= 0)
            {
                return;
            }
            Buff bar = target.BuffAdd(ModItemKeys.Buff_B_FeiyapDestination_Barrier, user, false, 0, false, -1, false);
            if (bar != null)
            {
                bar.BarrierHP += hp;
            }
        }
    }
}
