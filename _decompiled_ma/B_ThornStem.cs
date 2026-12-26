public class B_ThornStem : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		SelfDestroy();
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.DMGTaken = 50f;
	}
}
