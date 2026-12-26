using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_AllyDoll_0 : Skill_Extended, IP_PlayerTurn
{
	private bool flag;

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		if (flag && (BChar as BattleAlly).MyBasicSkill.buttonData == MySkill)
		{
			BattleSystem.DelayInputAfter(Del());
			flag = false;
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForSeconds(0.2f);
		BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
		(BChar as BattleAlly).MyBasicSkill.buttonData.APChange = 1;
	}

	public void Turn()
	{
		BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
		(BChar as BattleAlly).MyBasicSkill.buttonData.APChange = 0;
		flag = true;
	}

	public override bool Terms()
	{
		if (BChar.HP >= 1)
		{
			return true;
		}
		return false;
	}
}
