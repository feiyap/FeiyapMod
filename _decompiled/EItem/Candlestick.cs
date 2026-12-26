namespace EItem;

public class Candlestick : EquipBase, IP_BuffAdd
{
	private bool IsBuffAdding;

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusStat.hit = 5f;
		PlusStat.maxhp = 7;
		PlusStat.HIT_CC = 10f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!IsBuffAdding)
		{
			IsBuffAdding = true;
			if (BuffUser == BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 33))
			{
				BuffTaker.BuffAdd(addedbuff.BuffData.Key, BChar);
			}
			IsBuffAdding = false;
		}
	}
}
