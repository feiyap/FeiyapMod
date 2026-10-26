using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 狩猎目标：只提高来自瓦伦希娜的伤害。死亡时从弃牌库或牌库抽回狩猎开始。
    /// </summary>
    public class B_Valentina_Prey : Buff, IP_DamageChange, IP_DeadAfter
    {
        public override string DescExtended()
        {
            string user = this.Usestate_L != null && this.Usestate_L.Info != null ? this.Usestate_L.Info.Name : "";
            return base.DescExtended().Replace("&user", user);
        }

        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (View || SkillD == null || Target != this.BChar || Damage <= 0)
            {
                return Damage;
            }
            if (SkillD.Master != null && SkillD.Master == this.Usestate_L)
            {
                return (int)(Damage * 1.15f);
            }
            return Damage;
        }

        public void DeadAfter()
        {
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            BattleTeam team = BattleSystem.instance.AllyTeam;
            if (this.TakeBack(team.Skills_UsedDeck))
            {
                return;
            }
            this.TakeBack(team.Skills_Deck);
        }

        private bool TakeBack(List<Skill> pile)
        {
            if (pile == null)
            {
                return false;
            }
            foreach (Skill skill in pile)
            {
                if (skill == null || skill.MySkill == null || skill.MySkill.KeyID != ModItemKeys.Skill_S_Valentina_7)
                {
                    continue;
                }
                BattleSystem.instance.AllyTeam.ForceDrawF(skill);
                return true;
            }
            return false;
        }
    }
}
