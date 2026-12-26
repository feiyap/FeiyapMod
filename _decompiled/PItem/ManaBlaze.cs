namespace PItem;

public class ManaBlaze : PassiveItemBase, IP_BattleStart_Ones, IP_PlayerTurn
{
	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		PlusStat.MPR = 2;
		base.Deactiveitem = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum != 0)
		{
			PlusStat.MPR = 0;
		}
	}
}
