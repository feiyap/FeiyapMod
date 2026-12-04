using ChronoArkMod.Template;
using GameDataEditor;
using UnityEngine;

namespace Callisto
{
    /// <summary>
    /// 以人体奏响的旋律。任意单位被施加流血时，超额治疗持有者。
    /// </summary>
    public class B_Callisto_Melody : Buff, IP_BuffAddAfter
    {
        public override string DescExtended()
        {
            BattleChar user = this.Usestate_L != null ? this.Usestate_L : this.BChar;
            return base.DescExtended().Replace("&a", CallistoUtil.RegPercent(user, 0.2f).ToString()).Replace("&user", UserName(user));
        }

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (addedbuff == null || addedbuff.BuffData == null || addedbuff.BuffData.Key != CallistoUtil.BleedKey)
            {
                return;
            }
            if (this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            BattleChar user = this.Usestate_L != null ? this.Usestate_L : this.BChar;
            CallistoUtil.HealFlat(this.BChar, user, CallistoUtil.RegPercent(user, 0.2f), true);
        }

        static string UserName(BattleChar user)
        {
            if (user == null || user.Info == null)
            {
                return "";
            }
            return user.Info.Name;
        }
    }

    /// <summary>
    /// 人体观剧。每层流血降低 10% 防御，受击掉 1 层。
    /// </summary>
    public class B_Callisto_Theater : Buff, IP_Hit
    {
        public override void Init()
        {
            base.Init();
            this.ApplyDefense();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.ApplyDefense();
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg <= 0 || this.StackNum <= 0)
            {
                return;
            }
            this.SelfStackDestroy();
        }

        void ApplyDefense()
        {
            int bleed = this.BChar != null ? CallistoUtil.Stacks(this.BChar, CallistoUtil.BleedKey) : 0;
            this.PlusStat.def = -10 * bleed;
        }
    }

    /// <summary>
    /// 作品名：提比娅。攻击技能施加流血时再加 2 层。
    /// </summary>
    public class B_Callisto_Artwork : Buff, IP_BuffAddAfter
    {
        static bool addingExtra;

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

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (addingExtra || !CallistoUtil.AttackApplying)
            {
                return;
            }
            if (BuffUser != this.BChar || addedbuff == null || addedbuff.BuffData == null)
            {
                return;
            }
            if (addedbuff.BuffData.Key != CallistoUtil.BleedKey || BuffTaker == null)
            {
                return;
            }
            addingExtra = true;
            try
            {
                CallistoUtil.AddBleed(BuffTaker, this.BChar, 2);
            }
            finally
            {
                addingExtra = false;
            }
        }
    }

    /// <summary>
    /// 活体材料（骨）。受伤时对攻击者施加 1 层流血。
    /// </summary>
    public class B_Callisto_Flesh : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = 10;
        }

        public override string DescExtended()
        {
            BattleChar user = this.Usestate_L != null ? this.Usestate_L : this.BChar;
            string name = user != null && user.Info != null ? user.Info.Name : "";
            return base.DescExtended().Replace("&user", name);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.def = 10;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg <= 0 || User == null || User.IsDead || User.Dummy)
            {
                return;
            }
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            BattleChar source = this.Usestate_L != null ? this.Usestate_L : this.BChar;
            CallistoUtil.AddBleed(User, source, 1);
        }
    }

    /// <summary>
    /// 材料脱落的伤口。说明里的治疗数字随治疗力变化。实际治疗由受伤观察处理。
    /// </summary>
    public class B_Callisto_Wound : Buff
    {
        public override string DescExtended()
        {
            BattleChar user = this.Usestate_L != null ? this.Usestate_L : this.BChar;
            return base.DescExtended().Replace("&a", CallistoUtil.RegPercent(user, 0.2f).ToString());
        }
    }

    /// <summary>
    /// 大师的批评。施加减益时回复 4 点体力并抽 1 张，最多 4 次。
    /// </summary>
    public class B_Callisto_Critique : Buff, IP_BuffAddAfter
    {
        public int Triggers;
        static bool busy;

        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (busy || this.Triggers >= 4)
            {
                return;
            }
            if (BuffUser != this.BChar || addedbuff == null || addedbuff.BuffData == null || !addedbuff.BuffData.Debuff)
            {
                return;
            }
            if (addedbuff == this)
            {
                return;
            }
            this.Triggers++;
            busy = true;
            try
            {
                if (this.BChar != null && !this.BChar.IsDead)
                {
                    this.BChar.Heal(this.BChar, 4f, false, false, null);
                }
                if (BattleSystem.instance != null)
                {
                    BattleSystem.instance.AllyTeam.Draw(1);
                }
            }
            finally
            {
                busy = false;
            }
        }
    }

    /// <summary>
    /// 超越人体。治疗量固定增加，痛苦伤害减半，回合结束解除干扰。
    /// </summary>
    public class B_Callisto_Transcend : Buff, IP_Heal_User, IP_HealChange, IP_DamageTakeChange, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.CantDisable = true;
            this.ApplyStats();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.ApplyStats();
        }

        public override string DescExtended()
        {
            int flat = this.BChar != null ? Mathf.Max(0, (int)(this.BChar.GetStat.maxhp * 0.1f)) : 0;
            return base.DescExtended().Replace("&a", flat.ToString());
        }

        public int Heal_User(BattleChar Target, int HealNum)
        {
            if (HealNum <= 0 || this.BChar == null)
            {
                return HealNum;
            }
            return HealNum + this.FlatHeal();
        }

        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (HealNum <= 0 || HealedChar != this.BChar || Healer == null || Healer == this.BChar || Healer.Dummy)
            {
                return;
            }
            HealNum += this.FlatHeal();
        }

        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (NODEF)
            {
                return Dmg / 2;
            }
            return Dmg;
        }

        public void TurnEnd()
        {
            if (this.BChar == null || this.BChar.Buffs == null)
            {
                return;
            }
            System.Collections.Generic.List<Buff> list = new System.Collections.Generic.List<Buff>();
            list.AddRange(this.BChar.Buffs);
            foreach (Buff buff in list)
            {
                if (buff == null || buff.DestroyBuff || buff.BuffData == null || !buff.BuffData.Debuff || buff.BuffData.Cantdisable || buff.BuffData.Hide)
                {
                    continue;
                }
                if (buff.BuffData.BuffTag != null && buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
                {
                    buff.SelfDestroy();
                }
            }
        }

        void ApplyStats()
        {
            this.PlusPerStat.MaxHP = 50;
            this.PlusPerStat.Damage = -50;
        }

        int FlatHeal()
        {
            if (this.BChar == null)
            {
                return 0;
            }
            return Mathf.Max(0, (int)(this.BChar.GetStat.maxhp * 0.1f));
        }
    }

    /// <summary>
    /// 挂在敌人身上，把痛苦伤害告诉卡利斯托。隐藏，避免被当成队员获得的增益。
    /// </summary>
    public class B_Callisto_PainWatch : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.IsHide = true;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            if (this.BChar != null && this.BChar.Info != null && this.BChar.Info.Ally)
            {
                return;
            }
            CallistoUtil.OnEnemyPain(this.Usestate_L, User, Dmg, Pain, NOEFFECT);
        }
    }

    /// <summary>
    /// 挂在调查员身上。材料脱落的伤口存在时，受伤会消耗材料并治疗。
    /// </summary>
    public class B_Callisto_HurtWatch : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.IsHide = true;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool Pain, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg <= 0 || this.BChar == null)
            {
                return;
            }
            if (Target != null && Target != this.BChar)
            {
                return;
            }
            BattleChar owner = this.Usestate_L;
            if (owner == null || owner.IsDead || !CallistoUtil.Has(owner, ModItemKeys.Buff_B_Callisto_Wound))
            {
                return;
            }
            if (CallistoUtil.Stacks(owner, ModItemKeys.Buff_B_Callisto_Material) < 1)
            {
                return;
            }
            CallistoUtil.ConsumeMaterial(owner, 1);
            CallistoUtil.HealFlat(this.BChar, owner, CallistoUtil.RegPercent(owner, 0.4f), false);
        }
    }
}
