using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 滚开！：加速弹不足 5 层时补到 5 层。闪避由技能效果施加。
    /// </summary>
    public class S_Valentina_8 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            int current = bullet != null && !bullet.DestroyBuff ? bullet.StackNum : 0;
            for (int i = current; i < 5; i++)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Bullet, this.BChar, false, 0, false, -1, false);
            }
            if (current < 5)
            {
                ValentinaAudio.Play(ValentinaAudio.Reload);
            }
        }
    }
}
