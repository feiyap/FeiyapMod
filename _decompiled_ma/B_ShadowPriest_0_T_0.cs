public class B_ShadowPriest_0_T_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_DOT = -12 * base.StackNum;
	}
}
