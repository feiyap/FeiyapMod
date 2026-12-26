using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_LBossFirst_3 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0)
			{
				BattleSystem.DelayInput(Delay((BattleSystem.instance.EnemyTeam.AliveChars[i].BuffReturn(GDEItemKeys.Buff_B_LBossFirst_Summons_0) as B_LBossFirst_Summons_0).MainTarget, BattleSystem.instance.EnemyTeam.AliveChars[i]));
			}
		}
	}

	public IEnumerator Delay(BattleChar Mainchar, BattleChar AttackChar)
	{
		if (Mainchar.HP > 0)
		{
			yield return new WaitForSecondsRealtime(0.2f);
			Skill skill = AttackChar.Skills[0].CloneSkill(Perfect: true, AttackChar);
			skill.FreeUse = true;
			AttackChar.ParticleOut(skill, Mainchar);
		}
	}
}
