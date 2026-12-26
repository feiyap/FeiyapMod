using System.Collections.Generic;

public class Extended_MissChain_2 : MissChainPBase
{
	public override void FixedUpdate()
	{
		if (Misc.NumToPer(BChar.GetStat.maxhp, BChar.HP) <= 33f)
		{
			NotCount = true;
		}
		else
		{
			NotCount = false;
		}
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Fire)
		{
			int num = (int)Misc.PerToNum(BChar.GetStat.maxhp, 50f);
			BChar.Heal(BChar, num, Cri: false, Force: false, new BattleChar.ChineHeal());
			FireUse();
		}
	}
}
