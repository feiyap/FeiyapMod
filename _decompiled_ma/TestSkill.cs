using System.Collections.Generic;

public class TestSkill : Skill_Extended, IP_Hit, IP_SkillUse_Target
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		new List<BattleChar>();
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		new List<BattleChar>();
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		new List<BattleChar>();
	}
}
