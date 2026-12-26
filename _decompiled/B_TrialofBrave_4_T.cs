public class B_TrialofBrave_4_T : Buff, IP_Hit
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = -15f;
		PlusStat.dod = -15f;
		if (PlayData.TSavedata.StageNum >= 3)
		{
			PlusStat.def = -25f;
			PlusStat.dod = -25f;
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg > 1)
		{
			SelfStackDestroy();
		}
	}
}
