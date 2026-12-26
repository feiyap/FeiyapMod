using System.Collections.Generic;

public class Extended_Lucy_14_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
		NotCount = true;
		BasicOption = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SelfDestroy();
	}
}
