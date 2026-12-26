using System.Collections.Generic;

public class S_MissChain_10 : MissChainPBase
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.maxhp, 33f)).ToString()).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.maxhp, 50f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Fire)
		{
			int num = (int)Misc.PerToNum(BChar.GetStat.maxhp, 50f);
			{
				foreach (BattleAlly ally in BattleSystem.instance.AllyList)
				{
					if (ally != BChar)
					{
						ally.Heal(BChar, num, Cri: false);
					}
				}
				return;
			}
		}
		SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum(BChar.GetStat.maxhp, 33f);
	}
}
