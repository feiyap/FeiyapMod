public class B_Prime_11_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -5 * base.StackNum;
	}
}
