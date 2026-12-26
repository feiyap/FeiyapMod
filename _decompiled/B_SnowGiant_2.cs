public class B_SnowGiant_2 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -5 * base.StackNum;
	}
}
