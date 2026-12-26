using System.Collections.Generic;

public class Extended_Priest_10 : PriestPBase
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.7f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> globalChar = BattleSystem.instance.GetGlobalChar();
		globalChar.Remove(Targets[0]);
		foreach (BattleChar item in globalChar)
		{
			if (item != BChar)
			{
				item.Heal(BChar, 70, 0, 0);
			}
		}
	}

	public override void FixedUpdate()
	{
		if (PassiveDraw)
		{
			APChange = -1;
		}
		else
		{
			APChange = 0;
		}
		base.FixedUpdate();
	}
}
