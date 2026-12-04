using System.Collections.Generic;
using ChronoArkMod.Template;

namespace Valentina
{
    /// <summary>
    /// 心-不光彩：无法行动时也能打出，打出后解除自身的干扰减益。增益由技能效果施加。
    /// </summary>
    public class S_Valentina_Rare_2 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.CanUseStun = true;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar == null)
            {
                return;
            }
            List<Buff> crowd = this.BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, false);
            if (crowd == null)
            {
                return;
            }
            List<Buff> remove = new List<Buff>();
            foreach (Buff buff in crowd)
            {
                if (buff == null || buff.DestroyBuff || buff.BuffData == null || buff.BuffData.Cantdisable || buff.BuffData.Hide)
                {
                    continue;
                }
                remove.Add(buff);
            }
            foreach (Buff buff in remove)
            {
                buff.SelfDestroy(false);
            }
        }
    }
}
