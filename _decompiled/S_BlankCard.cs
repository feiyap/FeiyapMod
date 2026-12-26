using System.Collections.Generic;

public class S_BlankCard : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.AllyTeam.Skills.Count > 3)
		{
			BattleSystem.instance.AllyTeam.Skills[3].AP = 0;
		}
	}
}
