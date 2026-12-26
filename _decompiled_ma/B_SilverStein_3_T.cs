public class B_SilverStein_3_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = 6 * base.StackNum;
	}
}
