namespace PItem;

public class RustyBall : PassiveItemBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.PlusCriDmg = 20f;
		PlusStat.PlusCriHeal = 20f;
	}
}
