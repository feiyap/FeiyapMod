using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEItemArrayData : IGDEData
{
	private static string SchemaName = "ItemArray";

	private static string ConsumeKey = "Consume";

	public List<GDEItem_ConsumeData> Consume;

	private static string PassiveKey = "Passive";

	public List<GDEItem_PassiveData> Passive;

	private static string EquipKey = "Equip";

	public List<GDEItem_EquipData> Equip;

	private static string SkillKey = "Skill";

	public List<GDESkillData> Skill;

	public void Set_Consume()
	{
		GDEDataManager.SetCustomList(_key, ConsumeKey, Consume);
	}

	public void Set_Passive()
	{
		GDEDataManager.SetCustomList(_key, PassiveKey, Passive);
	}

	public void Set_Equip()
	{
		GDEDataManager.SetCustomList(_key, EquipKey, Equip);
	}

	public void Set_Skill()
	{
		GDEDataManager.SetCustomList(_key, SkillKey, Skill);
	}

	public GDEItemArrayData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "ItemArray");
		dictionary.Merge(true, Consume.ToGDEDict(ConsumeKey));
		dictionary.Merge(true, Passive.ToGDEDict(PassiveKey));
		dictionary.Merge(true, Equip.ToGDEDict(EquipKey));
		dictionary.Merge(true, Skill.ToGDEDict(SkillKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		if (Consume != null)
		{
			for (int i = 0; i < Consume.Count; i++)
			{
				GDEDataManager.UpdateItem(Consume[i], rebuildKeyList);
				Consume[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Passive != null)
		{
			for (int j = 0; j < Passive.Count; j++)
			{
				GDEDataManager.UpdateItem(Passive[j], rebuildKeyList);
				Passive[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Equip != null)
		{
			for (int k = 0; k < Equip.Count; k++)
			{
				GDEDataManager.UpdateItem(Equip[k], rebuildKeyList);
				Equip[k].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Skill != null)
		{
			for (int l = 0; l < Skill.Count; l++)
			{
				GDEDataManager.UpdateItem(Skill[l], rebuildKeyList);
				Skill[l].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetCustomList(ConsumeKey, out Consume);
		dict.TryGetCustomList(PassiveKey, out Passive);
		dict.TryGetCustomList(EquipKey, out Equip);
		dict.TryGetCustomList(SkillKey, out Skill);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		Consume = GDEDataManager.GetCustomList(_key, ConsumeKey, Consume);
		Passive = GDEDataManager.GetCustomList(_key, PassiveKey, Passive);
		Equip = GDEDataManager.GetCustomList(_key, EquipKey, Equip);
		Skill = GDEDataManager.GetCustomList(_key, SkillKey, Skill);
	}

	public GDEItemArrayData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEItemArrayData gDEItemArrayData = new GDEItemArrayData(key);
		gDEItemArrayData.Consume = new List<GDEItem_ConsumeData>(Consume);
		gDEItemArrayData.Set_Consume();
		gDEItemArrayData.Passive = new List<GDEItem_PassiveData>(Passive);
		gDEItemArrayData.Set_Passive();
		gDEItemArrayData.Equip = new List<GDEItem_EquipData>(Equip);
		gDEItemArrayData.Set_Equip();
		gDEItemArrayData.Skill = new List<GDESkillData>(Skill);
		gDEItemArrayData.Set_Skill();
		return gDEItemArrayData;
	}

	public GDEItemArrayData DeepClone()
	{
		GDEItemArrayData gDEItemArrayData = ShallowClone();
		gDEItemArrayData.Consume = new List<GDEItem_ConsumeData>();
		if (Consume != null)
		{
			foreach (GDEItem_ConsumeData item in Consume)
			{
				gDEItemArrayData.Consume.Add(item.DeepClone());
			}
		}
		gDEItemArrayData.Set_Consume();
		gDEItemArrayData.Passive = new List<GDEItem_PassiveData>();
		if (Passive != null)
		{
			foreach (GDEItem_PassiveData item2 in Passive)
			{
				gDEItemArrayData.Passive.Add(item2.DeepClone());
			}
		}
		gDEItemArrayData.Set_Passive();
		gDEItemArrayData.Equip = new List<GDEItem_EquipData>();
		if (Equip != null)
		{
			foreach (GDEItem_EquipData item3 in Equip)
			{
				gDEItemArrayData.Equip.Add(item3.DeepClone());
			}
		}
		gDEItemArrayData.Set_Equip();
		gDEItemArrayData.Skill = new List<GDESkillData>();
		if (Skill != null)
		{
			foreach (GDESkillData item4 in Skill)
			{
				gDEItemArrayData.Skill.Add(item4.DeepClone());
			}
		}
		gDEItemArrayData.Set_Skill();
		return gDEItemArrayData;
	}

	public void Reset_Consume()
	{
		GDEDataManager.ResetToDefault(_key, ConsumeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(ConsumeKey, out Consume);
		Consume = GDEDataManager.GetCustomList(_key, ConsumeKey, Consume);
		Consume.ForEach(delegate(GDEItem_ConsumeData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Passive()
	{
		GDEDataManager.ResetToDefault(_key, PassiveKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PassiveKey, out Passive);
		Passive = GDEDataManager.GetCustomList(_key, PassiveKey, Passive);
		Passive.ForEach(delegate(GDEItem_PassiveData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Equip()
	{
		GDEDataManager.ResetToDefault(_key, EquipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EquipKey, out Equip);
		Equip = GDEDataManager.GetCustomList(_key, EquipKey, Equip);
		Equip.ForEach(delegate(GDEItem_EquipData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Skill()
	{
		GDEDataManager.ResetToDefault(_key, SkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(SkillKey, out Skill);
		Skill = GDEDataManager.GetCustomList(_key, SkillKey, Skill);
		Skill.ForEach(delegate(GDESkillData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, ConsumeKey);
		GDEDataManager.ResetToDefault(_key, PassiveKey);
		GDEDataManager.ResetToDefault(_key, EquipKey);
		GDEDataManager.ResetToDefault(_key, SkillKey);
		Reset_Consume();
		Reset_Passive();
		Reset_Equip();
		Reset_Skill();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
