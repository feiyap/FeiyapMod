using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Trisha_2_1 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc) + "\n" + ScriptLocalization.CharText_Trisha.Skill_2_PlusDesc;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.Disposable && !SkillD.isExcept)
		{
			SkillD.isExcept = true;
			BChar.MyTeam.Skills_UsedDeck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Trisha_2, BChar, BChar.MyTeam));
		}
	}
}
