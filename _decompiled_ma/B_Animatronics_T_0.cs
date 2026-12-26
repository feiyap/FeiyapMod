public class B_Animatronics_T_0 : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -33 * base.StackNum;
	}
}
