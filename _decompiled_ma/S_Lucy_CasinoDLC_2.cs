using System.Collections.Generic;

public class S_Lucy_CasinoDLC_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2, delegate(Skill s)
		{
			s.AP = 1;
		});
	}
}
