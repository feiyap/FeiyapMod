public class B_Shotgun_0_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.crihit = 5 * base.StackNum;
	}
}
