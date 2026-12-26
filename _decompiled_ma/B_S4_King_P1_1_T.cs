public class B_S4_King_P1_1_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.HEALTaken = -33 * base.StackNum;
	}
}
