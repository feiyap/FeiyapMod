public class B_BrightShield : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.cri = 40f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!BChar.GetStat.Strength)
		{
			SelfDestroy();
		}
	}
}
