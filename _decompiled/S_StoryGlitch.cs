using System.Collections.Generic;
using UnityEngine;

public class S_StoryGlitch : Skill_Extended
{
	public bool flag;

	public override void HandInit()
	{
	}

	public override void FixedUpdate()
	{
		if (!flag && BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == MySkill) != null)
		{
			flag = true;
			Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Object.Instantiate(Resources.Load("StoryGlitch/StoryGlitchCode"));
	}
}
