using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_5_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_5_0, BChar, BChar.MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_5_0, BChar, BChar.MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill2, NotDraw: true);
	}
}
