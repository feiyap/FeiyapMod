namespace PItem;

public class SixSideDice_CasinoDLC : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}

	public void Turn()
	{
		int num = RandomManager.RandomInt(BattleRandom.PassiveItem, 1, 7);
		base.Stack += num;
		if (base.Stack >= 6)
		{
			ShinyEffect();
			base.Stack = 0;
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
