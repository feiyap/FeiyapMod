using System.Collections.Generic;
using GameDataEditor;

public class Extended_Public_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Public_5_0, BChar, BChar.MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}
