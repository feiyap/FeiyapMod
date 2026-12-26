using System.Collections.Generic;

public class SkillEn_Momori_1 : Skill_Momori
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		GetMomoriPskill().ForEach(delegate(S_Momori_P s)
		{
			s.SaveDMG /= 2;
		});
	}
}
