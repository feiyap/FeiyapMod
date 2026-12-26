public class B_Gunman_3_T : Buff, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealNum >= 1)
		{
			SelfDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
	}
}
