public class B_Lucy_9 : Buff, IP_SkillUseHand_Team
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.IsLucyNoC)
		{
			Skill skill2 = skill.CloneSkill(Perfect: true, skill.Master);
			skill2.Counting = 9;
			BattleTeam.SkillRandomUse(BChar, skill2, Debuff: false, Quick: true, UseButton: false);
		}
	}
}
