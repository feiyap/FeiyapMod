using System.Collections.Generic;
using GameDataEditor;

public class Extended_Trisha_1 : Skill_Extended, IP_DamageChange_sumoperation
{
	private bool useflag;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BChar.MyTeam.Skills.Find((Skill a) => a != MySkill && a.Master == BChar) == null)
		{
			PlusSkillStat.cri = 100f;
		}
		else
		{
			PlusSkillStat.cri = 0f;
		}
		useflag = true;
	}

	public override void FixedUpdate()
	{
		if (!(BChar == null) && BChar.MyTeam != null && !useflag)
		{
			if (BChar.MyTeam.Skills.Find((Skill a) => a != MySkill && a.Master == BChar) == null)
			{
				PlusSkillStat.cri = 100f;
				SkillParticleOn();
			}
			else
			{
				PlusSkillStat.cri = 0f;
				SkillParticleOff();
			}
		}
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		float num = MySkill.GetCriPer(Target);
		int num2 = 0;
		if (num > 100f)
		{
			num2 = (int)(num - 100f);
		}
		if (num2 > 0)
		{
			PlusDamage = BattleChar.CalculationResult(Damage, num2, 0);
		}
	}
}
