public class B_HealBallon_P_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
	}

	public override void FixedUpdate()
	{
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
