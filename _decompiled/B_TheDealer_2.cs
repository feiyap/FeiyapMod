public class B_TheDealer_2 : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = 15 * base.StackNum;
	}
}
