using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDEPresetData : IGDEData
{
	private static string SchemaName = "Preset";

	private static string LevelKey = "Level";

	private int _Level;

	private static string APKey = "AP";

	private int _AP;

	private static string DrawKey = "Draw";

	private int _Draw;

	private static string PartyKey = "Party";

	public List<GDECharacterData> Party;

	private static string PartyBasicSkillKey = "PartyBasicSkill";

	public List<GDESkillData> PartyBasicSkill;

	private static string ConsumeItemsKey = "ConsumeItems";

	public List<GDEItem_ConsumeData> ConsumeItems;

	private static string LucySkillKey = "LucySkill";

	public List<GDESkillData> LucySkill;

	private static string PassiveKey = "Passive";

	public List<GDEItem_PassiveData> Passive;

	private static string PartyEquipKey = "PartyEquip";

	public List<List<GDEItem_EquipData>> PartyEquip;

	private static string PartySkillsKey = "PartySkills";

	public List<List<GDESkillData>> PartySkills;

	public int Level
	{
		get
		{
			return _Level;
		}
		set
		{
			if (_Level != value)
			{
				_Level = value;
				GDEDataManager.SetInt(_key, LevelKey, _Level);
			}
		}
	}

	public int AP
	{
		get
		{
			return _AP;
		}
		set
		{
			if (_AP != value)
			{
				_AP = value;
				GDEDataManager.SetInt(_key, APKey, _AP);
			}
		}
	}

	public int Draw
	{
		get
		{
			return _Draw;
		}
		set
		{
			if (_Draw != value)
			{
				_Draw = value;
				GDEDataManager.SetInt(_key, DrawKey, _Draw);
			}
		}
	}

	public void Set_Party()
	{
		GDEDataManager.SetCustomList(_key, PartyKey, Party);
	}

	public void Set_PartyBasicSkill()
	{
		GDEDataManager.SetCustomList(_key, PartyBasicSkillKey, PartyBasicSkill);
	}

	public void Set_ConsumeItems()
	{
		GDEDataManager.SetCustomList(_key, ConsumeItemsKey, ConsumeItems);
	}

	public void Set_LucySkill()
	{
		GDEDataManager.SetCustomList(_key, LucySkillKey, LucySkill);
	}

	public void Set_Passive()
	{
		GDEDataManager.SetCustomList(_key, PassiveKey, Passive);
	}

	public void Set_PartyEquip()
	{
		GDEDataManager.SetCustomTwoDList(_key, PartyEquipKey, PartyEquip);
	}

	public void Set_PartySkills()
	{
		GDEDataManager.SetCustomTwoDList(_key, PartySkillsKey, PartySkills);
	}

	public GDEPresetData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Preset");
		dictionary.Merge(true, Level.ToGDEDict(LevelKey));
		dictionary.Merge(true, AP.ToGDEDict(APKey));
		dictionary.Merge(true, Draw.ToGDEDict(DrawKey));
		dictionary.Merge(true, Party.ToGDEDict(PartyKey));
		dictionary.Merge(true, PartyBasicSkill.ToGDEDict(PartyBasicSkillKey));
		dictionary.Merge(true, ConsumeItems.ToGDEDict(ConsumeItemsKey));
		dictionary.Merge(true, LucySkill.ToGDEDict(LucySkillKey));
		dictionary.Merge(true, Passive.ToGDEDict(PassiveKey));
		dictionary.Merge(true, PartyEquip.ToGDEDict(PartyEquipKey));
		dictionary.Merge(true, PartySkills.ToGDEDict(PartySkillsKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		if (Party != null)
		{
			for (int i = 0; i < Party.Count; i++)
			{
				GDEDataManager.UpdateItem(Party[i], rebuildKeyList);
				Party[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (PartyBasicSkill != null)
		{
			for (int j = 0; j < PartyBasicSkill.Count; j++)
			{
				GDEDataManager.UpdateItem(PartyBasicSkill[j], rebuildKeyList);
				PartyBasicSkill[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (ConsumeItems != null)
		{
			for (int k = 0; k < ConsumeItems.Count; k++)
			{
				GDEDataManager.UpdateItem(ConsumeItems[k], rebuildKeyList);
				ConsumeItems[k].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (LucySkill != null)
		{
			for (int l = 0; l < LucySkill.Count; l++)
			{
				GDEDataManager.UpdateItem(LucySkill[l], rebuildKeyList);
				LucySkill[l].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Passive != null)
		{
			for (int m = 0; m < Passive.Count; m++)
			{
				GDEDataManager.UpdateItem(Passive[m], rebuildKeyList);
				Passive[m].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (PartyEquip != null)
		{
			for (int n = 0; n < PartyEquip.Count; n++)
			{
				if (PartyEquip[n] != null)
				{
					for (int num = 0; num < PartyEquip[n].Count; num++)
					{
						GDEDataManager.UpdateItem(PartyEquip[n][num], rebuildKeyList);
						PartyEquip[n][num].UpdateCustomItems(rebuildKeyList);
					}
				}
			}
		}
		if (PartySkills == null)
		{
			return;
		}
		for (int num2 = 0; num2 < PartySkills.Count; num2++)
		{
			if (PartySkills[num2] != null)
			{
				for (int num3 = 0; num3 < PartySkills[num2].Count; num3++)
				{
					GDEDataManager.UpdateItem(PartySkills[num2][num3], rebuildKeyList);
					PartySkills[num2][num3].UpdateCustomItems(rebuildKeyList);
				}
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
		dict.TryGetInt(LevelKey, out _Level, _key);
		dict.TryGetInt(APKey, out _AP, _key);
		dict.TryGetInt(DrawKey, out _Draw, _key);
		dict.TryGetCustomList(PartyKey, out Party);
		dict.TryGetCustomList(PartyBasicSkillKey, out PartyBasicSkill);
		dict.TryGetCustomList(ConsumeItemsKey, out ConsumeItems);
		dict.TryGetCustomList(LucySkillKey, out LucySkill);
		dict.TryGetCustomList(PassiveKey, out Passive);
		dict.TryGetCustomTwoDList(PartyEquipKey, out PartyEquip);
		dict.TryGetCustomTwoDList(PartySkillsKey, out PartySkills);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Level = GDEDataManager.GetInt(_key, LevelKey, _Level);
		_AP = GDEDataManager.GetInt(_key, APKey, _AP);
		_Draw = GDEDataManager.GetInt(_key, DrawKey, _Draw);
		Party = GDEDataManager.GetCustomList(_key, PartyKey, Party);
		PartyBasicSkill = GDEDataManager.GetCustomList(_key, PartyBasicSkillKey, PartyBasicSkill);
		ConsumeItems = GDEDataManager.GetCustomList(_key, ConsumeItemsKey, ConsumeItems);
		LucySkill = GDEDataManager.GetCustomList(_key, LucySkillKey, LucySkill);
		Passive = GDEDataManager.GetCustomList(_key, PassiveKey, Passive);
		PartyEquip = GDEDataManager.GetCustomTwoDList(_key, PartyEquipKey, PartyEquip);
		PartySkills = GDEDataManager.GetCustomTwoDList(_key, PartySkillsKey, PartySkills);
	}

	public GDEPresetData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEPresetData gDEPresetData = new GDEPresetData(key);
		gDEPresetData.Level = Level;
		gDEPresetData.AP = AP;
		gDEPresetData.Draw = Draw;
		gDEPresetData.Party = new List<GDECharacterData>(Party);
		gDEPresetData.Set_Party();
		gDEPresetData.PartyBasicSkill = new List<GDESkillData>(PartyBasicSkill);
		gDEPresetData.Set_PartyBasicSkill();
		gDEPresetData.ConsumeItems = new List<GDEItem_ConsumeData>(ConsumeItems);
		gDEPresetData.Set_ConsumeItems();
		gDEPresetData.LucySkill = new List<GDESkillData>(LucySkill);
		gDEPresetData.Set_LucySkill();
		gDEPresetData.Passive = new List<GDEItem_PassiveData>(Passive);
		gDEPresetData.Set_Passive();
		gDEPresetData.PartyEquip = new List<List<GDEItem_EquipData>>(PartyEquip);
		gDEPresetData.Set_PartyEquip();
		gDEPresetData.PartySkills = new List<List<GDESkillData>>(PartySkills);
		gDEPresetData.Set_PartySkills();
		return gDEPresetData;
	}

	public GDEPresetData DeepClone()
	{
		GDEPresetData gDEPresetData = ShallowClone();
		gDEPresetData.Party = new List<GDECharacterData>();
		if (Party != null)
		{
			foreach (GDECharacterData item in Party)
			{
				gDEPresetData.Party.Add(item.DeepClone());
			}
		}
		gDEPresetData.Set_Party();
		gDEPresetData.PartyBasicSkill = new List<GDESkillData>();
		if (PartyBasicSkill != null)
		{
			foreach (GDESkillData item2 in PartyBasicSkill)
			{
				gDEPresetData.PartyBasicSkill.Add(item2.DeepClone());
			}
		}
		gDEPresetData.Set_PartyBasicSkill();
		gDEPresetData.ConsumeItems = new List<GDEItem_ConsumeData>();
		if (ConsumeItems != null)
		{
			foreach (GDEItem_ConsumeData consumeItem in ConsumeItems)
			{
				gDEPresetData.ConsumeItems.Add(consumeItem.DeepClone());
			}
		}
		gDEPresetData.Set_ConsumeItems();
		gDEPresetData.LucySkill = new List<GDESkillData>();
		if (LucySkill != null)
		{
			foreach (GDESkillData item3 in LucySkill)
			{
				gDEPresetData.LucySkill.Add(item3.DeepClone());
			}
		}
		gDEPresetData.Set_LucySkill();
		gDEPresetData.Passive = new List<GDEItem_PassiveData>();
		if (Passive != null)
		{
			foreach (GDEItem_PassiveData item4 in Passive)
			{
				gDEPresetData.Passive.Add(item4.DeepClone());
			}
		}
		gDEPresetData.Set_Passive();
		gDEPresetData.PartyEquip = new List<List<GDEItem_EquipData>>();
		if (PartyEquip != null)
		{
			foreach (List<GDEItem_EquipData> item5 in PartyEquip)
			{
				List<GDEItem_EquipData> list = new List<GDEItem_EquipData>();
				if (item5 != null)
				{
					foreach (GDEItem_EquipData item6 in item5)
					{
						list.Add(item6.DeepClone());
					}
				}
				gDEPresetData.PartyEquip.Add(list);
			}
		}
		gDEPresetData.Set_PartyEquip();
		gDEPresetData.PartySkills = new List<List<GDESkillData>>();
		if (PartySkills != null)
		{
			foreach (List<GDESkillData> partySkill in PartySkills)
			{
				List<GDESkillData> list2 = new List<GDESkillData>();
				if (partySkill != null)
				{
					foreach (GDESkillData item7 in partySkill)
					{
						list2.Add(item7.DeepClone());
					}
				}
				gDEPresetData.PartySkills.Add(list2);
			}
		}
		gDEPresetData.Set_PartySkills();
		return gDEPresetData;
	}

	public void Reset_Level()
	{
		GDEDataManager.ResetToDefault(_key, LevelKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(LevelKey, out _Level, _key);
	}

	public void Reset_AP()
	{
		GDEDataManager.ResetToDefault(_key, APKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(APKey, out _AP, _key);
	}

	public void Reset_Draw()
	{
		GDEDataManager.ResetToDefault(_key, DrawKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(DrawKey, out _Draw, _key);
	}

	public void Reset_Party()
	{
		GDEDataManager.ResetToDefault(_key, PartyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PartyKey, out Party);
		Party = GDEDataManager.GetCustomList(_key, PartyKey, Party);
		Party.ForEach(delegate(GDECharacterData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_PartyBasicSkill()
	{
		GDEDataManager.ResetToDefault(_key, PartyBasicSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PartyBasicSkillKey, out PartyBasicSkill);
		PartyBasicSkill = GDEDataManager.GetCustomList(_key, PartyBasicSkillKey, PartyBasicSkill);
		PartyBasicSkill.ForEach(delegate(GDESkillData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_ConsumeItems()
	{
		GDEDataManager.ResetToDefault(_key, ConsumeItemsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(ConsumeItemsKey, out ConsumeItems);
		ConsumeItems = GDEDataManager.GetCustomList(_key, ConsumeItemsKey, ConsumeItems);
		ConsumeItems.ForEach(delegate(GDEItem_ConsumeData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_LucySkill()
	{
		GDEDataManager.ResetToDefault(_key, LucySkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(LucySkillKey, out LucySkill);
		LucySkill = GDEDataManager.GetCustomList(_key, LucySkillKey, LucySkill);
		LucySkill.ForEach(delegate(GDESkillData x)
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

	public void Reset_PartyEquip()
	{
		GDEDataManager.ResetToDefault(_key, PartyEquipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomTwoDList(PartyEquipKey, out PartyEquip);
		PartyEquip = GDEDataManager.GetCustomTwoDList(_key, PartyEquipKey, PartyEquip);
		PartyEquip.ForEach(delegate(List<GDEItem_EquipData> x)
		{
			x.ForEach(delegate(GDEItem_EquipData y)
			{
				y.ResetAll();
			});
		});
	}

	public void Reset_PartySkills()
	{
		GDEDataManager.ResetToDefault(_key, PartySkillsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomTwoDList(PartySkillsKey, out PartySkills);
		PartySkills = GDEDataManager.GetCustomTwoDList(_key, PartySkillsKey, PartySkills);
		PartySkills.ForEach(delegate(List<GDESkillData> x)
		{
			x.ForEach(delegate(GDESkillData y)
			{
				y.ResetAll();
			});
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, PartyKey);
		GDEDataManager.ResetToDefault(_key, LevelKey);
		GDEDataManager.ResetToDefault(_key, PartyEquipKey);
		GDEDataManager.ResetToDefault(_key, APKey);
		GDEDataManager.ResetToDefault(_key, PartySkillsKey);
		GDEDataManager.ResetToDefault(_key, DrawKey);
		GDEDataManager.ResetToDefault(_key, PartyBasicSkillKey);
		GDEDataManager.ResetToDefault(_key, ConsumeItemsKey);
		GDEDataManager.ResetToDefault(_key, LucySkillKey);
		GDEDataManager.ResetToDefault(_key, PassiveKey);
		Reset_Party();
		Reset_PartyBasicSkill();
		Reset_ConsumeItems();
		Reset_LucySkill();
		Reset_Passive();
		Reset_PartyEquip();
		Reset_PartySkills();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
