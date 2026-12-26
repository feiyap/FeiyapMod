public class B_Hein_MainDebuff : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -5 * base.StackNum;
	}
}
