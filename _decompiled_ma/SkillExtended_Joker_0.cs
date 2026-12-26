using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class SkillExtended_Joker_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		DiscardSingle(Click: false);
		BattleSystem.instance.AllyTeam.Draw();
	}

	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		BattleSystem.DelayInput(HitEffect());
	}

	public IEnumerator HitEffect()
	{
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Common_Rest) || ally.BuffFind(GDEItemKeys.Buff_B_Joker_1_T))
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_JokerCard_EffectAlly, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
				skill.PlusHit = true;
				skill.FreeUse = true;
				BattleSystem.instance.EnemyTeam.DummyChar.ParticleOut(MySkill, skill, ally);
			}
		}
		yield return new WaitForSecondsRealtime(1f);
	}

	public override IEnumerator DrawAction()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.BuffFind(GDEItemKeys.Buff_B_Joker_P_0) && !(enemy.BuffReturn(GDEItemKeys.Buff_B_Joker_P_0) as B_Joker_P_0).DrawFlag)
			{
				(enemy.BuffReturn(GDEItemKeys.Buff_B_Joker_P_0) as B_Joker_P_0).DrawFlag = true;
				yield return BattleText.InstBattleText_Co(enemy, ScriptLocalization.CharText_Enemy_Joker.DrawJoker);
			}
		}
	}
}
