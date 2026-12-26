public class B_Queen_6 : Buff, IP_SkillUse_User_After
{
	public override void Init()
	{
		base.Init();
		if (View)
		{
			PlusPerStat.Damage = (int)((0f - BChar.GetStat.reg) * 1f);
		}
		else if (base.Usestate_F != null)
		{
			PlusPerStat.Damage = (int)((0f - base.Usestate_F.GetStat.reg) * 1f);
		}
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (SkillD.IsDamage)
		{
			SelfStackDestroy();
		}
	}
}
