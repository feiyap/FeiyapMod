public class B_Dooooooom : Buff, IP_SkillUseHand_Team
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 15))
		{
			BChar.MyTeam.Skills.Random(BChar.GetRandomClass().Main).Delete();
		}
	}
}
