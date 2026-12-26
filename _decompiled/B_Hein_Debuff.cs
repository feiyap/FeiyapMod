public class B_Hein_Debuff : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -5 * base.StackNum;
	}
}
