using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Queen_6 : Skill_Extended
{
	public bool flag;

	public override void HandInit()
	{
		base.HandInit();
		flag = false;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.85f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		flag = false;
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0)
		{
			BattleSystem.instance.StartCoroutine(After(Targets[0]));
			flag = true;
		}
	}

	public IEnumerator After(BattleChar Target)
	{
		Skill Tempskill = Skill.TempSkill(GDEItemKeys.Skill_S_Queen_6_0, BChar, BChar.MyTeam);
		Tempskill.FreeUse = true;
		Tempskill.PlusHit = true;
		yield return new WaitForSecondsRealtime(0.2f);
		if (Target.IsDead)
		{
			if (BattleSystem.instance.EnemyList.Count != 0)
			{
				BChar.ParticleOut(MySkill, Tempskill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
			}
		}
		else
		{
			BChar.ParticleOut(MySkill, Tempskill, Target);
		}
		flag = false;
		yield return null;
	}

	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		if (!flag && BattleSystem.instance.EnemyList.Count != 0)
		{
			BattleSystem.DelayInput(After(BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main)));
		}
	}
}
