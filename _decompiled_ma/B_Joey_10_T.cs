public class B_Joey_10_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.HIT_DEBUFF = 15 * base.StackNum;
		PlusStat.HIT_DOT = 15 * base.StackNum;
	}

	public override void Init()
	{
		base.Init();
	}
}
