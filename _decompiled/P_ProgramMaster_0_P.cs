public class P_ProgramMaster_0_P : Buff, IP_DamageTakeChange_sumoperation, IP_BuffAdd
{
	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (addedbuff.PlusStat.Stun && BuffTaker == BChar)
		{
			BChar.Dead();
		}
	}

	public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (Hit == BChar && NODEF)
		{
			PlusDmg = Dmg;
		}
	}
}
