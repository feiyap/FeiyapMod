using System.Collections.Generic;

public class S_Potion_Cycle : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.DiscardCount += 3;
	}
}
