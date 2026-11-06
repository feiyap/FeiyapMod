using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 预知的下一次闪避。来自预知牌时，闪避后结束倒计时并打出解兔。
    /// </summary>
    public class B_Valentina_Foresight : Buff, IP_Dodge
    {
        public bool CancelCast;

        public override void Init()
        {
            base.Init();
            this.PlusStat.PerfectDodge = true;
        }

        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char != this.BChar || ValentinaDodgePatch.FromAlly(this.BChar, SP))
            {
                return;
            }
            ValentinaAudio.Play(ValentinaAudio.Dodge);
            BattleChar attacker = SP != null && SP.SkillData != null ? SP.SkillData.Master : null;
            bool cancel = this.CancelCast;
            this.SelfDestroy(false);
            if (attacker != null && !attacker.IsDead && attacker != this.BChar && BattleSystem.instance != null)
            {
                Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_Valentina_3, this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                skill.FreeUse = true;
                skill.NotCount = true;
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, attacker, false, false, false, null));
            }
            if (!cancel || BattleSystem.instance == null || BattleSystem.instance.ActWindow == null)
            {
                return;
            }
            this.Waste(BattleSystem.instance.CastSkills);
            this.Waste(BattleSystem.instance.SaveSkill);
        }

        private void Waste(List<CastingSkill> list)
        {
            if (list == null)
            {
                return;
            }
            List<CastingSkill> remove = new List<CastingSkill>();
            foreach (CastingSkill casting in list)
            {
                if (casting == null || casting.skill == null || casting.skill.Master != this.BChar || casting.skill.MySkill == null)
                {
                    continue;
                }
                if (casting.skill.MySkill.KeyID != ModItemKeys.Skill_S_Valentina_9)
                {
                    continue;
                }
                BattleSystem.instance.ActWindow.CastingWaste(casting);
                remove.Add(casting);
            }
            foreach (CastingSkill casting in remove)
            {
                BattleSystem.instance.CastSkills.Remove(casting);
                BattleSystem.instance.SaveSkill.Remove(casting);
            }
        }
    }
}
