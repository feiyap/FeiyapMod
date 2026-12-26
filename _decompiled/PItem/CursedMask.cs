namespace PItem;

public class CursedMask : PassiveItemBase
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}
}
