public class B_Momori_8 : Buff
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.DMGTaken = -20f;
		PlusStat.Strength = true;
		PlusStat.RES_DOT = 50f;
		PlusStat.RES_CC = 50f;
		PlusStat.RES_DEBUFF = 50f;
		PlusStat.DeadImmune = 50;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
