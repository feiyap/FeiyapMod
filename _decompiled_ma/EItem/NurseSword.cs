namespace EItem;

public class NurseSword : EquipBase, IP_BuffUpdate, IP_BattleEnd
{
	public void BattleEnd()
	{
		PlusPerStat.Damage = 0;
	}

	public void BuffUpdate(Buff MyBuff)
	{
		if (MyBuff != null && !MyBuff.BChar.NullCheck() && MyBuff.BChar == BChar)
		{
			int count = BChar.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, IsDisable: true).Count;
			int num = 4 * count;
			if (num > 40)
			{
				num = 40;
			}
			PlusPerStat.Damage = num;
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 15;
	}
}
