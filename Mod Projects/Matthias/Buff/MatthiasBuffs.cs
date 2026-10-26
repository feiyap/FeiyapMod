using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;

namespace Matthias
{
    /// <summary>
    /// 复仇账簿：痛苦伤害降低 30%，第二次被同一攻击者打中时释放当前阶段的犯规。
    /// </summary>
    public class B_Matthias_Ledger : Buff, IP_Hit, IP_DamageTakeChange
    {
        private readonly HashSet<BattleChar> recorded = new HashSet<BattleChar>();
        private Skill lastAttack;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.CantDisable = true;
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP == null || SP.SkillData == null || Dmg <= 0)
            {
                return;
            }
            BattleChar attacker = SP.SkillData.Master;
            if (attacker == null || attacker == this.BChar || attacker.IsDead)
            {
                return;
            }
            if (SP.SkillData == this.lastAttack)
            {
                return;
            }
            this.lastAttack = SP.SkillData;
            if (this.recorded.Contains(attacker))
            {
                this.recorded.Remove(attacker);
                MatthiasUtil.CastFoul(this.BChar, attacker);
            }
            else
            {
                this.recorded.Add(attacker);
            }
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (this.BChar != null && this.BChar.BuffFind(ModItemKeys.Buff_B_Matthias_Guts, false))
            {
                return Dmg;
            }
            if (!NODEF)
            {
                return Dmg;
            }
            return (int)(Dmg * 0.7f);
        }
    }

    /// <summary>
    /// 回合开始若手里没有对应拆包装牌，就生成一张。
    /// </summary>
    public class B_Matthias_Seal : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap1);
        }
    }

    /// <summary>
    /// 一阶段封印解除：攻击力 +1，并维持第二张拆包装牌。
    /// </summary>
    public class B_Matthias_Stage1 : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 1;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 1;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap2);
        }
    }

    /// <summary>
    /// 二阶段封印解除：攻击力 +2，并维持第三张拆包装牌。
    /// </summary>
    public class B_Matthias_Stage2 : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 2;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 2;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.GenerateIfMissing(this.BChar, ModItemKeys.Skill_S_Matthias_Unwrap3);
        }
    }

    /// <summary>
    /// 莱瓦汀：攻击力 +5。回合开始对自己和所有敌人施加 3 层烧伤。
    /// </summary>
    public class B_Matthias_Laevateinn : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.PlusStat.atk = 5;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.atk = 5;
        }

        public void Turn()
        {
            MatthiasUtil.RemoveStaleUnwraps(this.BChar, null);
            MatthiasUtil.BurnRoom(this.BChar, 3, 0);
        }
    }

    /// <summary>
    /// 中指-仇怨纹身：每层提高嘲讽和三种抵抗。
    /// </summary>
    public class B_Matthias_Tattoo : Buff
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.Apply();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Apply();
        }

        private void Apply()
        {
            int stacks = this.StackNum;
            this.PlusStat.AggroPer = 20 * stacks;
            this.PlusStat.RES_CC = 10 * stacks;
            this.PlusStat.RES_DEBUFF = 10 * stacks;
            this.PlusStat.RES_DOT = 10 * stacks;
        }
    }

    /// <summary>
    /// 发怒：弱嘲讽，把攻击引向施加者。
    /// </summary>
    public class B_Matthias_Anger : B_Taunt
    {
        public override void Init()
        {
            base.Init();
        }
    }

    /// <summary>
    /// 易损：每层受到的伤害 +10%。
    /// </summary>
    public class B_Matthias_Fragile : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.DMGTaken = 10f * this.StackNum;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.DMGTaken = 10f * this.StackNum;
        }
    }

    /// <summary>
    /// 仔细看好，闺女：造成伤害加层，受到伤害减层。
    /// </summary>
    public class B_Matthias_Watch : Buff, IP_SkillUse_Target, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 10 * this.StackNum;
            this.PlusStat.DMGTaken = -5f * this.StackNum;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.AggroPer = 10 * this.StackNum;
            this.PlusStat.DMGTaken = -5f * this.StackNum;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG <= 0 || SP == null || SP.SkillData == null || SP.SkillData.Master != this.BChar)
            {
                return;
            }
            int remain = 3;
            if (this.StackInfo != null && this.StackInfo.Count > 0)
            {
                remain = this.StackInfo[0].RemainTime;
            }
            this.BChar.BuffAdd(ModItemKeys.Buff_B_Matthias_Watch, this.BChar, false, 0, false, remain, false);
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg <= 0 || this.StackNum <= 0)
            {
                return;
            }
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            this.SelfStackDestroy();
        }
    }

    /// <summary>
    /// 为了家人：攻击力 +25%。
    /// </summary>
    public class B_Matthias_Family : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 25;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusPerStat.Damage = 25;
        }
    }

    /// <summary>
    /// 过人的毅力：嘲讽大幅提高，受到的正伤害变为 1。
    /// </summary>
    public class B_Matthias_Guts : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 100;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.AggroPer = 100;
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Dmg > 0)
            {
                return 1;
            }
            return Dmg;
        }
    }
}
