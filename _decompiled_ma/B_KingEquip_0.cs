public class B_KingEquip_0 : Buff, IP_SkillUseHand_Team
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (base.StackNum == 3 && skill.Master == BChar)
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		if (base.StackNum == 3)
		{
			PlusStat.PlusMPUse.PlusMP_Skills = -1;
		}
		else
		{
			PlusStat.PlusMPUse.PlusMP_Skills = 0;
		}
	}
}
