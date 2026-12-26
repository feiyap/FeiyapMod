public class B_LucyC_7_T : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 0.4f)).ToString());
	}
}
