public class Scroll_Quick_Buff : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.spd = base.StackNum;
	}
}
