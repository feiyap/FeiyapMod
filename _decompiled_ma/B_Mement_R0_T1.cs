using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B_Mement_R0_T1 : Buff, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.BasicSkill)
		{
			BattleSystem.DelayInput(Delay(SkillD, Targets));
		}
	}

	public IEnumerator Delay(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.Master == BChar && SkillD.BasicSkill)
		{
			yield return new WaitForSecondsRealtime(0.1f);
			if (Targets != null && Targets.Count != 0)
			{
				yield return BattleSystem.instance.ForceAction(SkillD.CloneSkill(Perfect: true, SkillD.Master), Targets[0], UseButton: false, Debuff: false, Quick: true);
			}
			else
			{
				yield return BattleSystem.instance.SkillRandomUseIenum(SkillD.Master, SkillD.CloneSkill(Perfect: true, SkillD.Master), Debuff: false, Quick: true, UseButton: false);
			}
		}
	}
}
