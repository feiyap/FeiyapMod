using System.Collections.Generic;

public class S_MissChain_13 : MissChainPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public override bool Terms()
	{
		if (Fire)
		{
			return true;
		}
		return false;
	}
}
