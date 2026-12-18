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
            for (int i = 0; i < 3; i++)
            {
                List<Skill> hand = BattleSystem.instance.AllyTeam.Skills
                    .Where(s => s != null && s != this.MySkill && (s.MyButton == null || !s.MyButton.IsNowCasting))
                    .ToList();

                if (hand.Count == 0)
                {
                    break;
                }

                // 弹窗会覆写传入 Skill 的 MyButton，使用克隆体展示并映射回原手牌，避免破坏原手牌按钮引用导致 Delete(false) 失效
                Dictionary<Skill, Skill> previewToReal = new Dictionary<Skill, Skill>();
                List<Skill> previewList = new List<Skill>();
                foreach (Skill realSkill in hand)
                {
                    Skill preview = MorichikaSkillClone.SafePerfectClone(realSkill, realSkill.Master);
                    if (preview != null)
                    {
                        previewToReal[preview] = realSkill;
                        previewList.Add(preview);
                    }
                }

                if (previewList.Count == 0)
                {
                    break;
                }

                Skill chosen = null;
                yield return BattleSystem.instance.StartCoroutine(
                    BattleSystem.I_OtherSkillSelect(
                        previewList,
                        delegate (SkillButton btn)
                        {
                            if (btn != null && btn.Myskill != null && previewToReal.TryGetValue(btn.Myskill, out Skill real))
                            {
                                chosen = real;
                            }
                        },
                        string.Format(ModLocalization.MorichikaSelectDiscardHand, i + 1),
                        false,
                        true,
                        true,
                        false,
                        true));

                if (chosen != null)
                {
                    if (chosen.MyButton != null)
                    {
                        try
                        {
                            chosen.Delete(false);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogWarning("[Morichika] S_Morichika_6 Delete(false) failed: " + ex);
                        }
                    }

                    // 兜底：若目标无按钮或 Delete(false) 异常未移除，避免调用会空引用 MyButton 的 DeleteData(false)
                    if (BattleSystem.instance.AllyTeam.Skills.Contains(chosen))
                    {
                        BattleSystem.instance.AllyTeam.Skills.Remove(chosen);
                        if (!chosen.isExcept)
                        {
                            try
                            {
                                Skill reset = chosen.ExtendedDelete();
                                if (reset != null)
                                {
                                    BattleSystem.instance.AllyTeam.Skills_UsedDeck.Insert(0, reset);
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.LogWarning("[Morichika] S_Morichika_6 fallback discard reset failed: " + ex);
                            }
                        }
                    }
                    yield return null;
                }
            }

            List<Skill> remainingHand = BattleSystem.instance.AllyTeam.Skills
                .Where(s => s != null && s != this.MySkill && (s.MyButton == null || !s.MyButton.IsNowCasting))
                .Take(3)
                .ToList();

            foreach (Skill src in remainingHand)
            {
                try
                {
                    Skill copy = MorichikaSkillClone.SafePerfectClone(src, src.Master);
                    if (copy != null)
                    {
                        copy.isExcept = true;
                        BattleSystem.instance.AllyTeam.Add(copy, true);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[Morichika] S_Morichika_6 failed to copy skill: " + ex);
                }
            }
        }
    }
}
