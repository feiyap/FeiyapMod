public class B_BrokenArrow : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = new B_BrokenArrow_0();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		SelfDestroy();
	}
}
