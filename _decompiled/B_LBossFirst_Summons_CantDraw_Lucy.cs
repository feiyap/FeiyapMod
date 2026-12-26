public class B_LBossFirst_Summons_CantDraw_Lucy : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_F == null || base.Usestate_F.IsDead)
		{
			SelfDestroy();
		}
	}
}
