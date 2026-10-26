using System.Collections.Generic;
using ChronoArkMod.Template;

namespace FeiyapDestination
{
    /// <summary>
    /// 残心斩：无法打出伤害技能；闪避/受伤获得剑圣心；下回合给枯山水后消失；濒死抵抗。
    /// </summary>
    public class B_FeiyapDestination_Zanxin : Buff, IP_PlayerTurn, IP_DeadResist, IP_DamageTake, IP_Dodge, IP_Hit
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = -50f;
            this.PlusStat.dod = 50f;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.PlusStat.def = -50f;
            this.PlusStat.dod = 50f;
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            List<Skill> skills = BattleSystem.instance.AllyTeam.Skills;
            if (skills == null)
            {
                return;
            }
            for (int i = 0; i < skills.Count; i++)
            {
                Skill s = skills[i];
                if (s != null && s.Master == this.BChar && s.IsDamage)
                {
                    s.NotAvailable = true;
                }
            }
        }

        public void Turn()
        {
            SkillUtil.AddKushanshuiToHand(this.BChar);
            this.SelfDestroy();
        }

        public bool DeadResist()
        {
            return true;
        }

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg > 0)
            {
                SkillUtil.GainKenshin(this.BChar, 1, 2);
            }
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg > 0)
            {
                SkillUtil.GainKenshin(this.BChar, 1, 2);
            }
        }

        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar)
            {
                SkillUtil.GainKenshin(this.BChar, 1, 2);
            }
        }
    }
}
