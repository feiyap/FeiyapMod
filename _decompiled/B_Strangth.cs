public class B_Strangth : Buff, IP_Hit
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
		PlusStat.Strength = true;
	}
}
