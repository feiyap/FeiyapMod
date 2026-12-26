public class TheLight_2_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.crihit = 10 * base.StackNum;
	}
}
