using GameDataEditor;

public class S_TW_LinkedSkill : Skill_Extended
{
	private Skill Mainskill;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_MissChain_Ex_P).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillParticleOn();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill && (i == 0 || BattleSystem.instance.AllyTeam.Skills[i - 1] != Mainskill))
			{
				SelfDestroy();
			}
		}
	}

	public virtual void Linked(Skill MainSkill)
	{
		Mainskill = MainSkill;
	}
}
