namespace PItem;

public class Sign : PassiveItemBase
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}
}
