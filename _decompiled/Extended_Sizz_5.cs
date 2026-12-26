using System.Collections.Generic;

public class Extended_Sizz_5 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BattleChar.CalculationResult(BChar.GetStat.reg, 66, 0).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true).Count != 0)
		{
			Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true).Random(BChar.GetRandomClass().Main).SelfDestroy();
		}
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally != Targets[0])
			{
				ally.Heal(BChar, BChar.GetStat.reg, 66, 0, (int)BChar.GetStat.cri);
			}
		}
	}
}
