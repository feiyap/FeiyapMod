public class B_Hein_T_5 : Buff, IP_DamageTake
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", BChar.GetStat.atk.ToString());
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		_ = 1;
	}
}
