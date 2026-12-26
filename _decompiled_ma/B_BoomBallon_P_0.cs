public class B_BoomBallon_P_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.spd = 1;
	}

	public override void FixedUpdate()
	{
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
