public class Protected : Buff
{
	public override void Init()
	{
		PlusStat.def = 80f;
	}

	public override void FixedUpdate()
	{
		if (base.Usestate_F.HP <= 0)
		{
			SelfDestroy();
		}
	}
}
