using System.Collections.Generic;

public class S_Hein_13 : Skill_Extended
{
	public int PlusDamage => SkillBasePlus.Target_BaseDMG = (int)((double)BChar.GetStat.maxhp * 0.7 + (double)(BChar.GetStat.maxhp - BChar.HP) * 0.5);

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlus.Target_BaseDMG = PlusDamage;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SkillBasePlus.Target_BaseDMG = PlusDamage;
	}

	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		BChar.Heal(BChar, (int)((double)BChar.GetStat.maxhp * 0.25), Cri: false, Force: true);
	}
}
