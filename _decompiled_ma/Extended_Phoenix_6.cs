using System.Collections.Generic;
using GameDataEditor;

public class Extended_Phoenix_6 : Skill_Extended, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		if (BChar.Info.Passive is P_Phoenix && !PlayData.TSavedata.Phoenix6)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_6_1);
		}
	}

	public override void BattleStartDeck(List<Skill> Skills_Deck)
	{
		BChar.MyTeam.Draw(MySkill);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.Heal(BChar, (int)((float)BChar.GetStat.maxhp * 0.3f), BChar.GetCri(), Force: true);
		for (int i = 0; i < BChar.MyTeam.Skills_Deck.Count; i++)
		{
			if (BChar.MyTeam.Skills_Deck[i].Master == BChar)
			{
				BChar.MyTeam.Skills_Deck.RemoveAt(i);
				i--;
			}
		}
		List<Skill> list = new List<Skill>();
		list.AddRange(BChar.MyTeam.Skills);
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].Master == BChar)
			{
				list[j].Delete();
			}
		}
		for (int k = 0; k < BChar.MyTeam.Skills_UsedDeck.Count; k++)
		{
			if (BChar.MyTeam.Skills_UsedDeck[k].Master == BChar)
			{
				BChar.MyTeam.Skills_UsedDeck.RemoveAt(k);
				k--;
			}
		}
		for (int l = 0; l < BChar.MyTeam.Skills_Basic.Length; l++)
		{
			if (BChar.MyTeam.Skills_Basic[l] != null && BChar.MyTeam.Skills_Basic[l].Master == BChar)
			{
				BChar.MyTeam.Skills_Basic[l] = Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_6_0, BChar, BChar.MyTeam);
			}
		}
		(BChar as BattleAlly).MyBasicSkill.InActive = true;
		(BChar as BattleAlly).MyBasicSkill.ThisSkillUse = true;
	}
}
