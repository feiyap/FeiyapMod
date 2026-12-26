using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class SkillEn_Lian_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_SkillEn_Lian_0, BChar);
	}
}
