public class SkillEn_Cri50 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage || MainSkill.IsHeal)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		PlusSkillStat.cri = 50f;
	}
}
