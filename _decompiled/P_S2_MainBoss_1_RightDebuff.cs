public class P_S2_MainBoss_1_RightDebuff : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
	}

	public override void Init()
	{
		PlusStat.PlusMPUse.PlusMP_Skills = base.StackNum * 2;
		base.Init();
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (base.StackNum * 2).ToString()).ToString();
	}
}
