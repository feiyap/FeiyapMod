public class B_SkillEn_Lian_0 : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = new SkillEn_Lian_0_0();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Counting >= 1)
		{
			SelfDestroy();
		}
	}
}
