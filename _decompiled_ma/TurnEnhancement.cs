using GameDataEditor;

public class TurnEnhancement : Skill_Extended, IP_TurnEnd
{
	public bool Active;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
		Active = false;
	}

	public void TurnEnd()
	{
		if (!Active)
		{
			TurnEndActive();
			Active = true;
		}
	}

	public virtual void TurnEndActive()
	{
		SkillParticleOn();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Active)
		{
			SkillParticleOn();
		}
	}
}
