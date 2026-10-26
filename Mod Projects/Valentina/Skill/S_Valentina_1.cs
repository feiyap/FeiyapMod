using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;

namespace Valentina
{
    /// <summary>
    /// 尖端打击：按已有减益加伤，两段加速弹效果分开消耗。
    /// </summary>
    public class S_Valentina_1 : Skill_Extended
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
            int debuffs = 0;
            if (target.Buffs != null)
            {
                foreach (Buff buff in target.Buffs)
                {
                    if (buff != null && !buff.DestroyBuff && buff.BuffData != null && buff.BuffData.Debuff)
                    {
                        debuffs++;
                    }
                }
            }
            this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.1f * debuffs);
            bool spent = false;
            if (this.SpendBullet())
            {
                spent = true;
                this.Push(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, 2);
                this.Push(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Tremor, 2);
            }
            if (this.SpendBullet())
            {
                spent = true;
                BattleSystem.DelayInputAfter(FeiyapLib.TremorBuff.PlayAll(target, this.BChar));
            }
            if (spent)
            {
                ValentinaAudio.Play(ValentinaAudio.Spend);
            }
        }

        public override string DescExtended(string desc)
        {
            int each = (int)(this.BChar.GetStat.atk * 0.1f);
            return base.DescExtended(desc).Replace("&a", each.ToString());
        }

        private bool SpendBullet()
        {
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            if (bullet == null || bullet.DestroyBuff || bullet.StackNum <= 0)
            {
                return false;
            }
            bullet.SelfStackDestroy();
            this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, 1, false);
            return true;
        }

        private void Push(string key, int stacks)
        {
            if (this.TargetBuff == null)
            {
                return;
            }
            for (int i = 0; i < stacks; i++)
            {
                BuffTag tag = new BuffTag();
                tag.BuffData = new GDEBuffData(key);
                tag.User = this.BChar;
                this.TargetBuff.Add(tag);
            }
        }

    }
}
