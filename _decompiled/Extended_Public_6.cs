using System.Collections.Generic;

public class Extended_Public_6 : Skill_Extended, IP_SkillUse_Team
{
	public void SkillUseTeam(Skill skill)
	{
		if (skill.IsDamage && !skill.BasicSkill)
		{
			APChange--;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		APChange = 0;
	}
}
