public class B_PharosDPS_T_1 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = -10 * base.StackNum;
	}
}
