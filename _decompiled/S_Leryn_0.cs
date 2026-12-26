using System.Collections.Generic;

public class S_Leryn_0 : SkillExtended_LerynShield
{
	public override void AddShieldPersent()
	{
		base.AddShieldPersent();
		base.Percent = 100;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
			{
				num = i;
			}
		}
		List<BattleAlly> allyList = BattleSystem.instance.AllyList;
		List<BattleChar> list = new List<BattleChar>();
		if (num != 0)
		{
			list.Add(allyList[num - 1]);
		}
		else
		{
			list.Add(allyList[BattleSystem.instance.AllyTeam.AliveChars.Count - 1]);
		}
		if (list.Count != 0)
		{
			Targets.AddRange(list);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
