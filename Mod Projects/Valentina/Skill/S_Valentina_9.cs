using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 预知：打出时装填并获得呼吸法，倒计时期间闪避一次。
    /// </summary>
    public class S_Valentina_9 : Skill_Extended, IP_SkillCastingStart
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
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
            for (int i = 0; i < 2; i++)
            {
                this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, -1, false);
            }
            if (this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Foresight, false) == null)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_Valentina_Foresight, this.BChar, false, 0, false, -1, false);
            }
            B_Valentina_Foresight foresight = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Foresight, false) as B_Valentina_Foresight;
            if (foresight != null)
            {
                foresight.CancelCast = true;
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Buff left = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Foresight, false);
            if (left != null)
            {
                left.SelfDestroy(false);
            }
        }
    }
}
