using System.Collections.Generic;
using GameDataEditor;

public class S_Trisha_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(DrawInput);
	}

	public void DrawInput(Skill skill)
	{
		Trisha_8_Ex trisha_8_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Trisha_8_Ex) as Trisha_8_Ex;
		trisha_8_Ex.User = BChar;
		skill.ExtendedAdd(trisha_8_Ex);
	}
}
