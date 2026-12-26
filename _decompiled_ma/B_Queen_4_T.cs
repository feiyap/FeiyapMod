public class B_Queen_4_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		if (View)
		{
			PlusStat.dod = 0f - BChar.GetStat.reg * 1.5f;
		}
		else if (base.Usestate_F != null)
		{
			PlusStat.dod = 0f - base.Usestate_F.GetStat.reg * 1.5f;
		}
	}
}
