namespace PItem;

public class UnlimitedButton_Ex : Buff_Ex
{
	public override void BuffStat()
	{
		base.BuffStat();
		if (MainBuff != null)
		{
			if (PlusStat == null || PlusStat == MainBuff.PlusStat)
			{
				PlusStat = new Stat();
			}
			MainBuff.PlusStat.Clone(PlusStat);
			PlusStat = Stat.Statmultiplication(PlusStat, 0.33f);
			PlusPerStat = PerStat.Statmultiplication(MainBuff.PlusPerStat, 0.33f);
		}
	}
}
