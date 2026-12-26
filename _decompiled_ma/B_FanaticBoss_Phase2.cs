using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class B_FanaticBoss_Phase2 : LucyBuff
{
	private List<int> numbersToChooseFrom;

	private List<int> usedNumbers;

	private int? lastNumber;

	private bool excludeFour;

	private int cycleCount;

	public bool NoTorchPlay;

	public BattleChar getboss()
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if ((aliveChar as BattleEnemy).Boss)
			{
				return aliveChar;
			}
		}
		return null;
	}

	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty != 2)
		{
			excludeFour = true;
		}
		numbersToChooseFrom = new List<int> { 1, 2, 3 };
		usedNumbers = new List<int>();
		lastNumber = null;
		bool flag = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			for (int i = 0; i < item.Equip.Count; i++)
			{
				if (item.Equip[i] != null && item.Equip[i].itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss)
				{
					flag = true;
				}
			}
		}
		NoTorchPlay = !flag;
		if (NoTorchPlay)
		{
			BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenApple));
		}
	}

	public int GetNextNumber()
	{
		if (getboss() == null)
		{
			return 0;
		}
		if (!numbersToChooseFrom.Any())
		{
			cycleCount++;
			if (NoTorchPlay)
			{
				if (cycleCount % 2 == 0)
				{
					numbersToChooseFrom = new List<int> { 1, 2, 3, 4 };
				}
			}
			else if (!excludeFour && cycleCount % 3 == 0)
			{
				numbersToChooseFrom = new List<int> { 1, 2, 3, 4 };
			}
			else
			{
				numbersToChooseFrom = new List<int> { 1, 2, 3 };
			}
			usedNumbers.Clear();
		}
		List<int> list = numbersToChooseFrom.Where((int num2) => num2 != lastNumber).ToList();
		int num = list[RandomManager.RandomInt(getboss().GetRandomClass().Main, 0, list.Count)];
		numbersToChooseFrom.Remove(num);
		usedNumbers.Add(num);
		lastNumber = num;
		return num;
	}

	public override void FixedUpdate()
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (!CheckAlreadyCardIcon(BattleSystem.instance.AllyTeam.Skills[i]))
			{
				AddCardIcon(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
	}

	public bool CheckAlreadyCardIcon(Skill skil)
	{
		if (skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_A) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_B) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_C) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_D) != null || skil.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_FanaticBoss_None) != null)
		{
			return true;
		}
		return false;
	}

	public void AddCardIcon(Skill skil)
	{
		switch (GetNextNumber())
		{
		case 0:
			skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_None);
			return;
		case 1:
		{
			Ex_FanaticBoss_A obj4 = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_A) as Ex_FanaticBoss_A;
			obj4.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_A;
			obj4.Enemy = getboss();
			break;
		}
		case 2:
		{
			Ex_FanaticBoss_A obj3 = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_B) as Ex_FanaticBoss_A;
			obj3.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_B;
			obj3.Enemy = getboss();
			break;
		}
		case 3:
		{
			Ex_FanaticBoss_A obj2 = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_C) as Ex_FanaticBoss_A;
			obj2.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_C;
			obj2.Enemy = getboss();
			break;
		}
		default:
		{
			Ex_FanaticBoss_A obj = skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_D) as Ex_FanaticBoss_A;
			obj.MyExtended = GDEItemKeys.SkillExtended_Ex_FanaticBoss_D;
			obj.Enemy = getboss();
			break;
		}
		}
		skil.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_FanaticBoss_None);
	}
}
