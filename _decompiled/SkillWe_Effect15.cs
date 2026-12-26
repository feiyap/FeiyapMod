public class SkillWe_Effect15 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (IsDamage || IsHeal)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -15;
		PlusPerStat.Heal = -15;
	}
}
