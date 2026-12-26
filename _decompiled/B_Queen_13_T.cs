public class B_Queen_13_T : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		PlusStat.PlusMPUse.PlusMP_Skills = -3;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar)
		{
			SelfDestroy();
		}
	}
}
