public class B_Swimsuit_SwimDLC : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = 6 * base.StackNum;
	}
}
