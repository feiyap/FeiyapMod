public class B_Joey_T_8 : Buff
{
	public override void Init()
	{
		PlusStat.RES_CC = -20 * base.StackNum;
		PlusStat.RES_DEBUFF = -20 * base.StackNum;
		PlusStat.RES_DOT = -20 * base.StackNum;
		PlusStat.cri = -10 * base.StackNum;
		PlusStat.DMGTaken = 5 * base.StackNum;
	}
}
