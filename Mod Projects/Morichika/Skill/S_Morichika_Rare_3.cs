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

namespace Morichika
{
    /// <summary>
    /// 无理由退换
    /// 这个技能握在手中时，每次使用其他技能会使这个技能费用降低 1 点，同时此技能的 X 回合后弃牌的回合计数将减少 1 。
    /// 使用时，展示目标在本场战斗中使用过的所有非放逐技能。选择其中 4 个，在手中生成其复制，附带放逐。
    /// 若这个技能在费用为 0 时使用，还会使那些技能费用变为 0 。
    /// </summary>
    public class S_Morichika_Rare_3 : Skill_Extended, IP_SkillUse_Team
    {
        public void SkillUseTeam(Skill skill)
        {
            if (BattleSystem.instance == null || this.MySkill == null || skill == null)
            {
                return;
            }
            if (skill == this.MySkill || skill.PlusHit)
            {
                return;
            }
            if (BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
            {
                this.APChange--;
                this.MySkill.DeleteCheck();
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (Targets == null || Targets.Count == 0 || Targets[0] == null)
            {
                return;
            }

            BattleChar target = Targets[0];
            bool isZeroCost = SkillD.AP <= 0;

            List<Skill> usedSkills = BattleSystem.instance.BattleLogs.getSkills(
                (BattleLog log) => log != null && log.WhoUse == target,
                (Skill s) => s != null && !s.isExcept && s != this.MySkill,
                -1);

            if (usedSkills == null || usedSkills.Count == 0)
            {
                return;
            }

            List<Skill> candidates = new List<Skill>();
            foreach (Skill sk in usedSkills)
            {
                if (sk != null)
                {
                    Skill candidate = MorichikaSkillClone.SafePerfectClone(sk, target);
                    if (candidate != null)
                    {
                        candidates.Add(candidate);
                    }
                }
            }

            BattleSystem.instance.EffectDelays.Enqueue(this.ReturnSelectRoutine(candidates, target, isZeroCost));
        }

        private IEnumerator ReturnSelectRoutine(List<Skill> candidates, BattleChar target, bool isZeroCost)
        {
            int pickTotal = Math.Min(4, candidates.Count);
            for (int i = 0; i < pickTotal; i++)
            {
                if (candidates.Count == 0)
                {
                    break;
                }

                Skill chosen = null;
                yield return BattleSystem.instance.StartCoroutine(
                    BattleSystem.I_OtherSkillSelect(
                        new List<Skill>(candidates),
                        delegate (SkillButton btn)
                        {
                            if (btn != null)
                            {
                                chosen = btn.Myskill;
                            }
                        },
                        string.Format(ModLocalization.MorichikaSelectReturnSkill, i + 1, pickTotal),
                        false,
                        true,
                        true,
                        false,
                        true));

                if (chosen != null)
                {
                    candidates.Remove(chosen);
                    Skill copy = MorichikaSkillClone.SafePerfectClone(chosen, target);
                    if (copy != null)
                    {
                        copy.isExcept = true;
                        if (isZeroCost)
                        {
                            copy.ExtendedAdd(new SE_Morichika_SetZeroCost());
                        }
                        BattleSystem.instance.AllyTeam.Add(copy, true);
                    }
                    yield return null;
                }
            }
        }
    }
}
