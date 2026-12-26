public class B_Queen_10_T : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (NODEF)
		{
			resist = true;
			BChar.Heal(User, Dmg / 2, Cri: false);
		}
	}
}
