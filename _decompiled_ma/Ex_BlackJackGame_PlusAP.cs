public class Ex_BlackJackGame_PlusAP : Skill_Extended
{
	public override void Init()
	{
		NoClone = true;
		APChange = 1;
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
