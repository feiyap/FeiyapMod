public class B_Control_2_1_T : Buff
{
	public override void BuffStat()
	{
		PlusStat.crihit = 15 * base.StackNum;
		base.BuffStat();
	}
}
