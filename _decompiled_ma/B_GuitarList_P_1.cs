public class B_GuitarList_P_1 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 20;
	}

	public override void FixedUpdate()
	{
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
