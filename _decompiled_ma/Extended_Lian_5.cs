using System.Collections.Generic;

public class Extended_Lian_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].Info.Passive is P_Lian)
		{
			(Targets[0].Info.Passive as P_Lian).DodgeBuff = true;
		}
	}
}
