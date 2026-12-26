using System.Collections.Generic;

public class S_Leryn_3 : SkillExtended_LerynShield
{
	public override void Init()
	{
		base.Init();
	}

	public override void AddShieldPersent()
	{
		base.AddShieldPersent();
		base.Percent = 140;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].HP <= 0)
		{
			TargetBuff.Clear();
			base.Percent = 0;
			Targets[0].Heal(BChar, (int)Misc.PerToNum(BChar.GetStat.reg, 180f), Cri: false);
		}
		else
		{
			base.Percent = 140;
			base.SkillUseSingle(SkillD, Targets);
		}
	}

	public override string DescExtended(string desc)
	{
		return BaseDescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.reg, 180f)).ToString());
	}
}
