using System.Collections.Generic;
using GameDataEditor;

public class Extended_StraightFlush : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_StraightFlush_0, BChar, BChar.MyTeam), NotDraw: true);
	}
}
