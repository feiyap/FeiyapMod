using System.Collections.Generic;
using GameDataEditor;

public class S_ProgramMaster_4 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(GDEItemKeys.SkillExtended_ProgramMaster_Ex);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
