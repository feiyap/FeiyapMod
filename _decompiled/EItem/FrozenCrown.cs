namespace EItem;

public class FrozenCrown : EquipBase, IP_BattleStart_UIOnBefore
{
	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Skill skill = null;
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.MySkill.Rare && item.Master.Info.KeyData == MyChar.KeyData)
			{
				skill = item;
			}
		}
		if (skill != null)
		{
			Ins.AllyTeam.Skills_Deck.Remove(skill);
			Ins.AllyTeam.Skills_Deck.Insert(0, skill);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 10;
		PlusPerStat.Heal = 10;
		PlusStat.cri = -10f;
		PlusStat.def = 5f;
	}
}
