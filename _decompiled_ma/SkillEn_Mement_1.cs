using System.Collections.Generic;

public class SkillEn_Mement_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP == 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = Skill.TempSkill(SkillD.MySkill.KeyID, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.ExtendedAdd(new SkillEn_Mement_1_0());
		BChar.MyTeam.Add(skill, NotDraw: true);
	}
}
