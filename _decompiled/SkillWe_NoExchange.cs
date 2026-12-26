public class SkillWe_NoExchange : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.NoExchange)
		{
			return false;
		}
		return base.CanSkillEnforce(MainSkill);
	}

	public override void Init()
	{
		base.Init();
		NoExchange = true;
	}
}
