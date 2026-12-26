public class B_ProgramMaster_1_T : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -5f;
		PlusStat.cri = -5f;
		PlusPerStat.Damage = -15;
	}
}
