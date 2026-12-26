public class B_MissChain_0 : Buff, IP_Hit
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1)
		{
			SelfStackDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = -40f;
	}
}
