public class B_Potion_Devil_T_2 : Buff, IP_HealChange
{
	public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
	{
		BChar.Damage(BChar, HealNum, Cri: false);
		HealNum = 0;
		SelfStackDestroy();
	}
}
