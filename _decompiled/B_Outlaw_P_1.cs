public class B_Outlaw_P_1 : Buff, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		PlusStat.DMGTaken = -90f;
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
