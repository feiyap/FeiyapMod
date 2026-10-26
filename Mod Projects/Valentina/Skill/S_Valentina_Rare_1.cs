using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 把你们统统解体！：消耗 1 发加速弹，生成一张 0 费复制。
    /// </summary>
    public class S_Valentina_Rare_1 : Skill_Extended
    {
        public bool ZeroCost;

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.ZeroCost)
            {
                this.APChange = -1;
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            ValentinaAudio.PlayAttack(SkillD);
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            if (bullet == null || bullet.DestroyBuff || bullet.StackNum <= 0 || this.BChar.MyTeam == null)
            {
                return;
            }
            bullet.SelfStackDestroy();
            this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, 1, false);
            ValentinaAudio.Play(ValentinaAudio.Spend);
            Skill copy = Skill.TempSkill(ModItemKeys.Skill_S_Valentina_Rare_1, this.BChar, this.BChar.MyTeam);
            copy.NotCount = true;
            copy.AutoDelete = 1;
            copy.isExcept = true;
            S_Valentina_Rare_1 extended = copy.ExtendedFind("Valentina.S_Valentina_Rare_1", true) as S_Valentina_Rare_1;
            if (extended != null)
            {
                extended.ZeroCost = true;
            }
            copy.APChange = -1;
            this.BChar.MyTeam.Add(copy, true);
        }
    }
}
