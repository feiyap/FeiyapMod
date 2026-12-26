public class P_Dorchi : Buff, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		((BChar as BattleEnemy).MyComponent as C_Dorchi).BattleStart.Activate();
	}
}
