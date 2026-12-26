using System.Collections.Generic;

public class SkillExtended_Fugitive_2 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.Dead();
		base.SkillUseSingleAfter(SkillD, Targets);
	}
}
