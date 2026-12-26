using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_LucyD_17_SwimDLC : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForSeconds(0.1f);
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.AllyTeam.AP == 0)
		{
			BattleSystem.instance.AllyTeam.AP += 3;
		}
		else
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
