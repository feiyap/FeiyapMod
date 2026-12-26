using System.Collections.Generic;
using GameDataEditor;

public class B_LBossFirst_P_Sword : Buff, IP_PlayerTurn, IP_PlayerTurn_1
{
	public void Turn()
	{
		if (BattleEvent_LBFirst.StopBattle)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID != GDEItemKeys.Skill_S_LBossFirst_LucySwordremove && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind(GDEItemKeys.SkillExtended_LBossFirst_Sword) == null)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
		if (list.Count != 0)
		{
			list.Random(BChar.GetRandomClass().Main).ExtendedAdd(GDEItemKeys.SkillExtended_LBossFirst_Sword);
		}
	}

	public void Turn1()
	{
		if (BChar.BattleInfo.TurnNum == 1)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_LucySwordremove, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		Skill skill = new Skill();
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_LucySwordremove)
			{
				skill = item;
				break;
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item2.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_LucySwordremove)
			{
				skill = item2;
				break;
			}
		}
		if (skill == null)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_LucySwordremove, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		else if (skill.Master != null)
		{
			BattleSystem.instance.AllyTeam.ForceDrawF(skill);
		}
	}
}
