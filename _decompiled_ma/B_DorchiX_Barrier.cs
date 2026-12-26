public class B_DorchiX_Barrier : Buff, IP_HPChange, IP_TurnEnd, IP_PlayerTurn
{
	public bool Turnflag;

	public override void Init()
	{
		base.Init();
		PlusStat.invincibility = true;
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.HP <= 1)
		{
			BChar.Info.Hp = 1;
		}
	}

	public void TurnEnd()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			SelfDestroy();
		}
	}

	void IP_PlayerTurn.Turn()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			SelfDestroy();
		}
	}
}
