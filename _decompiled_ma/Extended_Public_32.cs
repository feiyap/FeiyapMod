using System.Collections.Generic;
using GameDataEditor;

public class Extended_Public_32 : Skill_Extended
{
	private int plusDmgPer = 120;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", plusDmgPer.ToString()).Replace("a&", BattleChar.CalculationResult(BChar.Info.get_stat.atk, plusDmgPer, 0).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!Targets[0].Info.Ally && Targets[0].Info.EnemyCate == GDEItemKeys.EnemyCategory_ECategory_Paros)
		{
			SkillBasePlus.Target_BaseDMG = BattleChar.CalculationResult(BChar.Info.get_stat.atk, plusDmgPer, 0);
		}
	}
}
