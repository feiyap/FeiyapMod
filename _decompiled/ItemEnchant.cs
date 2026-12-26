using System;
using System.Collections.Generic;
using ChronoArkMod;
using GameDataEditor;

[Serializable]
public class ItemEnchant
{
	public string Name;

	public string Key;

	public bool CurseEnchant;

	public EquipBase EnchantData = new EquipBase();

	public static ItemEnchant NewEnchant(Item_Equip MainItem, string EnKey)
	{
		GDEEnchantListData gDEEnchantListData = new GDEEnchantListData(EnKey);
		ItemEnchant itemEnchant = new ItemEnchant();
		itemEnchant.EnchantData = new EquipBase();
		itemEnchant.Key = EnKey;
		Type type = ModManager.GetType("Enchent.", gDEEnchantListData.ClassName);
		if (type != null)
		{
			itemEnchant.EnchantData = (EquipBase)Activator.CreateInstance(type);
			itemEnchant.EnchantData.Init();
			itemEnchant.EnchantData.MyItem = MainItem;
			if (gDEEnchantListData.CurseOption)
			{
				itemEnchant.CurseEnchant = true;
			}
		}
		itemEnchant.Name = gDEEnchantListData.Name;
		return itemEnchant;
	}

	public static void RandomEnchant(Item_Equip MainItem, string ExsistKey = "", bool GoodEnchaents = false, bool Identify = false)
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.EnchantList, out dataKeys);
		dataKeys.Remove(ExsistKey);
		if (MainItem.itemkey == GDEItemKeys.Item_Equip_EndlessScroll)
		{
			GoodEnchaents = true;
		}
		if (GoodEnchaents)
		{
			dataKeys.Remove("En_uncomfortable");
			dataKeys.Remove("En_Broken");
			dataKeys.Remove("En_heavy");
		}
		for (int i = 0; i < dataKeys.Count; i++)
		{
			if (new GDEEnchantListData(dataKeys[i]).CurseOption)
			{
				dataKeys.RemoveAt(i);
				i--;
			}
		}
		MainItem.Enchant = NewEnchant(MainItem, dataKeys.Random(RandomClassKey.Enchant));
		if (MainItem.ItemScript is EquipItem_Enchent)
		{
			(MainItem.ItemScript as EquipItem_Enchent).Enchent();
		}
		if (Identify)
		{
			MainItem._Isidentify = true;
		}
	}

	public static void RandomEnchantTarget(Item_Equip MainItem, string EnKey = "")
	{
		MainItem.Enchant = NewEnchant(MainItem, EnKey);
		if (MainItem.ItemScript is EquipItem_Enchent)
		{
			(MainItem.ItemScript as EquipItem_Enchent).Enchent();
		}
	}

	public static void RandomCurseEnchant(Item_Equip MainItem)
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.EnchantList, out dataKeys);
		for (int i = 0; i < dataKeys.Count; i++)
		{
			if (!new GDEEnchantListData(dataKeys[i]).CurseOption)
			{
				dataKeys.RemoveAt(i);
				i--;
			}
		}
		MainItem.Enchant = NewEnchant(MainItem, dataKeys.Random(RandomClassKey.CursedEnchant));
		if (MainItem.ItemScript is EquipItem_Enchent)
		{
			(MainItem.ItemScript as EquipItem_Enchent).Enchent();
		}
	}
}
