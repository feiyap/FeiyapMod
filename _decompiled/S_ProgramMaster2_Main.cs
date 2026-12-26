using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_ProgramMaster2_Main : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0] is BattleAlly)
		{
			(Targets[0] as BattleAlly).ForceDead();
			BattleSystem.instance.StartCoroutine(Delay(Targets[0]));
		}
	}

	public IEnumerator Delay(BattleChar Target)
	{
		if (BattleSystem.instance.AllyTeam.AliveChars.Count == 0)
		{
			yield return new WaitForSecondsRealtime(1f);
		}
		if (Target is BattleAlly)
		{
			(Target as BattleAlly).UI.gameObject.SetActive(value: false);
		}
	}
}
