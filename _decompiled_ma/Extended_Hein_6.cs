using System.Collections.Generic;

public class Extended_Hein_6 : Skill_Extended
{
	public override void BattleStartDeck(List<Skill> Skills_Deck)
	{
		Skills_Deck.Remove(MySkill);
		Skills_Deck.Insert(0, MySkill);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (Skill item in BChar.MyTeam.Skills_Deck)
		{
			if (item.IsDamage)
			{
				item.ExtendedAdd_Battle(new Extended_Hein_6_0());
			}
		}
	}
}
