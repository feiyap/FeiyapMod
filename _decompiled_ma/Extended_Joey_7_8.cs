using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Joey_7_8 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(BChar.GetStat.reg * 1.2f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		BattleSystem.instance.AllyTeam.partybarrier.BarrierHP += (int)(BChar.GetStat.reg * 1.2f);
	}
}
