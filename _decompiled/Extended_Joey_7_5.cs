using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Joey_7_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		BattleSystem.instance.AllyTeam.Draw(2);
	}
}
