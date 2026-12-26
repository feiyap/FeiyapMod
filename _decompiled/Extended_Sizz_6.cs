using System.Collections.Generic;
using GameDataEditor;

public class Extended_Sizz_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Sizz_6_1, BChar, BChar.MyTeam), NotDraw: true);
	}
}
