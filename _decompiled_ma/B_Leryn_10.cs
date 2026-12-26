public class B_Leryn_10 : Buff, IP_TurnEnd
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		NoShowTimeNum_Tooltip = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null && !BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On && (BattleSystem.instance.AllyTeam.Skills_Deck.Count != 0 || BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count != 0) && !BattleSystem.instance.AllyTeam.CantDraw && BattleSystem.instance.AllyTeam.Skills.Count <= 4)
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
