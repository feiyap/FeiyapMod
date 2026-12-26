public class B_TW_Blue_9_S : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Heal = 10 * base.StackNum;
		if (PlusPerStat.Heal > 25)
		{
			PlusPerStat.Heal = 25;
		}
	}
}
