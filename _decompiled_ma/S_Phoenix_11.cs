using System.Collections.Generic;
using System.Linq;

public class S_Phoenix_11 : Skill_Extended
{
	public bool UseFlag;

	public override bool Terms()
	{
		if (MySkill.FreeUse)
		{
			return base.Terms();
		}
		if (BattleSystem.instance != null && BattleSystem.instance.BattleLogs.getSkills(null, (Skill skill) => skill.UsedApNum >= 3, BChar.BattleInfo.TurnNum).Any())
		{
			return base.Terms();
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
	}
}
