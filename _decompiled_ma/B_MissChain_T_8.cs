public class B_MissChain_T_8 : Buff
{
	public override void BuffStat()
	{
		PlusStat.RES_DOT = -14 * base.StackNum;
		base.BuffStat();
	}
}
