public class B_Potion_Mana : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		BChar.MyTeam.AP += base.StackNum;
		SelfDestroy();
	}
}
