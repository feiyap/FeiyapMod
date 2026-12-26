using System.Collections;
using System.Collections.Generic;

public class Extended_MissChain_T_4 : MissChainPBase
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		if (Fire)
		{
			BattleSystem.DelayInput(FireEffect());
		}
	}

	public IEnumerator FireEffect()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			foreach (Buff buff in enemy.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false))
			{
				foreach (StackBuff item in buff.StackInfo)
				{
					if (item.RemainTime != 0)
					{
						item.RemainTime++;
					}
				}
			}
			foreach (Buff buff2 in enemy.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false))
			{
				foreach (StackBuff item2 in buff2.StackInfo)
				{
					if (item2.RemainTime != 0)
					{
						item2.RemainTime++;
					}
				}
			}
		}
		yield return null;
	}
}
