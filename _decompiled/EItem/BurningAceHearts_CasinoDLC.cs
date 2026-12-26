namespace EItem;

public class BurningAceHearts_CasinoDLC : EquipBase, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusPerStat.Damage = 10;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
		PlusStat.HIT_CC = 10f;
	}

	public void TurnEnd()
	{
		if (BChar.GetStat.Strength)
		{
			BChar.Heal(BChar, 8f, BChar.GetCri());
		}
	}
}
