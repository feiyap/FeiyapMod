public class B_LBossFirst_Phase3_Summon_T_Counter_T_0 : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && User.Info.Ally != BChar.Info.Ally && !NODEF)
		{
			User.Damage(BChar, 5, Cri: false, Pain: true);
			SelfDestroy();
		}
	}
}
