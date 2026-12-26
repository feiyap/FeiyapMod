public class B_StellarHand : Buff
{
	public override void BuffStat()
	{
		PlusStat.hit = -5f;
		PlusStat.cri = -5f;
		base.BuffStat();
	}
}
