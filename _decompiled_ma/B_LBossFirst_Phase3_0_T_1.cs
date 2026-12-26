public class B_LBossFirst_Phase3_0_T_1 : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.DeadImmune = 7 * base.StackNum;
	}
}
