public class Ex_LucyD_21 : Skill_Extended, IP_PlayerTurn_1, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		SelfDestroy();
	}

	public override bool Terms()
	{
		if (MySkill.FreeUse)
		{
			return true;
		}
		return false;
	}

	public void Turn1()
	{
		SelfDestroy();
	}
}
