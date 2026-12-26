using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tutorial_Illusionsword : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		_ = BattleSystem.instance.BattleExtended[0];
		BattleSystem.DelayInputAfter(TutoPlay());
	}

	public IEnumerator TutoPlay()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		(BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1).Tuto18flag = 1;
	}
}
