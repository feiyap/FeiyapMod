public class B_LBossFirst_Summons_DotImmun_Ally : Buff, IP_DamageTakeChange
{
	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (NODEF)
		{
			Dmg = 1;
		}
		return Dmg;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_F.IsDead)
		{
			SelfDestroy();
		}
	}
}
