public class B_LBossFirst_Phase3_Summon_T_HealStun_T_0 : Buff, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealNum >= 1)
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
		PlusStat.HEALTaken = -50f;
	}
}
