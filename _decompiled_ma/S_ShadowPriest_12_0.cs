using GameDataEditor;

public class S_ShadowPriest_12_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (SkillBasePlus.Target_BaseDMG != 0)
		{
			SkillParticleOn();
		}
	}
}
