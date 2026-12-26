public class B_Priest_3_T_0 : Buff
{
	public override void Init()
	{
		PlusStat.def = -15 * base.StackNum;
	}
}
