using System.Collections.Generic;

public class SkillExtended_LucysNecklace : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].IsDead = false;
	}
}
