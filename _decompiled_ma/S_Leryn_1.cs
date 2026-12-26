using System.Collections.Generic;

public class S_Leryn_1 : SkillExtended_LerynShield
{
	public override void AddShieldPersent()
	{
		base.Percent = 155;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.Percent = 155;
		base.SkillUseSingle(SkillD, Targets);
	}
}
