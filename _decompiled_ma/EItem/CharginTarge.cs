namespace EItem;

public class CharginTarge : EquipBase, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 20;
		PlusStat.dod = -8f;
		PlusStat.hit = 3f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null && !BattleSystem.instance.BattleEndBool)
		{
			if (BChar.GetStat.Strength)
			{
				PlusPerStat.Damage = 15;
			}
			else
			{
				PlusPerStat.Damage = 0;
			}
		}
		else
		{
			PlusPerStat.Damage = 0;
		}
	}

	public void BattleEnd()
	{
		PlusPerStat.Damage = 0;
	}
}
