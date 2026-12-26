using System.Collections.Generic;
using GameDataEditor;

public class S_Sizz_11 : SizzSkill
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)BChar.GetStat.reg).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (base.ReturnBuff != null && base.ReturnBuff.Stack == 2)
		{
			BChar.MyTeam.AP += 2;
		}
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_P_Sizz_0) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_Sizz_11_T, BChar).BarrierHP += (int)BChar.GetStat.reg;
				aliveChar.BuffRemove(GDEItemKeys.Buff_P_Sizz_0);
				aliveChar.BuffRemove(GDEItemKeys.Buff_B_Sizz_10_T);
			}
		}
	}
}
