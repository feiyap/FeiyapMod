public class B_Lian_6_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -7 * base.StackNum;
		PlusStat.crihit = 15 * base.StackNum;
	}
}
