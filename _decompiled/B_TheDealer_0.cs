public class B_TheDealer_0 : Buff, IP_Dodge, IP_Hit
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		SelfDestroy();
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		SelfDestroy();
	}

	public override void Init()
	{
		PlusStat.crihit = 50;
		base.Init();
	}
}
