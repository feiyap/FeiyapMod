using System.Collections.Generic;
using GameDataEditor;

public class S_Lian_13 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
		{
			if (castSkill.Usestate.Info.Ally && castSkill.skill.MySkill.KeyID != GDEItemKeys.Skill_S_Lian_13)
			{
				Skill skill = castSkill.skill.CloneSkill(Perfect: true);
				skill.Counting = -99;
				if (castSkill.Target != null)
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, castSkill.Target, UseButton: false, Debuff: false, Quick: false));
				}
				else if (castSkill.SkillTarget != null)
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, null, UseButton: false, Debuff: false, Quick: false, castSkill.SkillTarget));
				}
				else
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, null, UseButton: false, Debuff: false, Quick: false));
				}
			}
		}
		foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
		{
			if (item.Usestate.Info.Ally && item.skill.MySkill.KeyID != GDEItemKeys.Skill_S_Lian_13)
			{
				Skill skill2 = item.skill.CloneSkill(Perfect: true);
				skill2.Counting = -99;
				if (item.Target != null)
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, item.Target, UseButton: false, Debuff: false, Quick: false));
				}
				else if (item.SkillTarget != null)
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, null, UseButton: false, Debuff: false, Quick: false, item.SkillTarget));
				}
				else
				{
					BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, null, UseButton: false, Debuff: false, Quick: false));
				}
			}
		}
	}
}
