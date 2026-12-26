using System;
using System.Collections.Generic;
using ChronoArkMod;
using GameDataEditor;

public class EquipCurse : EquipBase
{
	public string Name;

	public static EquipCurse NewCurse(Item_Equip MainItem, string CurseKey)
	{
		GDECurseListData gDECurseListData = new GDECurseListData(CurseKey);
		EquipCurse equipCurse = new EquipCurse();
		Type type = ModManager.GetType("Curse.", CurseKey);
		if (type == null && !string.IsNullOrEmpty(gDECurseListData.SubClassName))
		{
			type = ModManager.GetType("Curse.", gDECurseListData.SubClassName);
		}
		if (type != null)
		{
			equipCurse = (EquipCurse)Activator.CreateInstance(type);
			equipCurse.Init();
			equipCurse.MyItem = MainItem;
		}
		equipCurse.Name = gDECurseListData.Name;
		return equipCurse;
	}

	public static EquipCurse RandomCurse(Item_Equip MainItem)
	{
		if (MainItem.itemkey == GDEItemKeys.Item_Equip_RabbitMask || MainItem.itemkey == GDEItemKeys.Item_Equip_EndlessScroll)
		{
			return new EquipCurse();
		}
		if ((MainItem.itemkey != GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest || MainItem.itemkey != GDEItemKeys.Item_Equip_Sunmoonstarcurse) && PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SurgeStone) != null)
		{
			(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SurgeStone).ItemScript as PassiveItemBase).ShinyEffect();
			return new EquipCurse();
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.CurseList, out dataKeys);
		for (int num = 0; num < dataKeys.Count; num++)
		{
			GDECurseListData gDECurseListData = new GDECurseListData(dataKeys[num]);
			if (gDECurseListData.Special)
			{
				dataKeys.Remove(gDECurseListData.Key);
				num--;
			}
		}
		return NewCurse(MainItem, dataKeys.Random(RandomClassKey.Curse));
	}
}
