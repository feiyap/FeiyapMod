using System.Collections.Generic;
using GameDataEditor;

public class Extended_MissChain_T_1 : MissChainPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = BChar.GetStat.maxhp - BChar.HP;
		if (num <= 1)
		{
			num = 1;
		}
		if (BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P) && (float)num <= (float)BChar.GetStat.maxhp * 0.5f)
		{
			num = (int)((float)BChar.GetStat.maxhp * 0.5f);
		}
		BChar.MyTeam.partybarrier.BarrierHP += num;
	}

	public override string DescExtended(string desc)
	{
		int num = BChar.GetStat.maxhp - BChar.HP;
		if (num <= 1)
		{
			num = 1;
		}
		return desc.Replace("&a", num.ToString()).Replace("&b", ((int)((float)BChar.GetStat.maxhp * 0.5f)).ToString());
	}
}
