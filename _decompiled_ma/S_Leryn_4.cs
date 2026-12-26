using System.Collections.Generic;

public class S_Leryn_4 : SkillExtended_LerynShield
{
	public override void Init()
	{
		base.Init();
	}

	public override void AddShieldPersent()
	{
		base.AddShieldPersent();
		base.Percent = 90;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].HP >= 1)
		{
			int dmg = Targets[0].HP - 1;
			AddShield = Targets[0].Damage(BChar, dmg, Cri: false, Pain: true);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
