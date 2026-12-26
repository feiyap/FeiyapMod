public class B_Gunner_0_S : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = 15 * base.StackNum;
	}
}
