namespace EItem;

public class MagicThread : EquipBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = -10;
	}

	public void BattleStart(BattleSystem Ins)
	{
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.Master == BChar && item.IsHeal)
			{
				item.ExtendedAdd_Battle(new Extended_MagicThread());
			}
		}
	}
}
