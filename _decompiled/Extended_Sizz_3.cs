using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Sizz_3 : SizzSkill
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (base.ReturnBuff != null && base.ReturnBuff.Stack >= 2)
		{
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (base.ReturnBuff != null)
		{
			yield return new WaitForFixedUpdate();
			if (base.ReturnBuff.Stack >= 2)
			{
				base.ReturnBuff.Stack--;
				BChar.MyTeam.AP++;
			}
		}
	}
}
