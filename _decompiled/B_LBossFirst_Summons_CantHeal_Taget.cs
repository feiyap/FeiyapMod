public class B_LBossFirst_Summons_CantHeal_Taget : Buff, IP_DebuffResist
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusPerStat.Damage = 25;
		PlusPerStat.Heal = 50;
		PlusStat.CantHeal = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_F.IsDead)
		{
			SelfDestroy();
		}
	}

	public void Resist()
	{
		base.Usestate_F.Dead();
	}
}
