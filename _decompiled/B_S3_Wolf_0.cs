public class B_S3_Wolf_0 : Buff, IP_Hit, IP_Dodge
{
	public override void Init()
	{
		base.Init();
		PlusStat.PerfectDodge = true;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.SkillData.UsedApNum >= 1)
		{
			SelfDestroy(Fast: true);
		}
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar && SP.SkillData.UsedApNum >= 1)
		{
			SelfDestroy(Fast: true);
		}
	}
}
