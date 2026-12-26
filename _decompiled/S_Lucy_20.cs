using System.Collections.Generic;

public class S_Lucy_20 : Skill_Extended
{
	private int Dmg => (int)Misc.PerToNum(PlayData.Gold, 2.5f);

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Dmg.ToString());
	}

	public override void Init()
	{
		IsDamage = true;
		SkillBasePlus.Target_BaseDMG = Dmg;
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		IsDamage = true;
		SkillBasePlus.Target_BaseDMG = Dmg;
		base.SkillUseSingle(SkillD, Targets);
	}
}
