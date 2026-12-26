public class B_Azar_T_1 : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		Azar_Ex_0.SwordAdd(BChar, base.StackNum);
		SelfDestroy();
	}
}
