using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_ShadowPriest_9 : SkillExtended_ShadowPriest
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData(GDEItemKeys.Skill_S_ShadowPriest_9_0).Effect_Target.DMG_Per)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			foreach (Buff buff in enemy.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false))
			{
				num += buff.StackNum;
			}
		}
		for (int i = 0; i < num; i++)
		{
			BattleSystem.DelayInputAfter(Attack(Targets[0]));
		}
	}

	public IEnumerator Attack(BattleChar Target)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_9_0, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		if (!Target.IsDead)
		{
			BChar.ParticleOut(MySkill, skill, Target);
		}
		else if (BattleSystem.instance.EnemyList.Count != 0)
		{
			BChar.ParticleOut(MySkill, skill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
		}
	}
}
