public class B_CamouflageCloak : Buff, IP_Dodge
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar)
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.PerfectDodge = true;
	}
}
