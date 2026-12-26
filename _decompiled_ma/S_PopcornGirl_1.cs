using System.Collections.Generic;

public class S_PopcornGirl_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd("B_PopcornGirl_1_0", BChar);
		}
		foreach (BattleChar aliveChar2 in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			aliveChar2.BuffAdd("B_PopcornGirl_1_1", BChar);
		}
	}
}
