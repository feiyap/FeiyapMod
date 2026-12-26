public class SkillWe_Count : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.Counting == 0)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		Counting = 1;
	}
}
