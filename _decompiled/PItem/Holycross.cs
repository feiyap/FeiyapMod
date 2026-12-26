namespace PItem;

public class Holycross : PassiveItemBase, IP_BuffAdd, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!addedbuff.IsHide && !base.Deactiveitem && addedbuff.BarrierHP >= 1)
		{
			addedbuff.BarrierHP += 9;
			base.Deactiveitem = true;
			ShinyEffect();
		}
	}

	public void TurnEnd()
	{
		base.Deactiveitem = false;
	}
}
