using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace Valentina
{
    /// <summary>
    /// 处置：按速度追加攻击，最后一击在半血以下再加一段攻击力的 100%。
    /// </summary>
    public class S_Valentina_2 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (SkillD != null && !SkillD.PlusHit && !SkillD.FreeUse)
            {
                ValentinaAudio.Play(ValentinaAudio.Dispose);
            }
            if (Targets == null || Targets.Count == 0 || BattleSystem.instance == null)
            {
                return;
            }
            BattleChar target = Targets[0];
            int speed = this.BChar.GetStat.spd;
            if (speed < 0)
            {
                speed = 0;
            }
            List<bool> bursts = new List<bool>();
            bool spent = false;
            for (int i = 0; i < speed; i++)
            {
                Buff bullet = this.BChar.BuffReturn(ModItemKeys.Buff_B_Valentina_Bullet, false);
                bool burst = bullet != null && !bullet.DestroyBuff && bullet.StackNum > 0;
                if (burst)
                {
                    bullet.SelfStackDestroy();
                    this.BChar.BuffAdd(FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Breath, this.BChar, false, 0, false, 1, false);
                    spent = true;
                }
                bursts.Add(burst);
            }
            if (spent)
            {
                ValentinaAudio.Play(ValentinaAudio.Spend);
            }
            BattleSystem.DelayInputAfter(this.Follow(target, bursts));
        }

        public override string DescExtended(string desc)
        {
            int atk = (int)this.BChar.GetStat.atk;
            return base.DescExtended(desc)
                .Replace("&a", ((int)(atk * 0.33f)).ToString())
                .Replace("&b", atk.ToString());
        }

        private IEnumerator Follow(BattleChar target, List<bool> bursts)
        {
            for (int i = 0; i < bursts.Count; i++)
            {
                if (bursts[i])
                {
                    yield return BattleSystem.instance.StartCoroutine(FeiyapLib.TremorBuff.PlayAll(target, this.BChar));
                }
                yield return BattleSystem.instance.StartCoroutine(this.Swing(target, ModItemKeys.Skill_S_Valentina_Plus33));
            }
            if (target == null || target.IsDead)
            {
                yield break;
            }
            bool low = target.HP * 2 < target.GetStat.maxhp;
            yield return BattleSystem.instance.StartCoroutine(this.Swing(target, low ? ModItemKeys.Skill_S_Valentina_Plus200 : ModItemKeys.Skill_S_Valentina_Plus100));
        }

        private IEnumerator Swing(BattleChar target, string key)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (target == null || target.IsDead || this.BChar == null || BattleSystem.instance == null)
            {
                yield break;
            }
            Skill skill = Skill.TempSkill(key, this.BChar, this.BChar.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.NotCount = true;
            this.BChar.ParticleOut(skill, target);
            yield return null;
            while (BattleSystem.instance != null && (BattleSystem.instance.Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0))
            {
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
}
