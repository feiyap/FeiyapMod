namespace PItem;

public class SurgeStone : PassiveItemBase
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}
}
