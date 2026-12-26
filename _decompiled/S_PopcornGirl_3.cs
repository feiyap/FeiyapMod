using System.Collections.Generic;

public class S_PopcornGirl_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_PopcornGirl_3", BattleSystem.instance.DummyCharEnemy);
	}
}
