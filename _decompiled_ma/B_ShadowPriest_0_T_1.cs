public class B_ShadowPriest_0_T_1 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_DOT = 12 * base.StackNum;
	}
}
