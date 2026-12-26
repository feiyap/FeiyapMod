using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class Extended_Public_10 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_10_Ex).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.Targets.Any((BattleChar t) => t == BChar), (Skill skill) => skill.IsDamage, BattleSystem.instance.TurnNum).Count > 0)
		{
			PlusSkillStat.cri = 100f;
		}
		else
		{
			PlusSkillStat.cri = 0f;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.Targets.Any((BattleChar t) => t == BChar), (Skill skill) => skill.IsDamage, BattleSystem.instance.TurnNum).Count > 0)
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
