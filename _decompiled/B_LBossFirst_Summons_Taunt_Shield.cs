public class B_LBossFirst_Summons_Taunt_Shield : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = 40f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_F.IsDead)
		{
			SelfDestroy();
		}
	}
}
