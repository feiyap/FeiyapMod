using System.Collections.Generic;
using GameDataEditor;

public class S_Hein_9 : Skill_Extended, IP_DamageChange
{
	public bool flag;

	public override bool CanIgnoreTauntTarget(BattleChar IgnoreTauntTarget)
	{
		if (IgnoreTauntTarget.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0 || Misc.NumToPer(IgnoreTauntTarget.GetStat.maxhp, IgnoreTauntTarget.HP) <= 50f)
		{
			return true;
		}
		return base.CanIgnoreTauntTarget(IgnoreTauntTarget);
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
		OnePassive = true;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)BChar.GetStat.atk).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
		{
			SkillBasePlus.Target_BaseDMG = (int)BChar.GetStat.atk;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
		{
			if (!flag)
			{
				flag = true;
				SkillParticleOn();
				SkillBasePlusPreview.Target_BaseDMG = (int)BChar.GetStat.atk;
				NotCount = true;
			}
		}
		else if (flag)
		{
			flag = false;
			SkillParticleOff();
			SkillBasePlusPreview.Target_BaseDMG = 0;
			NotCount = false;
		}
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Misc.NumToPer(Target.GetStat.maxhp, Target.HP) <= 50f || Target.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0)
		{
			Cri = true;
		}
		return Damage;
	}
}
