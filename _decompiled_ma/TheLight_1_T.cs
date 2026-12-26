public class TheLight_1_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = -15 * base.StackNum;
		PlusStat.dod = -15 * base.StackNum;
	}
}
