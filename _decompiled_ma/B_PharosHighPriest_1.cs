public class B_PharosHighPriest_1 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = 25 * base.StackNum;
	}
}
