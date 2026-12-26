using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Phoenix_3_0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		int num = 0;
		if (BattleSystem.instance != null)
		{
			List<BattleLog> list = BChar.BattleInfo.BattleLogs.ReturnAllLogs();
			int i;
			for (i = list.Count - 1; i >= 0; i--)
			{
				if (num >= 10)
				{
					return base.DescExtended(desc).Replace("&a", ScriptLocalization.CharText_SilverStein.Null);
				}
				if (!list[i].WhoUse.Info.Ally || list[i].UsedSkill.FreeUse || list[i].UsedSkill.PlusHit)
				{
					continue;
				}
				if (BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata) != null)
				{
					Skill skill = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata);
					return base.DescExtended(desc).Replace("&a", skill.MySkill.Name);
				}
				if (BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata) != null)
				{
					Skill skill2 = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata);
					return base.DescExtended(desc).Replace("&a", skill2.MySkill.Name);
				}
				num++;
			}
			return base.DescExtended(desc);
		}
		return base.DescExtended(desc).Replace("&a", ScriptLocalization.CharText_SilverStein.Null);
	}

	public override bool ButtonSelectTerms()
	{
		if (PlayData.Gold <= 50)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		PlayData.Gold -= 50;
		int num = 0;
		(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Remove(GDEItemKeys.Skill_S_Phoenix_3_0);
		List<BattleLog> list = BChar.BattleInfo.BattleLogs.ReturnAllLogs();
		int i;
		for (i = list.Count - 1; i >= 0; i--)
		{
			if (num >= 10)
			{
				break;
			}
			if (!list[i].WhoUse.Info.Ally || list[i].UsedSkill.FreeUse || list[i].UsedSkill.PlusHit)
			{
				continue;
			}
			if (BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata) != null)
			{
				Skill item = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata);
				BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(item);
				BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, item);
				break;
			}
			if (BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata) != null)
			{
				Skill item2 = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == list[i].UsedSkill.CharinfoSkilldata);
				BattleSystem.instance.AllyTeam.Skills_Deck.Remove(item2);
				BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, item2);
				break;
			}
			num++;
		}
	}
}
