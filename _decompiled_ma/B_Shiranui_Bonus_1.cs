public class B_Shiranui_Bonus_1 : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && !resist)
		{
			resist = true;
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
