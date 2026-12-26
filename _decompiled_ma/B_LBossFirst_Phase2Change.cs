public class B_LBossFirst_Phase2Change : Buff, IP_HPChange, IP_EnemyNewTurn
{
	public void EnemyNewTurn()
	{
		SelfDestroy();
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Char.HP = 1;
		}
	}
}
