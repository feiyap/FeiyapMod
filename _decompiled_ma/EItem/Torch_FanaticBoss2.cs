using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

namespace EItem;

public class Torch_FanaticBoss2 : EquipBase, IP_BattleStart_Ones, IP_FogDamageChange
{
	private bool flag;

	private List<int> numbersToChooseFrom;

	private List<int> usedNumbers;

	private int? lastNumber;

	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 20;
		PlusStat.RES_DOT = 70f;
		PlusStat.atk = 1f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!flag && BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Count >= 8)
		{
			flag = true;
			BattleSystem.DelayInputAfter(Effect());
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		flag = false;
		numbersToChooseFrom = new List<int> { 1, 2, 3 };
		usedNumbers = new List<int>();
		lastNumber = null;
	}

	public int GetNextNumber()
	{
		if (!numbersToChooseFrom.Any())
		{
			numbersToChooseFrom = new List<int> { 1, 2, 3 };
			usedNumbers.Clear();
		}
		List<int> list = numbersToChooseFrom.Where((int num2) => num2 != lastNumber).ToList();
		int num = list[RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, list.Count)];
		numbersToChooseFrom.Remove(num);
		usedNumbers.Add(num);
		lastNumber = num;
		return num;
	}

	public bool CheckAlreadyCardIcon(Skill skil)
	{
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_A) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_B) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_C) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_D) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_None) != null)
		{
			return true;
		}
		return false;
	}

	public IEnumerator Effect()
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (!CheckAlreadyCardIcon(BattleSystem.instance.AllyTeam.Skills[i]))
			{
				AddCardIcon(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
		yield return null;
	}

	public void AddCardIcon(Skill skil)
	{
		switch (GetNextNumber())
		{
		case 1:
		{
			Ex_FanaticBoss_A obj3 = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_A) as Ex_FanaticBoss_A;
			obj3.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_A;
			obj3.Enemy = null;
			break;
		}
		case 2:
		{
			Ex_FanaticBoss_A obj2 = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_B) as Ex_FanaticBoss_A;
			obj2.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_B;
			obj2.Enemy = null;
			break;
		}
		case 3:
		{
			Ex_FanaticBoss_A obj = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_C) as Ex_FanaticBoss_A;
			obj.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_C;
			obj.Enemy = null;
			break;
		}
		}
		skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_None);
	}

	public void FogDamageChange(BattleChar Char, ref int FogDamage)
	{
		FogDamage = 0;
	}
}
