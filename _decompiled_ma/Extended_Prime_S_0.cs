using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Prime_S_0 : Skill_Extended
{
	private int Barrierhp;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", SkillBasePlus.Target_BaseDMG.ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = 0;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		Barrierhp = 0;
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			Barrierhp += ally.BarrierHP;
		}
		if (Barrierhp >= 1)
		{
			SkillBasePlus.Target_BaseDMG = (int)((float)Barrierhp * 1.7f);
			SkillParticleOn();
		}
		else
		{
			SkillBasePlus.Target_BaseDMG = 0;
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		FixedUpdate();
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		BattleSystem.DelayInputAfter(Del(DMG));
	}

	private IEnumerator Del(int dmg)
	{
		yield return new WaitForSeconds(0.2f);
		if (dmg <= 0)
		{
			yield break;
		}
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			foreach (Buff barrier in aliveChar.Barriers)
			{
				barrier.BarrierHP = 0;
			}
		}
	}
}
