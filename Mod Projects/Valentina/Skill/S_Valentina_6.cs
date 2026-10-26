using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 我很乐意用这颗子弹将你洞穿：费用随加速弹降低，打出后耗尽弹药并追加攻击。
    /// </summary>
    public class S_Valentina_6 : Skill_Extended
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
            int bullets = bullet != null && !bullet.DestroyBuff ? bullet.StackNum : 0;
            this.APChange = -Math.Min(3, bullets);
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            ValentinaAudio.PlayAttack(SkillD);
            if (Targets == null || Targets.Count == 0 || BattleSystem.instance == null)
            {
                return;
            }
            int spent = 0;
            while (true)
            {
                Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
                if (bullet == null || bullet.DestroyBuff || bullet.StackNum <= 0)
                {
                    break;
                }
                bullet.SelfStackDestroy();
                this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, 1, false);
                spent++;
            }
            if (spent > 0)
            {
                ValentinaAudio.Play(ValentinaAudio.Spend);
            }
            BattleSystem.DelayInputAfter(this.Shots(Targets[0], spent));
        }

        public override string DescExtended(string desc)
        {
            int each = (int)(this.BChar.GetStat.atk * 0.33f);
            return base.DescExtended(desc).Replace("&a", each.ToString());
        }

        private IEnumerator Shots(BattleChar target, int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return new WaitForSecondsRealtime(0.2f);
                if (target == null || target.IsDead || this.BChar == null || BattleSystem.instance == null)
                {
                    yield break;
                }
                Skill plus = Skill.TempSkill(ModItemKeys.Skill_S_Valentina_Plus33, this.BChar, this.BChar.MyTeam);
                plus.PlusHit = true;
                plus.FreeUse = true;
                plus.NotCount = true;
                this.BChar.ParticleOut(plus, target);
                yield return null;
                while (BattleSystem.instance != null && (BattleSystem.instance.Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0))
                {
                    yield return new WaitForSeconds(0.05f);
                }
            }
        }
    }
}
