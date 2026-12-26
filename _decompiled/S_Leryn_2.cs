using System.Collections.Generic;

public class S_Leryn_2 : SkillExtended_LerynShield
{
	public override void Init()
	{
		base.Init();
	}

	public override void AddShieldPersent()
	{
		base.Percent = 66;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.Percent = 66;
		int num = 0;
		int num2 = 2;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.get_stat.maxhp == aliveChar.Info.Hp)
			{
				num++;
			}
		}
		if (num2 < num)
		{
			num = num2;
		}
		if (num > 0)
		{
			BattleSystem.instance.AllyTeam.AP += num;
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
