using GameDataEditor;

public class Extended_PharosHealer_T_2_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_PharosHealer_Ex_0).Particle_Path;
		MySkill.Counting += 2;
		MySkill.NoExchange = true;
	}
}
