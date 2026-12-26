namespace EItem;

public class Sunmoonstarcurse : EquipBase, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		if (MyItem != null)
		{
			MyItem.Curse = EquipCurse.RandomCurse(MyItem);
			MyItem._Isidentify = true;
		}
	}

	public void BattleEnd()
	{
		if (!(BattleSystem.instance != null) || !BattleSystem.instance.BossBattle)
		{
			return;
		}
		ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(3));
		while (MyChar.Equip.Find((ItemBase a) => a != null && a.itemkey == item.itemkey) != null)
		{
		}
		for (int num = 0; num < MyChar.Equip.Count; num++)
		{
			if (MyChar.Equip[num] != null && MyChar.Equip[num] == MyItem)
			{
				MyChar.Equip[num] = item;
				break;
			}
		}
	}
}
