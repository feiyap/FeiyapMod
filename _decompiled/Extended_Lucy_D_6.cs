using System.Collections.Generic;

public class Extended_Lucy_D_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw(3);
		if (Targets[0].HP < Targets[0].Recovery)
		{
			int num = Targets[0].Recovery - Targets[0].HP;
			Targets[0].Heal(BChar, num, Cri: false);
		}
	}
}
