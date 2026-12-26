using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;

public class RelicChsetSave : BaseEventClass
{
	[XmlIgnore]
	public List<ItemBase> Relics = new List<ItemBase>();

	public List<Data_Item> Data_StoreItems = new List<Data_Item>();

	public List<ItemBase> Data_StoreItems_Equip = new List<ItemBase>();

	public bool Opend;

	public bool Used;

	public bool First;

	public override void Save()
	{
		base.Save();
		Data_StoreItems = new List<Data_Item>();
		Data_StoreItems_Equip = new List<ItemBase>();
		foreach (ItemBase relic in Relics)
		{
			if (relic != null)
			{
				if (!(relic is Item_Equip))
				{
					Data_StoreItems.Add(TempSaveData.ItemToData(relic));
				}
				else
				{
					Data_StoreItems_Equip.Add(relic);
				}
			}
		}
	}

	public override void Load()
	{
		base.Load();
		Relics = new List<ItemBase>();
		for (int i = 0; i < Data_StoreItems.Count; i++)
		{
			if (Data_StoreItems[i].Skill)
			{
				Relics.Add(ItemBase.GetItem(new GDESkillData(Data_StoreItems[i].IsSkill)));
				continue;
			}
			ItemBase item = ItemBase.GetItem(Data_StoreItems[i].Key, Data_StoreItems[i].Stack);
			Relics.Add(item);
			if (Data_StoreItems[i].Active)
			{
				(item as Item_Active)._ChargeNow = Data_StoreItems[i].ChargeNow;
			}
		}
		foreach (ItemBase item2 in Data_StoreItems_Equip)
		{
			Relics.Add(TempSaveData.EquipLoad(item2 as Item_Equip));
		}
	}
}
