public class B_ShadowPriest_3_T : Buff
{
	public override void Init()
	{
		PlusStat.RES_DOT = 33f;
		BarrierHP += (int)Misc.PerToNum(base.Usestate_L.GetStat.atk, 125f);
		base.Init();
	}

	public override void DestroyByTurn()
	{
		base.DestroyByTurn();
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			aliveChar.Damage(BChar, BarrierHP, Cri: false);
		}
	}
}
