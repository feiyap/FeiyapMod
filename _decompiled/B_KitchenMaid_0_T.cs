public class B_KitchenMaid_0_T : Buff, IP_Healed
{
	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty == 2)
		{
			PlusPerStat.Heal = -50;
			PlusPerStat.Damage = -50;
		}
		else
		{
			PlusPerStat.Heal = -25;
			PlusPerStat.Damage = -25;
		}
	}

	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealNum >= 1)
		{
			SelfDestroy();
		}
	}
}
