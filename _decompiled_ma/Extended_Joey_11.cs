using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Joey_11 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.5f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			num += ally.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, IsDisable: false).Count;
		}
		num /= 2;
		for (int i = 0; i < num; i++)
		{
			BattleSystem.DelayInputAfter(Effect());
		}
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSeconds(0.1f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Joey_11_0, BChar, BChar.MyTeam);
		Skill_Extended extended = new Skill_Extended();
		skill.ExtendedAdd(extended);
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
	}
}
