using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class P_Momori : Passive_Char, IP_DamageTakeChange
{
	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (!BChar.Dummy && !BChar.IsDead && !Hit.Dummy && !Hit.IsDead && !NODEF)
		{
			int num = Mathf.RoundToInt((float)Dmg * 0.6f);
			if (num <= 0)
			{
				return 1;
			}
			BattleSystem.DelayInput(MomoriPAdd(BChar, Mathf.RoundToInt((float)Dmg * 0.4f)));
			return num;
		}
		return Dmg;
	}

	public static IEnumerator MomoriPAdd(BattleChar BChar, int Dmg)
	{
		if (BChar.IsDead)
		{
			yield break;
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
			{
				list.Add(skill2);
			}
		}
		if (list.Count == 0)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Momori_P, BChar, BChar.MyTeam));
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._Add(list[0], NotDraw: true));
		}
		List<S_Momori_P> list2 = new List<S_Momori_P>();
		foreach (Skill item in list)
		{
			S_Momori_P s_Momori_P = (S_Momori_P)item.ExtendedFind("S_Momori_P");
			if (s_Momori_P != null && s_Momori_P.SaveDMG < BChar.GetStat.maxhp)
			{
				list2.Add(s_Momori_P);
			}
		}
		if (list2.Count == 0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Momori_P, BChar, BChar.MyTeam);
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._Add(skill, NotDraw: true));
			list2.Add((S_Momori_P)skill.ExtendedFind("S_Momori_P"));
		}
		foreach (S_Momori_P item2 in list2)
		{
			if (item2.SaveDMG <= BChar.GetStat.maxhp)
			{
				item2.SaveDMG += Dmg;
				if (item2.SaveDMG >= BChar.GetStat.maxhp)
				{
					int num = item2.SaveDMG - BChar.GetStat.maxhp;
					item2.SaveDMG -= num;
					BattleSystem.instance.StartCoroutine(MomoriPAdd(BChar, num));
				}
				break;
			}
		}
	}
}
