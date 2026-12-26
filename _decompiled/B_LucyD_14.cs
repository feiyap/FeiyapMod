public class B_LucyD_14 : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		BattleSystem.instance.AllyTeam.AP -= base.StackNum;
		SelfDestroy();
	}
}
