public class B_LBossFirst_Summons_CC_Taget : Buff, IP_DebuffResist
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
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
