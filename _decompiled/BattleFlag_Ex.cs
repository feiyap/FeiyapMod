using System.Collections.Generic;

public class BattleFlag_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SelfDestroy();
	}
}
