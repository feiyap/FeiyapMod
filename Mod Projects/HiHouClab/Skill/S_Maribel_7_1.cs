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
namespace HiHouClab
{
	/// <summary>
	/// 立即释放
	/// - 选择 1 个倒计时中的技能，使其立即释放。
	/// </summary>
    public class S_Maribel_7_1:Skill_Extended
    {

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            List<Skill> list = new List<Skill>();

            foreach (CastingSkill cs in BattleSystem.instance.CastSkills)
            {
                if (!cs.skill.MySkill.Rare)
                {
                    Skill skill = cs.skill.CloneSkill(true, null, null, false);
                    list.Add(skill);
                }
            }
            foreach (CastingSkill cs in BattleSystem.instance.SaveSkill)
            {
                if (!cs.skill.MySkill.Rare)
                {
                    Skill skill = cs.skill.CloneSkill(true, null, null, false);
                    list.Add(skill);
                }
            }

            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del), ScriptLocalization.System_SkillSelect.EffectSelect, false, true, true, false, true));
        }

        public void Del(SkillButton Mybutton)
        {
            if (Mybutton == null || Mybutton.Myskill == null || BattleSystem.instance == null)
            {
                return;
            }
            int targetSeed = Mybutton.Myskill.CharinfoSkilldata.Seed;
            List<CastingSkill> matchedCast = BattleSystem.instance.CastSkills
                .Where((CastingSkill cs) => cs != null && cs.skill != null && cs.skill.CharinfoSkilldata.Seed == targetSeed)
                .ToList();
            List<CastingSkill> matchedSave = BattleSystem.instance.SaveSkill
                .Where((CastingSkill cs) => cs != null && cs.skill != null && cs.skill.CharinfoSkilldata.Seed == targetSeed)
                .ToList();

            foreach (CastingSkill cs in matchedCast)
            {
                TriggerImmediateRelease(cs, Mybutton.Myskill, BattleSystem.instance.CastSkills);
            }
            foreach (CastingSkill cs in matchedSave)
            {
                TriggerImmediateRelease(cs, Mybutton.Myskill, BattleSystem.instance.SaveSkill);
            }
        }

        private static void TriggerImmediateRelease(CastingSkill cs, Skill selectedSkill, List<CastingSkill> sourceList)
        {
            BattleSystem.instance.ActWindow.CastingWaste(cs);
            sourceList.Remove(cs);
            // 通知倒计时技能离场，便于八云紫等依赖离场/倒计时监听的模组正确清理状态
            if (cs.skill != null && cs.skill.AllExtendeds != null)
            {
                foreach (Skill_Extended ex in cs.skill.AllExtendeds)
                {
                    if (ex is IP_SkillCastingQuit quit)
                    {
                        quit.SkillCastingQuit(cs);
                    }
                }
            }
            if (cs.Target != null)
            {
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(selectedSkill, cs.Target, false, false, false, null));
            }
            else if (cs.SkillTarget != null)
            {
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(selectedSkill, null, false, false, false, cs.SkillTarget));
            }
            else
            {
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(selectedSkill, null, false, false, false, null));
            }
        }
    }
}