using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapDestination
{
    /// <summary>
    /// 花鸟风月：四连击，治疗伤害的 25%，撕裂；完全真法力时每击驱散 1 减益。
    /// </summary>
    public class S_FeiyapDestination_2 : Skill_Extended, IP_SkillUse_Target, IPreferTrueAp
    {
        private int _healed;

        public override void Init()
        {
            base.Init();
            // 手牌技能默认会进全局 IReturn；必须 OnePassive，否则枯山水等也会触发吸血
            this.OnePassive = true;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this._healed = 0;
            if (Targets == null || Targets.Count == 0)
            {
                return;
            }
            BattleChar target = Targets[0];
            for (int i = 1; i < 4; i++)
            {
                BattleSystem.DelayInput(this.CoHit(target));
            }
        }

        private IEnumerator CoHit(BattleChar target)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (target == null || target.IsDead || this.BChar == null || this.BChar.IsDead)
            {
                yield break;
            }
            Skill hit = Skill.TempSkill(ModItemKeys.Skill_S_FeiyapDestination_2, this.BChar, this.BChar.MyTeam);
            hit.PlusHit = true;
            hit.FreeUse = true;
            this.BChar.ParticleOut(hit, target);
            yield break;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || DMG <= 0 || SP == null || SP.SkillData == null)
            {
                return;
            }
            // 仅响应本技能本体（含追加击）
            if (SP.SkillData.MySkill == null
                || SP.SkillData.MySkill.KeyID != ModItemKeys.Skill_S_FeiyapDestination_2)
            {
                return;
            }
            int heal = (int)(DMG * 0.25f);
            if (heal > 0)
            {
                this.BChar.Heal(this.BChar, heal, false, false, null);
                this._healed += heal;
            }
            SkillUtil.TearWounds(this.BChar, hit);
            if (TrueAp.LastFullyTrue)
            {
                this.RemoveOneDebuff(this.BChar);
            }
            if (Cri)
            {
                TrueAp.ConvertNormalToTrue(1);
            }
        }

        private void RemoveOneDebuff(BattleChar bc)
        {
            if (bc == null || bc.Buffs == null)
            {
                return;
            }
            for (int i = 0; i < bc.Buffs.Count; i++)
            {
                Buff buff = bc.Buffs[i];
                if (buff != null && buff.BuffData != null && buff.BuffData.Debuff
                    && !buff.BuffData.Cantdisable && !buff.BuffData.Hide && !buff.DestroyBuff)
                {
                    bc.BuffRemove(buff.BuffData.Key, false);
                    return;
                }
            }
        }

    }
}
