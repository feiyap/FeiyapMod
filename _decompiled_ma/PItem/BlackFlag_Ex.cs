namespace PItem;

public class BlackFlag_Ex : Buff_Ex
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -10f;
	}
}
