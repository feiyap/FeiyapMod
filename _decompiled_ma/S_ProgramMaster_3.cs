using System.Collections.Generic;
using GameDataEditor;

public class S_ProgramMaster_3 : Skill_Extended, IP_TargetAI
{
	public int NowDamage
	{
		get
		{
			if (SaveManager.Difficalty == 2)
			{
				Buff buff = BChar.BuffReturn(GDEItemKeys.Buff_P_ProgramMaster_P2);
				if (buff == null)
				{
					return 90;
				}
				return 85 + buff.StackNum * 5;
			}
			Buff buff2 = BChar.BuffReturn(GDEItemKeys.Buff_P_ProgramMaster_P2);
			if (buff2 == null)
			{
				return 70;
			}
			return 65 + buff2.StackNum * 5;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", NowDamage.ToString());
	}

	public override void Init()
	{
		base.Init();
		EnemyTargetAIOnly = true;
		IsDamage = true;
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				list.Add(aliveChar);
			}
		}
		if (list.Count == 0)
		{
			list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
			return list;
		}
		int nowDamage = NowDamage;
		nowDamage /= list.Count;
		SkillBasePlus.Target_BaseDMG = nowDamage;
		return list;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar item in BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main, 2))
		{
			item.BuffAdd(GDEItemKeys.Buff_B_ProgramMaster_2_T, BChar);
		}
	}
}
