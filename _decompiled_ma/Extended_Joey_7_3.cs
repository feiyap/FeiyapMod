using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Joey_7_3 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(BChar.GetStat.reg * 0.7f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Heal());
	}

	public IEnumerator Heal()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BChar, 70, 0, (int)BChar.GetStat.cri - 10);
		}
	}
}
