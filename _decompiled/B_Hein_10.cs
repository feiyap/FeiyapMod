public class B_Hein_10 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -4 * base.StackNum;
	}
}
