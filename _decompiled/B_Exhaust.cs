public class B_Exhaust : Buff
{
	public override void Init()
	{
		PlusStat.atk -= BChar.Info.get_stat.atk / 2f;
		base.Init();
	}
}
