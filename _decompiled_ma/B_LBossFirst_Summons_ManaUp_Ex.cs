public class B_LBossFirst_Summons_ManaUp_Ex : Skill_Extended
{
	public BattleChar Mainbchar;

	public override void Init()
	{
		base.Init();
		APChange = 1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Mainbchar == null || Mainbchar.IsDead)
		{
			SelfDestroy();
		}
	}
}
