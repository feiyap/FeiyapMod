using GameDataEditor;

public class Extended_Golem_P_0 : Skill_Extended
{
	public override void Init()
	{
		MySkill.IsWaste = true;
		base.Init();
		MySkill.AutoDelete = 1;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Golem_Ex_0).Particle_Path;
	}
}
