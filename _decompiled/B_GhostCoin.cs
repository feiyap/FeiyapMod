public class B_GhostCoin : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -10 * base.StackNum;
	}
}
