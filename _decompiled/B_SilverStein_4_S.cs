public class B_SilverStein_4_S : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 35f) * base.StackNum).ToString());
	}
}
