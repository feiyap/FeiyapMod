using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEUnlockItemListData : IGDEData
{
	private static string ActivesKey = "Actives";

	public List<GDEItem_ActiveData> Actives;

	private static string EquipsKey = "Equips";

	public List<GDEItem_EquipData> Equips;

	private static string PassivesKey = "Passives";

	public List<GDEItem_PassiveData> Passives;

	private static string ConsumesKey = "Consumes";

	public List<GDEItem_ConsumeData> Consumes;

	public void Set_Actives()
	{
		GDEDataManager.SetCustomList(_key, ActivesKey, Actives);
	}

	public void Set_Equips()
	{
		GDEDataManager.SetCustomList(_key, EquipsKey, Equips);
	}

	public void Set_Passives()
	{
		GDEDataManager.SetCustomList(_key, PassivesKey, Passives);
	}

	public void Set_Consumes()
	{
		GDEDataManager.SetCustomList(_key, ConsumesKey, Consumes);
	}

	public GDEUnlockItemListData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "UnlockItemList");
		dictionary.Merge(true, Actives.ToGDEDict(ActivesKey));
		dictionary.Merge(true, Equips.ToGDEDict(EquipsKey));
		dictionary.Merge(true, Passives.ToGDEDict(PassivesKey));
		dictionary.Merge(true, Consumes.ToGDEDict(ConsumesKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		if (Actives != null)
		{
			for (int i = 0; i < Actives.Count; i++)
			{
				GDEDataManager.UpdateItem(Actives[i], rebuildKeyList);
				Actives[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Equips != null)
		{
			for (int j = 0; j < Equips.Count; j++)
			{
				GDEDataManager.UpdateItem(Equips[j], rebuildKeyList);
				Equips[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Passives != null)
		{
			for (int k = 0; k < Passives.Count; k++)
			{
				GDEDataManager.UpdateItem(Passives[k], rebuildKeyList);
				Passives[k].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Consumes != null)
		{
			for (int l = 0; l < Consumes.Count; l++)
			{
				GDEDataManager.UpdateItem(Consumes[l], rebuildKeyList);
				Consumes[l].UpdateCustomItems(rebuildKeyList);
			}
		}
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetCustomList(ActivesKey, out Actives);
		dict.TryGetCustomList(EquipsKey, out Equips);
		dict.TryGetCustomList(PassivesKey, out Passives);
		dict.TryGetCustomList(ConsumesKey, out Consumes);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Actives = GDEDataManager.GetCustomList(_key, ActivesKey, Actives);
		Equips = GDEDataManager.GetCustomList(_key, EquipsKey, Equips);
		Passives = GDEDataManager.GetCustomList(_key, PassivesKey, Passives);
		Consumes = GDEDataManager.GetCustomList(_key, ConsumesKey, Consumes);
	}

	public GDEUnlockItemListData ShallowClone()
	{
		GDEUnlockItemListData gDEUnlockItemListData = new GDEUnlockItemListData(Guid.NewGuid().ToString());
		gDEUnlockItemListData.Actives = new List<GDEItem_ActiveData>(Actives);
		gDEUnlockItemListData.Set_Actives();
		gDEUnlockItemListData.Equips = new List<GDEItem_EquipData>(Equips);
		gDEUnlockItemListData.Set_Equips();
		gDEUnlockItemListData.Passives = new List<GDEItem_PassiveData>(Passives);
		gDEUnlockItemListData.Set_Passives();
		gDEUnlockItemListData.Consumes = new List<GDEItem_ConsumeData>(Consumes);
		gDEUnlockItemListData.Set_Consumes();
		return gDEUnlockItemListData;
	}

	public GDEUnlockItemListData DeepClone()
	{
		GDEUnlockItemListData gDEUnlockItemListData = ShallowClone();
		gDEUnlockItemListData.Actives = new List<GDEItem_ActiveData>();
		if (Actives != null)
		{
			foreach (GDEItem_ActiveData active in Actives)
			{
				gDEUnlockItemListData.Actives.Add(active.DeepClone());
			}
		}
		gDEUnlockItemListData.Set_Actives();
		gDEUnlockItemListData.Equips = new List<GDEItem_EquipData>();
		if (Equips != null)
		{
			foreach (GDEItem_EquipData equip in Equips)
			{
				gDEUnlockItemListData.Equips.Add(equip.DeepClone());
			}
		}
		gDEUnlockItemListData.Set_Equips();
		gDEUnlockItemListData.Passives = new List<GDEItem_PassiveData>();
		if (Passives != null)
		{
			foreach (GDEItem_PassiveData passife in Passives)
			{
				gDEUnlockItemListData.Passives.Add(passife.DeepClone());
			}
		}
		gDEUnlockItemListData.Set_Passives();
		gDEUnlockItemListData.Consumes = new List<GDEItem_ConsumeData>();
		if (Consumes != null)
		{
			foreach (GDEItem_ConsumeData consume in Consumes)
			{
				gDEUnlockItemListData.Consumes.Add(consume.DeepClone());
			}
		}
		gDEUnlockItemListData.Set_Consumes();
		return gDEUnlockItemListData;
	}

	public void Reset_Actives()
	{
		GDEDataManager.ResetToDefault(_key, ActivesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(ActivesKey, out Actives);
		Actives = GDEDataManager.GetCustomList(_key, ActivesKey, Actives);
		Actives.ForEach(delegate(GDEItem_ActiveData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Equips()
	{
		GDEDataManager.ResetToDefault(_key, EquipsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EquipsKey, out Equips);
		Equips = GDEDataManager.GetCustomList(_key, EquipsKey, Equips);
		Equips.ForEach(delegate(GDEItem_EquipData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Passives()
	{
		GDEDataManager.ResetToDefault(_key, PassivesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PassivesKey, out Passives);
		Passives = GDEDataManager.GetCustomList(_key, PassivesKey, Passives);
		Passives.ForEach(delegate(GDEItem_PassiveData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Consumes()
	{
		GDEDataManager.ResetToDefault(_key, ConsumesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(ConsumesKey, out Consumes);
		Consumes = GDEDataManager.GetCustomList(_key, ConsumesKey, Consumes);
		Consumes.ForEach(delegate(GDEItem_ConsumeData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, ActivesKey);
		GDEDataManager.ResetToDefault(_key, EquipsKey);
		GDEDataManager.ResetToDefault(_key, PassivesKey);
		GDEDataManager.ResetToDefault(_key, ConsumesKey);
		Reset_Actives();
		Reset_Equips();
		Reset_Passives();
		Reset_Consumes();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
