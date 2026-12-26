public class B_Momori_7_S : Buff, IP_DamageTakeChange
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.cri = 15f;
		PlusStat.crihit = -100;
		PlusStat.RES_CC = 15f;
		PlusStat.RES_DEBUFF = 15f;
		PlusStat.RES_DOT = 15f;
	}

	public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (!NODEF)
		{
			BattleSystem.DelayInput(P_Momori.MomoriPAdd(BChar, Dmg));
			return 0;
		}
		return Dmg;
	}
}
