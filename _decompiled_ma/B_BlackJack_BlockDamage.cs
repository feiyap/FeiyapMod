public class B_BlackJack_BlockDamage : Buff, IP_TurnEnd
{
	public override void Init()
	{
		PlusStat.DMGTaken = 50f;
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
