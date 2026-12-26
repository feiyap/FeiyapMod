public class B_MissChain_T_4 : Buff
{
	public override void Init()
	{
		PlusStat.dod = -4 * base.StackNum;
	}
}
