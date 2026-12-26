using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;

public class SpecialStoreSave : BaseEventClass
{
	[XmlIgnore]
	public List<ItemBase> StoreItems = new List<ItemBase>();

	public List<Data_Item> Data_StoreItems = new List<Data_Item>();

	public List<ItemBase> Data_StoreItems_Equip = new List<ItemBase>();

	public int IdenfityGold;

	public override void Save()
	{
		base.Save();
		Data_StoreItems = new List<Data_Item>();
		Data_StoreItems_Equip = new List<ItemBase>();
		foreach (ItemBase storeItem in StoreItems)
		{
			if (storeItem != null)
			{
				if (!(storeItem is Item_Equip))
				{
					Data_StoreItems.Add(TempSaveData.ItemToData(storeItem));
				}
				else
				{
					Data_StoreItems_Equip.Add(storeItem);
				}
			}
		}
	}

	public override void Load()
	{
		base.Load();
		StoreItems = new List<ItemBase>();
		for (int i = 0; i < Data_StoreItems.Count; i++)
		{
			if (Data_StoreItems[i].Skill)
			{
				StoreItems.Add(ItemBase.GetItem(new GDESkillData(Data_StoreItems[i].IsSkill)));
				continue;
			}
			ItemBase item = ItemBase.GetItem(Data_StoreItems[i].Key, Data_StoreItems[i].Stack);
			StoreItems.Add(item);
			if (Data_StoreItems[i].Active)
			{
				(item as Item_Active)._ChargeNow = Data_StoreItems[i].ChargeNow;
			}
		}
		foreach (ItemBase item2 in Data_StoreItems_Equip)
		{
			StoreItems.Add(TempSaveData.EquipLoad(item2 as Item_Equip));
		}
	}
}
