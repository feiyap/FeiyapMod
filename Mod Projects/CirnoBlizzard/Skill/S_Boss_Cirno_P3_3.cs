using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;

namespace CirnoBlizzard
{
    /// <summary>
    /// 狂冬暴风雪
    /// 选择最左侧或最右侧的调查员承受这个技能。
    /// 释放之后，向右侧或左侧依次释放三次，但造成的伤害逐次降低25%。
    /// 只对前两个目标施加“疯狂之冬”。
    /// </summary>
    public class S_Boss_Cirno_P3_3 : Skill_Extended, IP_TargetAI
    {
        public bool IsFollowUp;
        public int StepIndex;
        public bool FromLeft = true;

        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> alive = BattleSystem.instance.AllyTeam.AliveChars;
            if (alive == null || alive.Count == 0)
            {
                return new List<BattleChar>();
            }
            if (alive.Count == 1)
            {
                this.FromLeft = true;
                return new List<BattleChar> { alive[0] };
            }

            // 随机选择最左侧或最右侧的存活调查员
            this.FromLeft = RandomManager.RandomInt(MyBchar.GetRandomClass().Target, 0, 2) == 0;
            BattleChar first = this.FromLeft ? alive[0] : alive[alive.Count - 1];
            return new List<BattleChar> { first };
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (this.IsFollowUp)
            {
                return;
            }

            // 依据首目标位置确定扫射方向
            List<BattleChar> alive = BattleSystem.instance.AllyTeam.AliveChars;
            if (alive == null || alive.Count == 0)
            {
                return;
            }

            bool sweepFromLeft = this.FromLeft;
            if (Targets != null && Targets.Count > 0)
            {
                if (Targets[0] == alive[0])
                {
                    sweepFromLeft = true;
                }
                else if (Targets[0] == alive[alive.Count - 1])
                {
                    sweepFromLeft = false;
                }
            }

            // 缓存后续 3 次攻击对应的目标序列
            List<BattleChar> followTargets = new List<BattleChar>();
            for (int step = 1; step <= 3; step++)
            {
                int idx = sweepFromLeft ? step : (alive.Count - 1 - step);
                if (idx >= 0 && idx < alive.Count)
                {
                    followTargets.Add(alive[idx]);
                }
                else
                {
                    followTargets.Add(null);
                }
            }

            BattleSystem.DelayInputAfter(this.FollowUpCo(followTargets));
        }

        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            // 仅对前两个目标（StepIndex 0 与 1）施加“疯狂之冬”，且在伤害结算后再挂避免当次自爆
            if (this.StepIndex <= 1 && hit != null && !hit.IsDead)
            {
                hit.BuffAdd("B_Boss_Cirno_P3_3", this.BChar, false, 0, false, -1, false);
            }
        }

        private IEnumerator FollowUpCo(List<BattleChar> followTargets)
        {
            for (int i = 0; i < followTargets.Count; i++)
            {
                if (this.BChar == null || this.BChar.IsDead)
                {
                    yield break;
                }

                BattleChar target = followTargets[i];
                if (target == null || target.IsDead)
                {
                    continue;
                }

                int step = i + 1; // 1 -> -25%, 2 -> -50%, 3 -> -75%
                yield return new WaitForSeconds(0.22f);

                Skill followSkill = Skill.TempSkill("S_Boss_Cirno_P3_3", this.BChar, this.BChar.MyTeam);
                followSkill.PlusHit = true;
                followSkill.FreeUse = true;

                S_Boss_Cirno_P3_3 ext = followSkill.AllExtendeds.OfType<S_Boss_Cirno_P3_3>().FirstOrDefault();
                if (ext != null)
                {
                    ext.IsFollowUp = true;
                    ext.StepIndex = step;
                    ext.PlusSkillPerFinal.Damage = -25 * step;
                }

                this.BChar.ParticleOut(this.MySkill, followSkill, target);
            }
        }
    }
}
