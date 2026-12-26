using System.Collections.Generic;

public class Extended_LucyD_5_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < 2; i++)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill skill2) => skill2.IsDamage);
			if (skill == null)
			{
				BattleSystem.instance.AllyTeam.Draw();
			}
			else
			{
				BattleSystem.instance.AllyTeam.ForceDraw(skill);
			}
		}
	}
}
