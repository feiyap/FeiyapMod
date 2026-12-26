using System.Collections.Generic;
using GameDataEditor;

public class Extended_Sizz_4 : Skill_Extended
{
	public override bool Terms()
	{
		if (BattleSystem.instance == null)
		{
			return base.Terms();
		}
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0) || ally.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
			{
				return true;
			}
		}
		return false;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 1.2f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
			{
				ally.BuffRemove(GDEItemKeys.Buff_P_Sizz_0, ForceRemove: true);
				flag = true;
			}
		}
		if (!flag)
		{
			List<Buff> list = new List<Buff>();
			foreach (BattleAlly ally2 in BattleSystem.instance.AllyList)
			{
				if (ally2.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
				{
					list.Add(ally2.BuffReturn(GDEItemKeys.Buff_B_Sizz_10_T));
				}
			}
			list.Random(BChar.GetRandomClass().Main).SelfDestroy();
		}
		BChar.MyTeam.partybarrier.BarrierHP += (int)(BChar.GetStat.reg * 1.2f);
	}
}
