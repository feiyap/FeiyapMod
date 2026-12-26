using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_Phoenix_5 : Skill_Extended, IP_BattleStart_Ones
{
	public int Count;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Skill skill = Skill.TempSkill(BChar.MyTeam.Skills_Deck[0].MySkill.KeyID, BChar.MyTeam.Skills_Deck[0].Master, BChar.MyTeam.Skills_Deck[0].MyTeam);
		skill.isExcept = true;
		BChar.MyTeam.Skills_Deck.Insert(0, skill);
		BChar.MyTeam.Draw(drawuse);
	}

	public void drawuse(Skill skill)
	{
		if (skill.ExtendedFind("SkillExtended_Phoenix_5") != null)
		{
			(skill.ExtendedFind("SkillExtended_Phoenix_5") as SkillExtended_Phoenix_5).Count += Count + 1;
			if (Count >= 4)
			{
				return;
			}
		}
		BattleTeam.SkillRandomUse(BChar, skill);
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_5_0);
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_5_0);
		}
	}
}
