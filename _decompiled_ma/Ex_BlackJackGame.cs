public class Ex_BlackJackGame : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		if (B_CasinoGame.instance == null || B_CasinoGame.instance.DestroyBuff)
		{
			SelfDestroy();
			return;
		}
		NoClone = true;
		APChange = 1;
	}

	public override bool Terms()
	{
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.EnemyTurn)
		{
			return false;
		}
		return true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (B_CasinoGame.instance == null)
		{
			SelfDestroy();
		}
	}
}
