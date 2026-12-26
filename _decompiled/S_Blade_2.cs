using System.Collections.Generic;

public class S_Blade_2 : Skill_Extended, IP_SkillUse_Target
{
	private List<BattleChar> temp = new List<BattleChar>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		BChar.Heal(BChar, DMG, Cri: false);
	}
}
