using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 解象：最多消耗 3 发加速弹，每发追加 2 层烧伤和 2 层震颤。
    /// </summary>
    public class S_Valentina_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            ValentinaAudio.PlayAttack(SkillD);
            if (Targets == null || Targets.Count == 0 || BattleSystem.instance == null)
            {
                return;
            }
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            int have = bullet != null && !bullet.DestroyBuff ? bullet.StackNum : 0;
            int count = have > 3 ? 3 : have;
            if (count <= 0)
            {
                return;
            }
            BattleSystem.DelayInputAfter(this.Spend(Targets[0], count));
        }

        private IEnumerator Spend(BattleChar target, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (i > 0)
                {
                    yield return new WaitForSecondsRealtime(0.2f);
                }
                if (target == null || target.IsDead || this.BChar == null)
                {
                    yield break;
                }
                Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
                if (bullet == null || bullet.DestroyBuff || bullet.StackNum <= 0)
                {
                    yield break;
                }
                bullet.SelfStackDestroy();
                this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, -1, false);
                ValentinaAudio.Play(ValentinaAudio.Spend);
                for (int n = 0; n < 2; n++)
                {
                    target.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, this.BChar, false, 0, false, -1, false);
                    target.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Tremor, this.BChar, false, 0, false, -1, false);
                }
            }
        }
    }
}
