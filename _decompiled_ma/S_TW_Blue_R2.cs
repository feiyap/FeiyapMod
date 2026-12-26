using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_R2 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_TW_Blue_2_T, BChar);
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally != Targets[0])
			{
				ally.Heal(BChar, BChar.GetStat.reg, 66, 0, (int)BChar.GetStat.cri);
			}
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BattleChar.CalculationResult(BChar.GetStat.reg, 66, 0).ToString());
	}
}
