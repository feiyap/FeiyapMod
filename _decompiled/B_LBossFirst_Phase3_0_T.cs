public class B_LBossFirst_Phase3_0_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -2 * base.StackNum;
		PlusStat.cri = -2 * base.StackNum;
	}
}
