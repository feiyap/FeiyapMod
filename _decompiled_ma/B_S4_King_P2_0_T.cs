public class B_S4_King_P2_0_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -4 * base.StackNum;
	}
}
