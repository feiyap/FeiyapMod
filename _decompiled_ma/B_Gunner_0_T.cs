public class B_Gunner_0_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -15 * base.StackNum;
	}
}
