namespace EItem;

public class ThePressure : EquipBase, IP_BattleEnd, IP_FogDamageChange
{
	public void FogDamageChange(BattleChar Char, ref int FogDamage)
	{
		if (Char == BChar)
		{
			FogDamage *= 2;
		}
	}

	public override void Init()
	{
		PlusStat.maxhp = 5;
		PlusPerStat.Damage = 15;
		PlusStat.hit = 5f;
		base.Init();
	}

	public override void FixedUpdate()
	{
		if (BattleSystem.instance != null && BattleSystem.instance.FogTurn <= BattleSystem.instance.TurnNum)
		{
			PlusStat.maxhp = 0;
			PlusPerStat.Damage = 0;
			PlusStat.hit = 0f;
		}
		else
		{
			PlusStat.maxhp = 5;
			PlusPerStat.Damage = 15;
			PlusStat.hit = 5f;
		}
		base.FixedUpdate();
	}

	public void BattleEnd()
	{
		PlusStat.maxhp = 5;
		PlusPerStat.Damage = 15;
		PlusStat.hit = 5f;
	}
}
