public class SkillWe_AutoWaste : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AutoDelete >= 1)
		{
			return false;
		}
		return base.CanSkillEnforce(MainSkill);
	}

	public override void Init()
	{
		base.Init();
		MySkill.AutoDelete = 1;
	}
}
