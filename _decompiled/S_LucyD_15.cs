using System.Collections.Generic;

public class S_LucyD_15 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(3, Drawinput);
	}

	public void Drawinput(Skill skill)
	{
		skill.AutoDelete = 1;
	}
}
