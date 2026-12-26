public class B_DoubleBarrel : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = (int)(2.5f * (float)base.StackNum);
	}
}
