public class B_LucyC_4_S : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.6f)).ToString());
	}
}
