public class B_PharosMage_T_2 : Buff, IP_Awake
{
	public void Awake()
	{
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar)
			{
				skill.Delete();
			}
		}
	}

	public override void FixedUpdate()
	{
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar)
			{
				skill.Delete();
			}
		}
	}
}
