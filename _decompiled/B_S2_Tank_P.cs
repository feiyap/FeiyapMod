public class B_S2_Tank_P : Buff, IP_DamageTake
{
	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty != 2)
		{
			SelfDestroy();
		}
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (User.HP <= 0 && !User.Dummy && !User.IsLucyNoC)
		{
			resist = true;
		}
	}
}
