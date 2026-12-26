public class B_S4_King_P2Start_1_T : Buff
{
	public int BuffPer = 20;

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (BuffPer * base.StackNum).ToString());
	}
}
