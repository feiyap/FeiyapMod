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
    /// 伪作神器
    /// 选择并丢弃手中的 3 个技能。
    /// 那之后，生成手牌最上方的 3 个技能的完美复制，附带放逐。
    /// </summary>
    public class S_Morichika_6 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.EffectDelays.Enqueue(this.DiscardAndCopyRoutine());
        }

        private IEnumerator DiscardAndCopyRoutine()
        {
            HashSet<Skill> discarded = new HashSet<Skill>();
            for (int i = 0; i < 3; i++)
            {
                List<Skill> hand = BattleSystem.instance.AllyTeam.Skills
                    .Where(s => s != null && s != this.MySkill && !discarded.Contains(s) && (s.MyButton == null || !s.MyButton.IsNowCasting))
                    .ToList();

                if (hand.Count == 0)
                {
                    break;
                }

                Skill chosen = null;
                yield return BattleSystem.instance.StartCoroutine(
                    BattleSystem.I_OtherSkillSelect(
                        hand,
                        delegate (SkillButton btn)
                        {
                            if (btn != null)
                            {
                                chosen = btn.Myskill;
                            }
                        },
                        string.Format(ModLocalization.SelectDiscardHand, i + 1),
                        false,
                        true,
                        true,
                        false,
                        true));

                if (chosen != null)
                {
                    discarded.Add(chosen);
                    chosen.Delete(false);
                    yield return null;
                }
            }

            List<Skill> remainingHand = BattleSystem.instance.AllyTeam.Skills
                .Where(s => s != null && s != this.MySkill && !discarded.Contains(s) && (s.MyButton == null || !s.MyButton.IsNowCasting))
                .Take(3)
                .ToList();

            foreach (Skill src in remainingHand)
            {
                Skill copy = src.CloneSkill(true, src.Master, null, true);
                copy.isExcept = true;
                BattleSystem.instance.AllyTeam.Add(copy, true);
            }
        }
    }
}
