namespace PItem;

public class BottleOfDemons : PassiveItemBase, IP_NearDeath, IP_TurnEnd, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 1;
	}

	public void NearDeath(BattleAlly Ally)
	{
		if (MyItem.UseStackNum != 0)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.AP++;
			MyItem.UseStackNum--;
			base.Deactiveitem = true;
		}
	}

	public void TurnEnd()
	{
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 1;
	}
}
