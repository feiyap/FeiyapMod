using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_SkillUnder5 : Skill_Extended
{
	private bool IsUnder5Effect;

	public virtual void Under5EffectUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Priest_Ex_P).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!IsUnder5Effect && BattleSystem.instance.AllyTeam.Skills.Count <= 5)
		{
			IsUnder5Effect = true;
			SkillParticleOn();
		}
		else if (IsUnder5Effect && BattleSystem.instance.AllyTeam.Skills.Count > 5)
		{
			IsUnder5Effect = false;
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count <= 5)
		{
			Under5EffectUseSingle(SkillD, Targets);
		}
	}
}
