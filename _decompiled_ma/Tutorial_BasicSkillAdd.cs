using System.Collections.Generic;
using GameDataEditor;

public class Tutorial_BasicSkillAdd : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
		}
		BattleSystem.instance.CantTurnEnd = false;
	}
}
