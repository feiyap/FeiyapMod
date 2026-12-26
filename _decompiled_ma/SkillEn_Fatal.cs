public class SkillEn_Fatal : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if ((MainSkill.IsDamage || MainSkill.IsHeal) && !MainSkill.Fatal && MainSkill.AP <= 2)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		Fatal = true;
	}
}
