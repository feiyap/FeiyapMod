namespace PItem;

public class GhostCoin : PassiveItemBase, IP_BuffAdd, IP_BuffRemove
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffUser != BattleSystem.instance.DummyCharEnemy && BuffTaker is BattleEnemy && !(BuffTaker as BattleEnemy).istaunt && addedbuff.BuffData.TauntStat)
		{
			BuffTaker.BuffAdd("B_GhostCoin", BattleSystem.instance.DummyChar);
		}
	}

	public void BuffRemove(BattleChar buffMaster, Buff buff)
	{
		if (buffMaster is BattleEnemy && buff.BuffData.TauntStat)
		{
			buffMaster.BuffAdd("B_GhostCoin", BattleSystem.instance.DummyChar);
		}
	}
}
