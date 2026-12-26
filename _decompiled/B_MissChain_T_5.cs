public class B_MissChain_T_5 : Buff
{
	public override void Init()
	{
		PlusStat.DMGTaken = 20 * base.StackNum;
	}
}
