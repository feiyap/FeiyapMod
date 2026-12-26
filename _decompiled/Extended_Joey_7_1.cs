using System.Collections.Generic;

public class Extended_Joey_7_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Extended_Priest_6.Buffremove(Targets[0]);
		Extended_Priest_6.Buffremove(Targets[0]);
	}
}
