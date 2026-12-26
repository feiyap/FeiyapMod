using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_SilverStein_8 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 1.15f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			PlusSkillStat.cri = 100f;
		}
		else
		{
			PlusSkillStat.cri = 0f;
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		int Mynum = 0;
		List<BattleEnemy> list = (hit as BattleEnemy).EnemyPosNum(out Mynum);
		List<BattleChar> list2 = new List<BattleChar>();
		if (Mynum != 0)
		{
			list2.Add(list[Mynum - 1]);
		}
		if (list.Count > Mynum + 1)
		{
			list2.Add(list[Mynum + 1]);
		}
		BattleSystem.instance.StartCoroutine(PlusAttack(list2, hit));
	}

	public IEnumerator PlusAttack(List<BattleChar> CharList, BattleChar hit)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		if (CharList.Count != 0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_8_0, BChar, BChar.MyTeam);
			if (hit.IsDead)
			{
				Skill_Extended skill_Extended = new Skill_Extended();
				skill_Extended.PlusSkillStat.cri = 100f;
				skill.ExtendedAdd(skill_Extended);
			}
			BChar.ParticleOut(MySkill, skill, CharList.Random(BChar.GetRandomClass().Main));
		}
	}
}
