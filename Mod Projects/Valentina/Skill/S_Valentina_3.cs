using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 解兔：把震颤换成灼热后引爆。
    /// </summary>
    public class S_Valentina_3 : Skill_Extended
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
            BattleSystem.DelayInputAfter(FeiyapLib.TremorBuff.PlayAll(target, this.BChar));
        }
    }
}
