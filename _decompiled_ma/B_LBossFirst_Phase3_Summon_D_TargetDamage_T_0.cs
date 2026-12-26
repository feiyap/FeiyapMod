public class B_LBossFirst_Phase3_Summon_D_TargetDamage_T_0 : Buff, IP_DeadAfter, IP_DamageTake
{
	private BattleChar lastattack;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (!User.IsLucyNoC)
		{
			lastattack = User;
		}
	}

	public void DeadAfter()
	{
		if (lastattack != null)
		{
			lastattack.Damage(BattleSystem.instance.DummyCharEnemy, 15, Cri: false, Pain: true);
		}
	}
}
