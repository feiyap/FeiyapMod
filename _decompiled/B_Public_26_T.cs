public class B_Public_26_T : Buff, IP_SkillUse_User_After
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -40;
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (SkillD.IsDamage)
		{
			SelfDestroy();
		}
	}
}
