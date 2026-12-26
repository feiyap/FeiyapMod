using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B_LBossFirst_Phase3_AttackBuff : Buff, IP_SkillUseHand_Team
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master.IsLucyNoC)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.EnemyCastSkills.Count; i++)
		{
			if (BattleSystem.instance.EnemyCastSkills[i].skill.MySkill.KeyID == BChar.Skills[7].MySkill.KeyID)
			{
				BattleSystem.instance.ActWindow.CastingWaste(BattleSystem.instance.EnemyCastSkills[i]);
				BattleSystem.instance.EnemyCastSkills.RemoveAt(i);
				BattleSystem.DelayInputAfter(Attack());
				break;
			}
		}
	}

	public IEnumerator Attack()
	{
		yield return new WaitForSecondsRealtime(0.25f);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 2 && BattleSystem.instance.AllyTeam.Skills.Count != 0 && !BattleSystem.instance.AllyTeam.Skills[0].Master.IsLucy)
		{
			list.Remove(BattleSystem.instance.AllyTeam.Skills[0].Master);
		}
		BChar.ParticleOut(BChar.Skills[7], list);
	}
}
