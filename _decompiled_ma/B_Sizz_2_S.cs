public class B_Sizz_2_S : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (15 * base.StackNum).ToString());
	}
}
