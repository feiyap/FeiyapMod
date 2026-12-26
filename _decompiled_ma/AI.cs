using System.Collections.Generic;
using GameDataEditor;

public class AI
{
	public BattleEnemy BChar;

	public string BeforeSkillKey;

	public bool MultySkill;

	public virtual void Set(BattleEnemy BE)
	{
		BChar = BE;
	}

	public virtual int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		return OriginSpeed;
	}

	public virtual Skill SkillSelect(int ActionCount)
	{
		if (BChar.Skills.Count == 0)
		{
			return null;
		}
		return SkillRandomSelect(BChar.Skills);
	}

	public Skill SkillRandomSelect(List<Skill> Skills)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(Skills);
		list.AddRange(Skills);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].MySkill.KeyID == BeforeSkillKey)
			{
				list.RemoveAt(i);
				break;
			}
		}
		return list.Random(BChar.GetRandomClass().SkillSelect);
	}

	public BattleChar AgrroReturn(BattleAlly Except = null)
	{
		List<BattleAlly> list = new List<BattleAlly>();
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			if (!ally.GetStat.Vanish && Except != ally)
			{
				list.Add(ally);
			}
		}
		if (BChar.BuffFind("Taunt"))
		{
			Buff buff = BChar.BuffReturn("Taunt");
			if (Except != buff.StackInfo[0].UseState && !buff.StackInfo[0].UseState.GetStat.Vanish && !BChar.IsDead)
			{
				return buff.StackInfo[0].UseState;
			}
		}
		if (Except != null)
		{
			list.Remove(Except);
		}
		int num = 0;
		foreach (BattleAlly item in list)
		{
			int num2 = 100;
			num2 = ((item.GetStat.AggroPer <= 0) ? (num2 + item.GetStat.AggroPer) : (num2 + item.GetStat.AggroPer * (BChar.BattleInfo.AllyTeam.AliveChars.Count - 1)));
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num += num2;
		}
		int num3 = RandomManager.RandomInt(BChar.GetRandomClass().Target, 0, num);
		if (num > 1)
		{
			int num4 = 0;
			int num5 = 0;
			foreach (BattleAlly item2 in list)
			{
				int num6 = 100;
				num6 = ((item2.GetStat.AggroPer <= 0) ? (num6 + item2.GetStat.AggroPer) : (num6 + item2.GetStat.AggroPer * (BChar.BattleInfo.AllyTeam.AliveChars.Count - 1)));
				if (num6 > 0)
				{
					if (num6 <= 0)
					{
						num6 = 0;
					}
					num5 += num6;
					if (num3 >= num4 && num3 < num5)
					{
						return item2;
					}
					num4 += num6;
				}
			}
			if (list.Count != 0)
			{
				return list.Random(BChar.GetRandomClass().Target);
			}
			return null;
		}
		if (list.Count != 0)
		{
			return list.Random(BChar.GetRandomClass().Target);
		}
		return null;
	}

	public bool ReturnTargetAI(Skill SelectedSkill)
	{
		foreach (Skill_Extended allExtended in SelectedSkill.AllExtendeds)
		{
			if (allExtended is IP_TargetAI)
			{
				return true;
			}
		}
		return false;
	}

	public virtual List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (Skill_Extended allExtended in SelectedSkill.AllExtendeds)
		{
			if (allExtended is IP_TargetAI iP_TargetAI)
			{
				list = iP_TargetAI.TargetAI(BChar);
				if (list != null && list.Count != 0)
				{
					return list;
				}
			}
		}
		if (SelectedSkill.AllExtendeds.Find((Skill_Extended a) => a.EnemyTargetAIOnly) != null)
		{
			return list;
		}
		List<BattleAlly> list2 = new List<BattleAlly>();
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			if (!ally.GetStat.Vanish)
			{
				list2.Add(ally);
			}
		}
		List<BattleEnemy> list3 = new List<BattleEnemy>();
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (!enemy.GetStat.Vanish)
			{
				list3.Add(enemy);
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_ally)
		{
			if (SelectedSkill.IsHeal)
			{
				int num = (int)Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP);
				BattleChar item = BChar;
				foreach (BattleEnemy item2 in list3)
				{
					if ((float)num >= Misc.NumToPer(item2.GetStat.maxhp, item2.HP))
					{
						num = (int)Misc.NumToPer(item2.GetStat.maxhp, item2.HP);
						item = item2;
					}
				}
				list.Add(item);
			}
			else
			{
				list.Add(list3.Random(BChar.GetRandomClass().Target));
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_otherally)
		{
			list3.Remove(BChar);
			if (list3.Count == 0)
			{
				return null;
			}
			list.Add(list3.Random(BChar.GetRandomClass().Target));
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy)
		{
			list.Add(AgrroReturn());
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy_PlusRandom)
		{
			list.Add(AgrroReturn());
			if (BattleSystem.instance.AllyList.Count >= 2)
			{
				BattleChar battleChar = AgrroReturn(list[0] as BattleAlly);
				if (battleChar != null)
				{
					list.Add(battleChar);
				}
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy)
		{
			foreach (BattleAlly item3 in list2)
			{
				if (BattleSystem.IsSelect(item3, SelectedSkill))
				{
					list.Add(item3);
				}
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_ally)
		{
			foreach (BattleEnemy item4 in list3)
			{
				if (BattleSystem.IsSelect(item4, SelectedSkill))
				{
					list.Add(item4);
				}
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all)
		{
			foreach (BattleAlly item5 in list2)
			{
				if (BattleSystem.IsSelect(item5, SelectedSkill))
				{
					list.Add(item5);
				}
			}
			foreach (BattleEnemy item6 in list3)
			{
				if (BattleSystem.IsSelect(item6, SelectedSkill))
				{
					list.Add(item6);
				}
			}
		}
		if (SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_self)
		{
			list.Add(BChar);
		}
		return list;
	}

	public virtual void Update()
	{
	}
}
