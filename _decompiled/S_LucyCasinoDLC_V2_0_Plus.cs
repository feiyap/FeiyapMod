using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class S_LucyCasinoDLC_V2_0_Plus : Skill_Extended, IP_SkillUseHand_Team
{
	public enum PokerHand
	{
		HighCard,
		OnePair,
		TwoPair,
		ThreeOfAKind,
		FourOfAKind
	}

	private Queue<int> Number = new Queue<int>();

	private List<Skill_Extended> Icons = new List<Skill_Extended>();

	public int MaxNum = 4;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0 || skill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus)
		{
			return;
		}
		Skill_Extended alreadyCardIcon = GetAlreadyCardIcon(skill);
		if (alreadyCardIcon != null)
		{
			if (Number.Count >= MaxNum)
			{
				Number.Dequeue();
			}
			if (alreadyCardIcon.Data.Key == GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H)
			{
				Number.Enqueue(1);
			}
			else if (alreadyCardIcon.Data.Key == GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S)
			{
				Number.Enqueue(2);
			}
			else
			{
				Number.Enqueue(0);
			}
			UpdateIcon();
		}
	}

	public override void TickUpdate()
	{
		base.TickUpdate();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] != MySkill && BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID != GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0 && BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID != GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus && !CheckAlreadyCardIcon(BattleSystem.instance.AllyTeam.Skills[i]))
			{
				AddCardIcon(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
	}

	public override bool Terms()
	{
		if (Number.Count == 0)
		{
			return false;
		}
		return base.Terms();
	}

	public bool CheckAlreadyCardIcon(Skill skil)
	{
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C) != null)
		{
			return true;
		}
		return false;
	}

	public Skill_Extended GetAlreadyCardIcon(Skill skil)
	{
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H) != null)
		{
			return skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H);
		}
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S) != null)
		{
			return skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S);
		}
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C) != null)
		{
			return skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C);
		}
		return null;
	}

	public void AddCardIcon(Skill skil)
	{
		if (skil._AP == 1)
		{
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			return;
		}
		if (skil._AP == 2)
		{
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			return;
		}
		if (skil._AP >= 3)
		{
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			return;
		}
		switch (RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 3))
		{
		case 0:
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			break;
		case 1:
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			break;
		default:
			(skil.ExtendedAdd(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
			break;
		}
	}

	public static PokerHand GetPokerHand(Queue<int> numbers)
	{
		if (numbers.Count == 0)
		{
			throw new ArgumentException("Queue is empty.");
		}
		List<int> list = (from x in numbers.ToList()
			group x by x into g
			select g.Count() into x
			orderby x descending
			select x).ToList();
		if (list.Contains(4))
		{
			return PokerHand.FourOfAKind;
		}
		if (list.Contains(3))
		{
			return PokerHand.ThreeOfAKind;
		}
		if (list.Count((int x) => x == 2) == 2)
		{
			return PokerHand.TwoPair;
		}
		if (list.Contains(2))
		{
			return PokerHand.OnePair;
		}
		return PokerHand.HighCard;
	}

	public static List<int> GetHandNumbers(Queue<int> numbers, PokerHand hand)
	{
		if (numbers.Count == 0)
		{
			throw new ArgumentException("Queue is empty.");
		}
		List<int> list = numbers.ToList();
		Dictionary<int, int> source = (from x in list
			group x by x).ToDictionary((IGrouping<int, int> g) => g.Key, (IGrouping<int, int> g) => g.Count());
		List<int> list2 = new List<int>();
		switch (hand)
		{
		case PokerHand.FourOfAKind:
			list2.AddRange(source.Where((KeyValuePair<int, int> kvp) => kvp.Value == 4).SelectMany((KeyValuePair<int, int> kvp) => Enumerable.Repeat(kvp.Key, 4)));
			break;
		case PokerHand.ThreeOfAKind:
			list2.AddRange(source.Where((KeyValuePair<int, int> kvp) => kvp.Value == 3).SelectMany((KeyValuePair<int, int> kvp) => Enumerable.Repeat(kvp.Key, 3)));
			break;
		case PokerHand.TwoPair:
			list2.AddRange(source.Where((KeyValuePair<int, int> kvp) => kvp.Value == 2).SelectMany((KeyValuePair<int, int> kvp) => Enumerable.Repeat(kvp.Key, 2)));
			break;
		case PokerHand.OnePair:
			list2.AddRange(source.Where((KeyValuePair<int, int> kvp) => kvp.Value == 2).SelectMany((KeyValuePair<int, int> kvp) => Enumerable.Repeat(kvp.Key, 2)));
			break;
		case PokerHand.HighCard:
			list2.Add(list[0]);
			break;
		}
		return list2;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		GameObject gameObject = AddressableLoadManager.Instantiate(SkillD.MySkill.Particle_Path, AddressableLoadManager.ManageType.Character);
		gameObject.transform.position = new Vector3(0f, 4f, 13f);
		List<Transform> cards = gameObject.GetComponent<CasinoLucyVFX_Camera>().Cards;
		PokerHand pokerHand = GetPokerHand(Number);
		foreach (Transform item in cards)
		{
			item.gameObject.SetActive(value: false);
		}
		switch (pokerHand)
		{
		case PokerHand.HighCard:
		{
			for (int l = 0; l < 1; l++)
			{
				cards[l].gameObject.SetActive(value: true);
			}
			break;
		}
		case PokerHand.OnePair:
		{
			for (int j = 0; j < 2; j++)
			{
				cards[j].gameObject.SetActive(value: true);
			}
			break;
		}
		case PokerHand.ThreeOfAKind:
		{
			for (int k = 0; k < 3; k++)
			{
				cards[k].gameObject.SetActive(value: true);
			}
			break;
		}
		case PokerHand.TwoPair:
		case PokerHand.FourOfAKind:
		{
			for (int i = 0; i < 4; i++)
			{
				cards[i].gameObject.SetActive(value: true);
			}
			break;
		}
		}
		List<int> handNumbers = GetHandNumbers(Number, pokerHand);
		for (int m = 0; m < cards.Count && m < handNumbers.Count; m++)
		{
			if (handNumbers[m] == 1)
			{
				gameObject.GetComponent<CasinoLucyVFX_Camera>().H[m].gameObject.SetActive(value: true);
			}
			else if (handNumbers[m] == 2)
			{
				gameObject.GetComponent<CasinoLucyVFX_Camera>().S[m].gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.GetComponent<CasinoLucyVFX_Camera>().C[m].gameObject.SetActive(value: true);
			}
		}
		BattleSystem.DelayDialogueInput(Effect(pokerHand));
	}

	public IEnumerator Effect(PokerHand Hand)
	{
		switch (Hand)
		{
		case PokerHand.HighCard:
			BattleSystem.instance.AllyTeam.AP++;
			BattleSystem.DelayDialogueInput(Attacks());
			break;
		case PokerHand.OnePair:
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.instance.AllyTeam.Draw(1);
			BattleSystem.instance.AllyTeam.AP++;
			break;
		case PokerHand.TwoPair:
		case PokerHand.ThreeOfAKind:
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.instance.AllyTeam.Draw(2);
			BattleSystem.instance.AllyTeam.AP += 2;
			break;
		case PokerHand.FourOfAKind:
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.DelayDialogueInput(Attacks());
			BattleSystem.instance.AllyTeam.Draw(3);
			BattleSystem.instance.AllyTeam.AP += 3;
			break;
		}
		yield return null;
	}

	public IEnumerator Attacks()
	{
		yield return new WaitForSecondsRealtime(0.12f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LucyCasinoDLC_V2_Attack, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
	}

	public void UpdateIcon()
	{
		for (int i = 0; i < Icons.Count; i++)
		{
			Icons[i].SelfDestroy();
		}
		Icons.Clear();
		foreach (int item in Number)
		{
			Skill_Extended skill_Extended = item switch
			{
				2 => Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_S), 
				1 => Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_H), 
				_ => Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S_LucyCasinoDLC_V2_C), 
			};
			Icons.Add(skill_Extended);
			(MySkill.ExtendedAdd(skill_Extended) as S_LucyCasinoDLC_V2_H).MainSkill = MySkill;
		}
	}
}
