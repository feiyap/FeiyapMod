using I2.Loc;

public class Extended_Hein_6_0 : Skill_Extended
{
	public override void DiscardSingle(bool Click)
	{
		SelfDestroy();
	}

	public override void UseWaste()
	{
		SelfDestroy();
	}

	public override void Init()
	{
		PlusSkillPerStat.Damage = 20;
	}

	public override string DescInit()
	{
		return base.DescInit();
	}

	public override string DescExtended(string desc)
	{
		return string.Concat(base.DescExtended(desc), "\n" + ScriptLocalization.CharText_Hein_Skill.Hein_6);
	}
}
