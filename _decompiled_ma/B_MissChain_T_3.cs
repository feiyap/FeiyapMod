public class B_MissChain_T_3 : Buff, IP_HPChange
{
	public override void Init()
	{
		base.Init();
		if (base.StackNum >= 2 && BChar.HP <= 0)
		{
			BChar.HP = 1;
			SelfDestroy();
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (base.StackNum >= 2 && BChar.HP <= 0)
		{
			BChar.HP = 1;
			SelfDestroy();
		}
	}
}
