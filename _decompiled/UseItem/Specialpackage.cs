using System.Collections.Generic;
using GameDataEditor;

namespace UseItem;

public class Specialpackage : UseitemBase
{
	public override bool Use()
	{
		if (!SaveManager.NowData.GameOptions.CasualMode)
		{
			List<ItemBase> list = new List<ItemBase>();
			ItemBase item = ItemBase.GetItem(GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest);
			(item as Item_Equip)._Isidentify = true;
			(item as Item_Equip).Curse = EquipCurse.NewCurse(item as Item_Equip, GDEItemKeys.CurseList_Curse_oblivion);
			ItemBase item2 = ItemBase.GetItem(GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest);
			(item2 as Item_Equip)._Isidentify = true;
			(item2 as Item_Equip).Curse = EquipCurse.NewCurse(item2 as Item_Equip, GDEItemKeys.CurseList_Curse_confusion);
			ItemBase item3 = ItemBase.GetItem(GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest);
			(item3 as Item_Equip)._Isidentify = true;
			(item3 as Item_Equip).Curse = EquipCurse.NewCurse(item3 as Item_Equip, GDEItemKeys.CurseList_Curse_misfortune);
			ItemBase item4 = ItemBase.GetItem(GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest);
			(item4 as Item_Equip)._Isidentify = true;
			(item4 as Item_Equip).Curse = EquipCurse.NewCurse(item4 as Item_Equip, GDEItemKeys.CurseList_Curse_cantresist);
			list.Add(item);
			list.Add(item2);
			list.Add(item3);
			list.Add(item4);
			InventoryManager.Reward(list.Random(RandomClassKey.Specialpackage, 3));
			SaveManager.NowData.unlockList.UnlockItems.Add(item.itemkey);
		}
		else
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 600));
		}
		return true;
	}
}
