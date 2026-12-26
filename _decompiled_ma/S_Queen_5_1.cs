using System.Collections.Generic;

public class S_Queen_5_1 : Skill_Extended, IP_ParticleOut_Before
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		IsDamage = true;
		if (BattleSystem.instance.AllyTeam.Skills.Count != 0)
		{
			SkillBasePlus.Target_BaseDMG = BattleSystem.instance.AllyTeam.Skills.Count * 4;
		}
		else
		{
			SkillBasePlus.Target_BaseDMG = 1;
		}
	}
}
