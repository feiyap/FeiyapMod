using System.Collections.Generic;

public class S_ProgramMaster_0_Bomb : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.Dead(notdeadeffect: true);
	}
}
