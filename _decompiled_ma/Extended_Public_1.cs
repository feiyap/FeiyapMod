using System.Collections.Generic;
using System.Linq;
using GameDataEditor;

public class Extended_Public_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_10_Ex).Particle_Path;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.WhoUse == BChar, (Skill s) => !s.FreeUse, BattleSystem.instance.TurnNum).Any())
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
		if (BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.WhoUse == BChar, (Skill s) => !s.FreeUse, BattleSystem.instance.TurnNum).Any())
		{
			SkillParticleOn();
			PlusSkillStat.cri = 100f;
		}
		else
		{
			SkillParticleOff();
			PlusSkillStat.cri = 0f;
		}
	}
}
