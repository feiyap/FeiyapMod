using System.Collections.Generic;

public class Extended_Public_25 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < 2; i++)
		{
			BattleSystem.instance.AllyTeam.CharacterDraw(BChar);
		}
	}
}
