using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < 8; i++)
		{
			BChar.MyTeam.Skills_Deck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_8_0, BChar, BChar.MyTeam));
		}
		BChar.MyTeam.ShuffleDeck();
	}
}
