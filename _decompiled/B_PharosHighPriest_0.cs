public class B_PharosHighPriest_0 : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.HEALTaken = -35 * base.StackNum;
	}
}
