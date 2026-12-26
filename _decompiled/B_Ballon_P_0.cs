public class B_Ballon_P_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = 15f;
	}

	public override void FixedUpdate()
	{
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
