using System;
using System.Collections.Generic;
using UnityEngine;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫常驻被动状态展示增益：实时显示境界层数、里界技能数与三支线天赋投入。
    /// </summary>
    public class B_YakumoYukari_P : Buff
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            // C8 存在里界技能时赋予全队保护体力极限（由八云紫自身同步维持）
            this.PlusStat.Strength = YukariTalentTree.Has("C8") && BoundaryManager.GetInnerCount() > 0;
        }

        public override string DescInit()
        {
            int stacks = BoundaryManager.GetBoundaryStacks(this.BChar);
            int cap = BoundaryManager.GetMaxBoundaryStack();
            int inner = BoundaryManager.GetInnerCount();
            int a = YukariTalentTree.GetBranchSpent(TalentBranch.A);
            int b = YukariTalentTree.GetBranchSpent(TalentBranch.B);
            int c = YukariTalentTree.GetBranchSpent(TalentBranch.C);
            return base.DescInit()
                .Replace("&a", stacks.ToString())
                .Replace("&b", cap.ToString())
                .Replace("&c", inner.ToString())
                .Replace("&d", string.Format("A:{0} / B:{1} / C:{2}", a, b, c));
        }
    }

    /// <summary>
    /// 通用越界增益「境界」：每层攻 +1、我方倒计时技能伤害 +5%；
    /// B1 上限 16 层，B2 每层额外攻 +1，B3 每层额外暴击率 +3%。
    /// </summary>
    public class B_YakumoYukari_Boundary : Buff
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            int atkPerStack = YukariTalentTree.Has("B2") ? 2 : 1;
            float criPerStack = YukariTalentTree.Has("B3") ? 3f : 0f;
            this.PlusStat.atk = this.StackNum * atkPerStack;
            this.PlusStat.cri = this.StackNum * criPerStack;
        }

        public override string DescInit()
        {
            int atkPer = YukariTalentTree.Has("B2") ? 2 : 1;
            int dmgPer = this.StackNum * 5;
            int cap = BoundaryManager.GetMaxBoundaryStack();
            return base.DescInit()
                .Replace("&a", (this.StackNum * atkPer).ToString())
                .Replace("&b", dmgPer.ToString())
                .Replace("&c", cap.ToString());
        }
    }

    /// <summary>
    /// 刹那定格：将目标敌人最靠前的行动倒计时锚定为 1（本回合不会提前归 0 出手），
    /// 并被宇佐见莲子被动识别为必暴窗口。
    /// </summary>
    public class B_YakumoYukari_Lock1 : Buff
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            BattleEnemy enemy = this.BChar as BattleEnemy;
            if (enemy != null && !enemy.IsDead && BattleSystem.instance != null && !BattleSystem.instance.NowEndedTurn)
            {
                BoundaryManager.EnforceEnemyLockOne(enemy);
            }
        }
    }

    /// <summary>
    /// 隙间嘲讽防护（C2）：嘲讽敌方且受到伤害 -15%。
    /// </summary>
    public class B_YakumoYukari_Taunt : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 200;
            this.PlusStat.DMGTaken = -15f;
        }
    }

    /// <summary>
    /// 通用隙间保护罩。
    /// </summary>
    public class B_YakumoYukari_Barrier : Buff
    {
    }

    // ==================== 5 种独立结界增益（专为博丽灵梦多增益种类机制设计） ====================

    public class B_YakumoYukari_Ward_Surface : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = 5f;
        }
    }

    public class B_YakumoYukari_Ward_Inner : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.dod = 5f;
        }
    }

    public class B_YakumoYukari_Ward_Gap : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 5;
        }
    }

    public class B_YakumoYukari_Ward_Dream : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.cri = 8f;
        }
    }

    public class B_YakumoYukari_Ward_Spirit : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = 8f;
        }
    }

    // ==================== 技能配套光环与状态增益/减益 ====================

    public class B_YakumoYukari_FourBarrier : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = 10f;
        }
    }

    public class B_YakumoYukari_Charm : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = -20f;
        }
    }

    public class B_YakumoYukari_Objective : Buff, IP_DamageChange
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusPerStat.Damage = YukariTalentTree.Has("C5") ? 15 : 0;
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD != null && (SkillD.IsNowCasting || (SkillD.MySkill != null && SkillD.MySkill.Counting > 0)))
            {
                return Mathf.RoundToInt(Damage * 1.2f);
            }
            return Damage;
        }
    }

    public class B_YakumoYukari_Hidden_Ally : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = -50f;
            this.PlusStat.Strength = true;
        }
    }

    public class B_YakumoYukari_Hidden_Enemy : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -30;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF, bool NOEFFECT, bool Preview)
        {
            if (Hit == this.BChar && !NODEF && Dmg > 0 && BattleSystem.instance != null && BattleSystem.instance.SelectedSkill != null)
            {
                Skill s = BattleSystem.instance.SelectedSkill;
                if (s.IsNowCasting || (s.MySkill != null && s.MySkill.Counting > 0))
                {
                    return Mathf.RoundToInt(Dmg * 1.25f);
                }
            }
            return Dmg;
        }
    }

    public class B_YakumoYukari_Move : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = 30f;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF, bool NOEFFECT, bool Preview)
        {
            // A5：动之境界对倒计时技能额外 +25% 易伤
            if (Hit == this.BChar && !NODEF && Dmg > 0 && YukariTalentTree.Has("A5")
                && BattleSystem.instance != null && BattleSystem.instance.SelectedSkill != null)
            {
                Skill s = BattleSystem.instance.SelectedSkill;
                if (s.IsNowCasting || (s.MySkill != null && s.MySkill.Counting > 0))
                {
                    return Mathf.RoundToInt(Dmg * 1.25f);
                }
            }
            return Dmg;
        }
    }

    public class B_YakumoYukari_Still : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = -35f;
        }
    }

    public class B_YakumoYukari_Weak : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = -15f;
        }
    }

    public class B_YakumoYukari_Pain : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = 10f;
        }
    }

    public class B_YakumoYukari_CC : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -15f;
        }
    }

    public class B_YakumoYukari_LifeDeath : Buff, IP_HPChange, IP_DeadResist
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Strength = true;
            if (this.BChar != null && this.BChar.HP <= 0)
            {
                this.BChar.HP = 1;
            }
        }

        public void HPChange(BattleChar Char, bool Healed)
        {
            if (this.BChar != null && this.BChar.HP <= 0)
            {
                this.BChar.HP = 1;
            }
        }

        public bool DeadResist()
        {
            if (this.BChar != null && this.BChar.HP <= 0)
            {
                this.BChar.HP = 1;
            }
            return true;
        }
    }

    public class B_YakumoYukari_LifeDeath_Mark : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 5;
            this.PlusStat.def = 5f;
            this.PlusStat.Strength = true;
        }
    }

    public class B_YakumoYukari_Perpetual : Buff
    {
        public override string DescInit()
        {
            int dmg = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * 0.8f) : 0;
            return base.DescInit()
                .Replace("&a", dmg.ToString())
                .Replace("&b", BoundaryManager.PerpetualCounter.ToString());
        }
    }

    public class B_YakumoYukari_C8_Down : Buff, IP_SkillUse_User
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -25;
        }

        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (SkillD != null && SkillD.IsDamage)
            {
                this.SelfDestroy();
            }
        }
    }
}
