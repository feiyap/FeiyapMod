using System.Collections.Generic;
using GameDataEditor;

public class S_LucyC_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex) != null || skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex2) != null)
			{
				BattleSystem.instance.AllyTeam.AP += skill.AP;
			}
		}
	}
}
