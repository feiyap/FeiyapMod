public class B_DeathBringer_0 : Buff, IP_DamageChange
{
	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Target == base.Usestate_L)
		{
			return Damage / 2;
		}
		return Damage;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}
}
