using GameDataEditor;

public class BattleExtended_Fanatic : PassiveBase, IP_BattleEnd
{
	public void BattleEnd()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			for (int i = 0; i < item.Equip.Count; i++)
			{
				if (item.Equip[i] != null && item.Equip[i].itemkey == GDEItemKeys.Item_Equip_Torch_FanaticBoss)
				{
					item.Equip[i] = ItemBase.GetItem(GDEItemKeys.Item_Equip_Torch_FanaticBossUpgrade);
					if (!SaveManager.NowData.unlockList.FoundEquip.Contains(GDEItemKeys.Item_Equip_Torch_FanaticBossUpgrade))
					{
						SaveManager.NowData.unlockList.FoundEquip.Add(GDEItemKeys.Item_Equip_Torch_FanaticBossUpgrade);
					}
					break;
				}
			}
		}
	}
}
