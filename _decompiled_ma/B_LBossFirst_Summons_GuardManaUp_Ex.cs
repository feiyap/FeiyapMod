public class B_LBossFirst_Summons_GuardManaUp_Ex : Skill_Extended
{
	public BattleChar Mainbchar;

	public bool DestroySent;

	public override void Init()
	{
		base.Init();
		APChange = 1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Mainbchar == null || Mainbchar.IsDead || DestroySent)
		{
			SelfDestroy();
		}
	}
}
