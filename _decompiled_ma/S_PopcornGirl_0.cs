using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_PopcornGirl_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.StartCoroutine(Co_Dead(SkillD, Targets));
	}

	private IEnumerator Co_Dead(Skill SkillD, List<BattleChar> Targets)
	{
		EventBattle_PopcornGirl eventBattle_PopcornGirl = BattleSystem.instance.BattleExtended.Find((PassiveBase i) => i is EventBattle_PopcornGirl) as EventBattle_PopcornGirl;
		if (PlayData.TSavedata.PopcornRewardInt == 0)
		{
			BattleSystem.DelayInput(eventBattle_PopcornGirl.Co_DialogueStart(2));
		}
		else
		{
			BattleSystem.DelayInput(eventBattle_PopcornGirl.Co_DialogueStart(1));
		}
		yield return new WaitUntil(() => UIManager.GetIsdialogue);
		yield return new WaitUntil(() => !UIManager.GetIsdialogue);
		base.SkillUseSingle(SkillD, Targets);
		BChar.Dead();
	}
}
