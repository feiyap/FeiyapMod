public class B_GummanBoss_0_T : Buff, IP_Hit
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.crihit = 100;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && Cri)
		{
			SelfDestroy();
		}
	}
}
