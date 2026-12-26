public class SkillEn_MPMinus1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 3)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		APChange = -1;
	}
}
