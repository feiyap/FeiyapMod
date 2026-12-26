public class B_TheDealer_1 : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		PlusStat.PlusMPUse.PlusMP_Skills = 2;
		PlusStat.crihit = 5;
		base.Init();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar)
		{
			BattleSystem.instance.AllyTeam.AP += 2;
		}
	}
}
