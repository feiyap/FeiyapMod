using System.Collections.Generic;
using GameDataEditor;

public class Extended_Trisha_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].HP == Targets[0].GetStat.maxhp)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Trisha_0, BChar, BChar.MyTeam);
			skill.isExcept = true;
			skill.AutoDelete = 1;
			BChar.MyTeam.Add(skill, NotDraw: true);
		}
	}
}
