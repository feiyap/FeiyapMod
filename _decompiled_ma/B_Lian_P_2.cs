public class B_Lian_P_2 : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		BattleSystem.instance.AllyTeam.AP++;
		SelfDestroy();
	}
}
