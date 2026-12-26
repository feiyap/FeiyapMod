using GameDataEditor;

public class Extended_Prime_S_5 : Skill_Extended
{
	public bool Charge;

	public bool BeforeCharge;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.BarrierHP >= 1)
		{
			Charge = true;
		}
		else
		{
			Charge = false;
		}
		if (Charge != BeforeCharge)
		{
			if (Charge)
			{
				SkillBuffAdd(GDEItemKeys.Buff_B_Prime_5_T);
				SkillParticleOn();
			}
			else
			{
				TargetBuff.Clear();
				SkillParticleOff();
			}
			BeforeCharge = Charge;
		}
	}
}
