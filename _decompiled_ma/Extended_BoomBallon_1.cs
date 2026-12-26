public class Extended_BoomBallon_1 : Skill_Extended, IP_SkillUse_User_After
{
	public void SkillUseAfter(Skill SkillD)
	{
		if (!BChar.Dummy)
		{
			BChar.HP = 0;
		}
	}
}
