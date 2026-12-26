using System.Collections.Generic;
using GameDataEditor;

public class S_Trisha_11 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 1.4f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void Special_PointerExit()
	{
		base.Special_PointerExit();
		SkillBasePlusPreview.Target_BaseDMG = 0;
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		if (Char.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
		{
			SkillBasePlusPreview.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.4f);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.MyTeam.AliveChars.Find((BattleChar a) => a.GetStat.Stun) != null)
		{
			SkillParticleOn();
			SkillBasePlusPreview.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.4f);
		}
		else
		{
			SkillParticleOff();
			SkillBasePlusPreview.Target_BaseDMG = 0;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = 0;
		if (BChar.MyTeam.AliveChars.Find((BattleChar a) => a.GetStat.Stun) != null)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.4f);
		}
		else if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.4f);
		}
	}
}
