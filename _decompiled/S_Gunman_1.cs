using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Gunman_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(AfterAttack(Targets[0]));
	}

	public IEnumerator AfterAttack(BattleChar Target)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		if (Target.HP >= 1)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_1, BChar, BChar.MyTeam);
			BChar.ParticleOut(skill, Target);
		}
	}
}
