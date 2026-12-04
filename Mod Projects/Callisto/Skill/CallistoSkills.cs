using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Callisto
{
    /// <summary>
    /// 造成痛苦伤害的攻击技能。结算期间打开作品名的额外流血。
    /// </summary>
    public class CallistoAttack : Skill_Extended, IP_ChangeDamageState, IP_SkillUse_User_After
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoUtil.AttackApplying = true;
        }

        public void SkillUseAfter(Skill SkillD)
        {
            if (SkillD != this.MySkill)
            {
                return;
            }
            CallistoUtil.AttackApplying = false;
        }

        public virtual void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            // 手牌和固定技的扩展会被放进每个队友的伤害结算，必须认准是这张牌。
            if (!IsThisSkill(SP))
            {
                return;
            }
            ToPain = true;
        }

        protected bool IsThisSkill(SkillParticle SP)
        {
            return SP != null && SP.SkillData != null && SP.SkillData == this.MySkill;
        }
    }

    /// <summary>
    /// 造成普通伤害的攻击技能。打出时仍打开作品名的额外流血。
    /// </summary>
    public class CallistoPlainAttack : CallistoAttack
    {
        public override void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
        }
    }

    /// <summary>
    /// 解剖。
    /// </summary>
    public class S_Callisto_0 : CallistoAttack
    {
    }

    /// <summary>
    /// 材料获取-浴血之物。始终造成痛苦伤害，并获得 2 层活体材料。
    /// </summary>
    public class S_Callisto_2 : CallistoAttack
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoUtil.GainMaterial(this.BChar, 2);
        }
    }

    /// <summary>
    /// 装置艺术第3号「简易肋骨」。造成痛苦伤害，并获得 2 层活体材料。
    /// </summary>
    public class S_Callisto_3 : CallistoAttack
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoAudio.PlayRib(SkillD);
            CallistoUtil.GainMaterial(this.BChar, 2);
        }
    }

    /// <summary>
    /// 在现场获取并加工材料的美学。获得材料必须走 GainMaterial，不能交给技能效果。
    /// </summary>
    public class S_Callisto_4 : CallistoAttack
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoUtil.GainMaterial(this.BChar, 3);
            if (this.BChar != null && this.BChar.MyTeam != null)
            {
                this.BChar.MyTeam.AP += 1;
            }
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
    }

    /// <summary>
    /// 令人满意的艺术。目标有痛苦减益时超额治疗。
    /// </summary>
    public class S_Callisto_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets == null)
            {
                return;
            }
            int amount = CallistoUtil.RegPercent(this.BChar, 0.2f);
            foreach (BattleChar target in Targets)
            {
                if (target != null && CallistoUtil.PainStacks(target) > 0)
                {
                    CallistoUtil.HealFlat(target, this.BChar, amount, true);
                }
            }
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", CallistoUtil.RegPercent(this.BChar, 0.2f).ToString());
        }
    }

    /// <summary>
    /// 优良的素材来自于优良的肉体。费用降低自身痛苦减益层数之和。
    /// </summary>
    public class S_Callisto_6 : CallistoPlainAttack
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            int cost = 3;
            if (this.MySkill != null && this.MySkill.MySkill != null)
            {
                cost = this.MySkill.MySkill.UseAp;
            }
            this.APChange = -Mathf.Min(cost, CallistoUtil.PainStacks(this.BChar));
        }
    }

    /// <summary>
    /// 展览的主办方。自身或目标有痛苦减益时额外治疗。
    /// </summary>
    public class S_Callisto_7 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets == null)
            {
                return;
            }
            int amount = CallistoUtil.RegPercent(this.BChar, 0.25f);
            bool selfPain = CallistoUtil.PainStacks(this.BChar) > 0;
            foreach (BattleChar target in Targets)
            {
                if (target == null || target.IsDead)
                {
                    continue;
                }
                if (selfPain)
                {
                    CallistoUtil.HealFlat(target, this.BChar, amount, false);
                }
                if (CallistoUtil.PainStacks(target) > 0)
                {
                    CallistoUtil.HealFlat(target, this.BChar, amount, false);
                }
            }
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", CallistoUtil.RegPercent(this.BChar, 0.25f).ToString());
        }
    }

    /// <summary>
    /// 提比娅的旋律。消耗全部活体材料，按层数施加流血并治疗。
    /// </summary>
    public class S_Callisto_Rare_1 : CallistoPlainAttack
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoAudio.PlayMelody(SkillD);
            int spent = CallistoUtil.ConsumeAllMaterial(this.BChar);
            int heal = CallistoUtil.RegPercent(this.BChar, 0.1f);
            for (int i = 0; i < spent; i++)
            {
                CallistoUtil.ForEachEnemy(enemy => CallistoUtil.AddBleed(enemy, this.BChar, 1));
                CallistoUtil.ForEachAlly(ally => CallistoUtil.HealFlat(ally, this.BChar, heal, false));
            }
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", CallistoUtil.RegPercent(this.BChar, 0.1f).ToString());
        }
    }

    /// <summary>
    /// 闭馆。费用随回合和痛苦减益下降。消耗全部活体材料并按层数加伤，同时给队友旋律。
    /// </summary>
    public class S_Callisto_Close : CallistoPlainAttack, IP_DamageChange, IP_PlayerTurn, IP_BuffAddAfter
    {
        public int Reduced;
        public int Spent;

        public override void Init()
        {
            base.Init();
            // 手牌脚本默认会进每个队友的结算。标成一次性被动后，全场只通知这张牌一次。
            this.OnePassive = true;
        }

        public void Turn()
        {
            this.AddReduction(2);
        }

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffUser == null || BuffUser.Info == null || !BuffUser.Info.Ally)
            {
                return;
            }
            if (!CallistoUtil.IsPainDebuff(addedbuff))
            {
                return;
            }
            this.AddReduction(1);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.ApplyCost();
        }

        /// <summary>
        /// 临时生成的牌被复制后 KeyID 会变成随机编号，降费只能认这张牌自己的脚本。
        /// </summary>
        public void AddReduction(int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            this.Reduced += amount;
            this.ApplyCost();
        }

        void ApplyCost()
        {
            int cost = 21;
            if (this.MySkill != null && this.MySkill.MySkill != null && this.MySkill.MySkill.UseAp > 0)
            {
                cost = this.MySkill.MySkill.UseAp;
            }
            this.APChange = -Mathf.Min(cost, this.Reduced);
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CallistoAudio.PlayClose(SkillD);
            int have = CallistoUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Callisto_Material);
            this.Spent = have;
            if (have > 0)
            {
                CallistoUtil.ConsumeMaterial(this.BChar, have);
            }
            CallistoUtil.ForEachAlly(ally => ally.BuffAdd(ModItemKeys.Buff_B_Callisto_Melody, this.BChar, false, 0, false, -1, false));
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD != this.MySkill)
            {
                return Damage;
            }
            int spent = View ? this.PreviewSpend() : this.Spent;
            if (spent <= 0)
            {
                return Damage;
            }
            return Mathf.Max(0, Damage * (100 + 5 * spent) / 100);
        }

        int PreviewSpend()
        {
            return CallistoUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Callisto_Material);
        }
    }
}
