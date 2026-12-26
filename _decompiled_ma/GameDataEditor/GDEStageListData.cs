using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEStageListData : IGDEData
{
	private static string SchemaName = "StageList";

	private static string StagesKey = "Stages";

	public List<GDEStageData> Stages;

	public void Set_Stages()
	{
		GDEDataManager.SetCustomList(_key, StagesKey, Stages);
	}

	public GDEStageListData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "StageList");
		dictionary.Merge(true, Stages.ToGDEDict(StagesKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		if (Stages != null)
		{
			for (int i = 0; i < Stages.Count; i++)
			{
				GDEDataManager.UpdateItem(Stages[i], rebuildKeyList);
				Stages[i].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetCustomList(StagesKey, out Stages);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Stages = GDEDataManager.GetCustomList(_key, StagesKey, Stages);
	}

	public GDEStageListData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEStageListData gDEStageListData = new GDEStageListData(key);
		gDEStageListData.Stages = new List<GDEStageData>(Stages);
		gDEStageListData.Set_Stages();
		return gDEStageListData;
	}

	public GDEStageListData DeepClone()
	{
		GDEStageListData gDEStageListData = ShallowClone();
		gDEStageListData.Stages = new List<GDEStageData>();
		if (Stages != null)
		{
			foreach (GDEStageData stage in Stages)
			{
				gDEStageListData.Stages.Add(stage.DeepClone());
			}
		}
		gDEStageListData.Set_Stages();
		return gDEStageListData;
	}

	public void Reset_Stages()
	{
		GDEDataManager.ResetToDefault(_key, StagesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(StagesKey, out Stages);
		Stages = GDEDataManager.GetCustomList(_key, StagesKey, Stages);
		Stages.ForEach(delegate(GDEStageData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, StagesKey);
		Reset_Stages();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
