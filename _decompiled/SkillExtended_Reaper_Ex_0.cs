using GameDataEditor;

public class SkillExtended_Reaper_Ex_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleNoTooltip = true;
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Reaper_Ex_0).Particle_Path;
		NoClone = true;
	}

	public override void TurnUpdate()
	{
		base.TurnUpdate();
		APChange--;
	}

	public override void FixedUpdate()
	{
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.ExtendedFind("SkillExtended_Reaper_Ex_0") != null)
			{
				if (skill != MySkill)
				{
					SelfDestroy();
				}
				return;
			}
		}
		base.FixedUpdate();
	}
}
