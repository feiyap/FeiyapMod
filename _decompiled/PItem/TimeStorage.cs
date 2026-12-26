namespace PItem;

public class TimeStorage : PassiveItemBase, IP_TurnEnd, IP_PlayerTurn, IP_BattleEnd
{
	public int SaveAP;

	public void BattleEnd()
	{
		SaveAP = 0;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (SaveAP >= 1)
		{
			ShinyEffect();
		}
		BattleSystem.instance.AllyTeam.AP += SaveAP;
	}

	public void TurnEnd()
	{
		SaveAP = BattleSystem.instance.AllyTeam.AP;
		if (SaveAP >= 2)
		{
			SaveAP = 2;
		}
	}
}
