public class B_SnowGiant_1 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = -15 * base.StackNum;
		PlusStat.cri = -5 * base.StackNum;
	}
}
