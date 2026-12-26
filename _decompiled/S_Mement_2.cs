using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Mement_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Mement_2_S, BChar);
		BChar.MyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Mement_2_S, BChar);
		BChar.MyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Mement_2_S, BChar);
		BattleSystem.DelayInput(Plushit(Targets));
	}

	public IEnumerator Plushit(List<BattleChar> Targets)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		if (!Targets[0].IsDead)
		{
			BChar.ParticleOut(MySkill, MySkill, Targets[0]);
		}
		else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BChar.ParticleOut(MySkill, MySkill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
	}
}
