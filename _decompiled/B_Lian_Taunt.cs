public class B_Lian_Taunt : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.AggroPer = 33 * base.StackNum;
	}
}
