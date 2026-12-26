public class B_ProgramMaster_2_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = -15;
		PlusPerStat.Heal = -15;
	}

	public override string DescExtended()
	{
		return "";
	}
}
