using System.Collections;
using GameDataEditor;
using UnityEngine;

public class S_Prime_11 : Skill_Extended, IP_SkillUse_Team, IP_SkillCastingStart
{
	public int LeftNum;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", LeftNum.ToString());
	}

	public override void HandInit()
	{
		base.HandInit();
		LeftNum = 3;
	}

	public override void Init()
	{
		base.Init();
		CountingExtedned = true;
		LeftNum = 3;
	}

	public IEnumerator Attack()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Prime_11, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		BChar.ParticleOut(MySkill, skill, BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
	}

	public void SkillUseTeam(Skill skill)
	{
		if (LeftNum >= 1 && MySkill.IsNowCounting && skill.IsHeal && BattleSystem.instance.EnemyList.Count != 0)
		{
			LeftNum--;
			BattleSystem.DelayInput(Attack());
		}
	}

	public void SkillCasting(CastingSkill ThisSkill)
	{
		LeftNum = 3;
	}
}
