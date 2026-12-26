using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tutorial_Public7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(TutoPlay(10));
	}

	public IEnumerator TutoPlay(int Num)
	{
		yield return new WaitForSecondsRealtime(1.5f);
		BattleSystem.instance.Battledialogue.DialoguePlay(Num);
	}
}
