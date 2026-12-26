using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_Priest : Passive_Char, IP_PlayerTurn, IP_DrawNumChange
{
	private bool flag;

	private static bool _isClickDiscard;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void DrawNumChange(int DrawNum, out int OutNum)
	{
		if (DrawNum > 0)
		{
			DrawNum--;
			flag = true;
		}
		else
		{
			flag = false;
		}
		OutNum = DrawNum;
	}

	public void Turn()
	{
		if (flag)
		{
			BattleSystem.DelayInput(_Oracle(BChar));
		}
	}

	private static List<Skill> Oracle(BattleChar BChar, Predicate<Skill> filter = null, bool OnlyFilter = false)
	{
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		int num = 2;
		if (BChar.Info.Passive != null && BChar.Info.Passive is P_Priest)
		{
			if (BChar.Info.LV >= 3)
			{
				num = 3;
			}
			if (BChar.Info.LV >= 4)
			{
				num = 4;
			}
		}
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Priest_8_S) && num < list2.Count)
			{
				ally.BuffReturn(GDEItemKeys.Buff_B_Priest_8_S).SelfStackDestroy();
				num++;
			}
		}
		if (list2.Count <= num)
		{
			num = list2.Count;
		}
		bool flag = false;
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Priest_1_S))
		{
			flag = true;
		}
		List<Skill> list3 = new List<Skill>();
		if (filter != null)
		{
			list3 = list2.FindAll(filter);
			list2.RemoveAll(filter);
		}
		for (int i = 0; i < num; i++)
		{
			Skill skill = new Skill();
			if (filter != null)
			{
				if (list3.Count > 0)
				{
					skill = list3.Random(BattleRandom.PriestDraw);
					list.Add(skill);
					list3.Remove(skill);
					if (flag)
					{
						(skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Priest_1_Ex)) as Priest_1_Ex).View = true;
					}
					continue;
				}
				if (OnlyFilter)
				{
					break;
				}
			}
			skill = list2.Random(BattleRandom.PriestDraw);
			list.Add(skill);
			list2.Remove(skill);
			if (flag)
			{
				(skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Priest_1_Ex)) as Priest_1_Ex).View = true;
			}
		}
		if (flag)
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_Priest_1_S);
		}
		return list;
	}

	public static IEnumerator _Oracle(BattleChar MainChar, bool isClickDiscard = false, SkillButton.SkillClickDel PlusDel = null, Predicate<Skill> filter = null, bool OnlyFilter = false)
	{
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam.DrawCheck());
		if (isClickDiscard)
		{
			_isClickDiscard = true;
		}
		else
		{
			_isClickDiscard = false;
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(Oracle(MainChar, filter, OnlyFilter), (SkillButton.SkillClickDel)Delegate.Combine(PlusDel, new SkillButton.SkillClickDel(Del)), ScriptLocalization.CharText_Pressel.OracleDraw));
	}

	public static void Del(SkillButton Mybutton)
	{
		List<BattleTeam.DrawInput> list = new List<BattleTeam.DrawInput>();
		list.Add(DrawInput);
		if (Mybutton.Myskill.ExtendedFind("P_PriestEx") != null)
		{
			list.Add((Mybutton.Myskill.ExtendedFind("P_PriestEx") as P_PriestEx).Dinput);
		}
		if (_isClickDiscard && PlayData.Passive.Any((Item_Passive a) => a.itemkey == "WaterplayTube_SwimDLC"))
		{
			_isClickDiscard = false;
			Item_Passive item = PlayData.Passive.Find((Item_Passive a) => a.itemkey == "WaterplayTube_SwimDLC");
			BattleTeam.DrawInput item2 = delegate(Skill s)
			{
				if (s.Master != null && !s.Master.Dummy && !s.Master.IsLucyNoC)
				{
					s.Master.BuffAdd("B_WaterplayTube", s.Master);
					(item.ItemScript as PassiveItemBase).ShinyEffect();
				}
			};
			list.Add(item2);
		}
		Mybutton.Myskill.Master.MyTeam.ForceDraw(Mybutton.Myskill, list);
		foreach (Skill button in SelectSkillList.ButtonList)
		{
			if (button.ExtendedFind("P_PriestEx") != null)
			{
				button.ExtendedFind("P_PriestEx").SelfDestroy();
			}
		}
		BattleSystem.DelayInput(Priest1ExDelete(Mybutton.Myskill));
		if (Mybutton.Myskill.ExtendedFind("SkillEn_Priest_1") != null)
		{
			BattleSystem.DelayInputAfter(AfterOracle());
		}
		_isClickDiscard = false;
	}

	public static IEnumerator AfterOracle()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		BattleChar mainChar = BattleSystem.instance.AllyTeam.LucyChar;
		foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
		{
			if (@char.Info.Passive is P_Priest)
			{
				mainChar = @char;
				break;
			}
		}
		yield return _Oracle(mainChar);
	}

	public static IEnumerator Priest1ExDelete(Skill skill)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Priest_1_Ex) is Priest_1_Ex priest_1_Ex)
			{
				if (item == skill)
				{
					priest_1_Ex.View = false;
				}
				else if (priest_1_Ex.View)
				{
					priest_1_Ex.SelfDestroy();
				}
			}
		}
		yield return null;
	}

	public static void DrawInput(Skill skill)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is PriestPBase)
			{
				(allExtended as PriestPBase).PassiveDraw = true;
			}
		}
	}
}
