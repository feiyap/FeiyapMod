using System.Collections.Generic;

public class S_Outlaw_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.AllyTeam.Skills.Count != 0)
		{
			BattleSystem.instance.AllyTeam.Skills[0].Except();
		}
	}
}
