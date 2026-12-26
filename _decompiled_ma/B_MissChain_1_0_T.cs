public class B_MissChain_1_0_T : Buff, IP_Hit
{
	public override void Init()
	{
		base.Init();
		PlusStat.PerfectShield = true;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1)
		{
			SelfDestroy();
		}
	}
}
