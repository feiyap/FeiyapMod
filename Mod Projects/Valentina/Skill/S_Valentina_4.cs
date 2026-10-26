using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 解鹿：固定的烧伤、震颤和呼吸法由技能效果施加。暴击的额外层数在命中后补上。
    /// </summary>
    public class S_Valentina_4 : Skill_Extended, IP_SkillUse_Target
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            ValentinaAudio.PlayAttack(SkillD);
            if (Targets == null || Targets.Count == 0)
            {
                return;
            }
            BattleChar target = Targets[0];
            FeiyapLib.TremorBuff.Convert(target, this.BChar, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_TremorHeat);
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || !Cri)
            {
                return;
            }
            hit.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, this.BChar, false, 0, false, 1, false);
            hit.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Tremor, this.BChar, false, 0, false, 1, false);
            BattleSystem.DelayInputAfter(FeiyapLib.TremorBuff.PlayAll(hit, this.BChar));
        }
    }
}
