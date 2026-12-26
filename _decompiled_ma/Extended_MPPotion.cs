using System.Collections.Generic;

public class Extended_MPPotion : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Targets[0].Overload = 0;
		Targets[0].MyTeam.AP += 2;
	}
}
