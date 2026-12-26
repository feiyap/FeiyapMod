public class B_Fugitive_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -10 * base.StackNum;
	}
}
