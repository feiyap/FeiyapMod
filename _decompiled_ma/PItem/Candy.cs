namespace PItem;

public class Candy : PassiveItemBase, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void TurnEnd()
	{
		ShinyEffect();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.Heal(BattleSystem.instance.DummyChar, 2f, Cri: false);
		}
	}
}
