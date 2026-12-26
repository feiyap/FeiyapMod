public class B_Ilya_P : LucyBuff, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = new B_Ilya_P_Ex();
	}

	public void Turn1()
	{
		SelfDestroy();
	}
}
