public class B_Queen_9_T : Buff, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		int num = HealNum / 2;
		if (num < 1)
		{
			return;
		}
		int num2 = 10000;
		BattleChar battleChar = null;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar != BChar && num2 > aliveChar.HP)
			{
				battleChar = aliveChar;
				num2 = aliveChar.HP;
			}
		}
		if (battleChar != null)
		{
			battleChar.Heal(BChar, num, Cri: false);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
		PlusStat.Strength = true;
		PlusStat.def = 50f;
	}
}
