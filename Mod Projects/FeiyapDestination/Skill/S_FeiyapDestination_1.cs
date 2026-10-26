using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapDestination
{
    /// <summary>
    /// 乱江山：施加剑痕；暴击或完全真法力时追加斩击。
    /// </summary>
    public class S_FeiyapDestination_1 : Skill_Extended, IP_SkillUse_Target, IPreferTrueAp
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || SP == null || SP.SkillData == null || SP.SkillData.PlusHit)
            {
                return;
            }
            if (SP.SkillData.MySkill == null
                || SP.SkillData.MySkill.KeyID != ModItemKeys.Skill_S_FeiyapDestination_1)
            {
                return;
            }
            if (Cri || TrueAp.LastFullyTrue)
            {
                BattleSystem.DelayInput(this.CoSlash(hit));
            }
        }

        private IEnumerator CoSlash(BattleChar hit)
        {
            yield return new WaitForSecondsRealtime(0.12f);
            if (hit == null || hit.IsDead || this.BChar == null || this.BChar.IsDead)
            {
                yield break;
            }
            Skill slash = Skill.TempSkill(ModItemKeys.Skill_S_FeiyapDestination_1, this.BChar, this.BChar.MyTeam);
            slash.PlusHit = true;
            slash.FreeUse = true;
            this.BChar.ParticleOut(slash, hit);
            SkillUtil.ApplyPozhan(hit, this.BChar, 1);
            SkillUtil.TearWounds(this.BChar, hit);
            yield break;
        }

        public override string DescExtended(string desc)
        {
            int a = SkillUtil.AtkPer(this.BChar, 0.8f);
            return base.DescExtended(desc)
                .Replace("&a", a.ToString())
                .Replace("(攻击力的80%)", "<color=#FF7A33>(攻击力的80%)</color>")
                .Replace("（攻击力的80%）", "<color=#FF7A33>(攻击力的80%)</color>");
        }
    }
}
