using System.Collections.Generic;

public class SkillEn_BattleStartDraw : Skill_Extended
{
	public override void BattleStartDeck(List<Skill> Skills_Deck)
	{
		Skills_Deck.Remove(MySkill);
		Skills_Deck.Insert(0, MySkill);
	}
}
