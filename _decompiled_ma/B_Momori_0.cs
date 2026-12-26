public class B_Momori_0 : Buff, IP_DamageTake
{
	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.DMGTaken = 40f;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		SelfStackDestroy();
	}
}
