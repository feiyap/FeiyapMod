public class Common_Buff_CCRsis : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void BuffStat()
	{
		PlusStat.RES_CC = 10 * base.StackNum;
		base.BuffStat();
	}
}
