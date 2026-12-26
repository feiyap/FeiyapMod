public class B_Animatronics_1_T : Buff, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealNum >= 1)
		{
			SelfDestroy();
		}
	}
}
