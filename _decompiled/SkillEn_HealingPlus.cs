public class SkillEn_HealingPlus : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsHeal && MainSkill.TargetHeal >= 1)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		PlusSkillPerFinal.Heal = 20;
	}
}
