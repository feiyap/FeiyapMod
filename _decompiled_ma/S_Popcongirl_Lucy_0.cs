using System.Collections.Generic;

public class S_Popcongirl_Lucy_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw();
	}
}
