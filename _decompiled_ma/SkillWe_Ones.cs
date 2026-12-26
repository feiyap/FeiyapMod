public class SkillWe_Ones : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.Disposable && !MainSkill.isExcept)
		{
			return false;
		}
		return true;
	}

	public override void Init()
	{
		base.Init();
		Disposable = true;
	}
}
