using System.Collections.Generic;

public class S_LucyD_10 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.Recovery > ally.HP)
			{
				num++;
			}
		}
		if (num != 0)
		{
			BattleSystem.instance.AllyTeam.Draw(num);
		}
	}
}
