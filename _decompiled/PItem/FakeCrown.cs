namespace PItem;

public class FakeCrown : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.DiscardCount += 4;
			base.Deactiveitem = true;
		}
	}
}
