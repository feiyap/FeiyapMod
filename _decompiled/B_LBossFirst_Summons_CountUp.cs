public class B_LBossFirst_Summons_CountUp : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = new B_LBossFirst_Summons_CountUp_Ex();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}
