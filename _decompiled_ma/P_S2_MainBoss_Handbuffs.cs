public class P_S2_MainBoss_Handbuffs : Buff, IP_HPChange
{
	private bool _Broken;

	public bool Broken
	{
		get
		{
			return _Broken;
		}
		set
		{
			_Broken = value;
			PlusStat.Vanish = _Broken;
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Char.HP = 1;
			Broken = true;
		}
	}
}
