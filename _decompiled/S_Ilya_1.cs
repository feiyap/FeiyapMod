using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_Ilya_1 : SkillExtedned_IlyaP, IP_Discard
{
	public int UseNum;

	private Skill Last;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.75f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		UseNum = 0;
	}

	public override void HandInit()
	{
		base.HandInit();
		UseNum = 0;
	}

	public override void UsedDeckInit()
	{
		base.UsedDeckInit();
		UseNum = 0;
	}

	public override void FixedUpdate()
	{
		APChange = -UseNum;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		UseNum = 0;
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
		if (skill != Last && skill != MySkill)
		{
			BattleSystem.DelayInput(Discard());
			Last = skill;
		}
	}

	public override void IlyaWaste()
	{
		for (int i = 0; i < MySkill.AP; i++)
		{
			BattleSystem.DelayInput(Damage());
		}
		UseNum = 0;
	}

	public IEnumerator Discard()
	{
		UseNum++;
		yield return null;
	}

	public IEnumerator Damage()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Ilya_1_0, BChar, BChar.MyTeam);
		new Skill_Extended();
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		yield return new WaitForSecondsRealtime(0.2f);
	}
}
