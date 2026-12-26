public class B_Momori_6_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.HEALTaken = 33f;
		PlusStat.Strength = true;
		PlusPerStat.Damage = 10;
	}
}
