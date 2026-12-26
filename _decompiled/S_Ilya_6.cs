using System.Collections.Generic;
using GameDataEditor;

public class S_Ilya_6 : SkillExtedned_IlyaP
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false).Count != 0)
			{
				flag = true;
				SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.4f);
				SkillParticleOn();
				break;
			}
		}
		if (!flag)
		{
			SkillParticleOff();
			SkillBasePlus.Target_BaseDMG = 0;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_Ilya_4_T))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			SkillParticleOff();
			SkillBasePlus.Target_BaseDMG = 0;
		}
		if (!flag)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.4f);
			SkillParticleOn();
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		if (!hit.BuffFind(GDEItemKeys.Buff_B_Ilya_4_T))
		{
			hit.BuffAdd(GDEItemKeys.Buff_B_Ilya_4_T, BChar);
		}
	}

	public override void IlyaWaste()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Ilya_4_T, BChar);
		}
	}
}
