public class B_MissChain_13_T : Buff, IP_Hit
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.def = -50f;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1)
		{
			SelfStackDestroy();
		}
	}
}
