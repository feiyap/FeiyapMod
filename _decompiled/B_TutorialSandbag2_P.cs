using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B_TutorialSandbag2_P : Buff, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		Queue_TutorialBattle1 queue_TutorialBattle = BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1;
		if (queue_TutorialBattle.Step == 7 && BattleSystem.instance.TurnNum == 5)
		{
			BattleSystem.DelayInput(Heal());
			BattleSystem.DelayInputAfter(queue_TutorialBattle.GetHealingGuageHealskill());
		}
	}

	public IEnumerator Heal()
	{
		yield return new WaitForSecondsRealtime(1f);
		BattleSystem.DelayInput((BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1).TutoPlay(16));
	}
}
