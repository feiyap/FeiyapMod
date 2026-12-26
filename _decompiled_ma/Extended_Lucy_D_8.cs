using System.Collections.Generic;

public class Extended_Lucy_D_8 : Skill_Extended
{
	public override void TurnUpdate()
	{
		base.TurnUpdate();
		APChange--;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < 3; i++)
		{
			BattleSystem.instance.AllyTeam.CharacterDraw(Targets[0]);
		}
		APChange = 0;
	}
}
