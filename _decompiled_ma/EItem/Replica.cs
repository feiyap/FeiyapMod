namespace EItem;

public class Replica : EquipBase, IP_BattleStart_UIOnBefore
{
	public override void Init()
	{
		base.Init();
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < MyChar.Equip.Count; i++)
		{
			if (MyChar.Equip[i] != null && MyChar.Equip[i] == MyItem)
			{
				num = i;
				break;
			}
		}
		for (int j = 0; j < MyChar.Equip.Count; j++)
		{
			if (MyChar.Equip[j] != null && MyChar.Equip[j] != MyItem)
			{
				num2 = j;
				break;
			}
		}
		if (num2 == -1 || num == -1)
		{
			return;
		}
		B_Replica obj = BChar.BuffAdd("B_Replica", BChar) as B_Replica;
		obj.Index = num;
		obj.Item = MyItem;
		if (ItemBase.GetItem(MyChar.Equip[num2].itemkey) is Item_Equip item_Equip)
		{
			MyChar.Equip[num] = item_Equip;
			if (item_Equip.ItemScript is IP_EquipItem && item_Equip.ItemScript is IP_EquipItem iP_EquipItem)
			{
				UIManager.inst.StartCoroutine(iP_EquipItem.ItemEquip(item_Equip));
			}
		}
	}
}
