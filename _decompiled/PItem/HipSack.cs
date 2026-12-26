using System.Collections;

namespace PItem;

public class HipSack : PassiveItemBase, IP_PlayerTurn, IP_UsedDeckToDeck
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
			BattleSystem.instance.AllyTeam.Draw();
			base.Deactiveitem = true;
		}
	}

	public IEnumerator UsedDeckToDeck()
	{
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count >= 20)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.Draw();
		}
		yield return null;
	}
}
