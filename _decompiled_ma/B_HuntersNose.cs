public class B_HuntersNose : Buff, IP_SkillUse_User_After
{
	public void SkillUseAfter(Skill SkillD)
	{
		SelfDestroy();
	}
}
