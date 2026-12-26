using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_TheDealer_2_3 : Skill_Extended, IP_ParticleOut_After
{
	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		yield return new WaitForFixedUpdate();
		BattleSystem.DelayInputAfter(AfterAttack(Targets[0]));
	}

	private IEnumerator AfterAttack(BattleChar target)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		if (!target.NullCheck() && target.HP < 1)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
	}
}
