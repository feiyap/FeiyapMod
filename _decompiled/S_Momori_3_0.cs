using System.Collections.Generic;

public class S_Momori_3_0 : Skill_Momori
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString());
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		BattleSystem.DelayInput(P_Momori.MomoriPAdd(BChar, (int)(BChar.GetStat.atk * 0.5f)));
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0] is BattleEnemy)
		{
			if ((Targets[0] as BattleEnemy).istaunt)
			{
				foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
				{
					if (enemy != Targets[0] && enemy.istaunt)
					{
						Targets.Add(enemy);
					}
				}
			}
			else
			{
				foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
				{
					if (enemy2 != Targets[0] && !enemy2.istaunt)
					{
						Targets.Add(enemy2);
					}
				}
			}
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
