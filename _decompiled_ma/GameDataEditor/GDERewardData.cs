using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameDataEditor;

public class GDERewardData : IGDEData
{
	private static string SchemaName = "Reward";

	private static string PassiveKey = "Passive";

	private int _Passive;

	private static string ActiveKey = "Active";

	private int _Active;

	private static string PublicSkillKey = "PublicSkill";

	private int _PublicSkill;

	private static string ScrollKey = "Scroll";

	private int _Scroll;

	private static string PotionsKey = "Potions";

	private int _Potions;

	private static string ItemNumKey = "ItemNum";

	private Vector2 _ItemNum;

	private static string SoulKey = "Soul";

	private Vector3 _Soul;

	private static string GoldKey = "Gold";

	private Vector3 _Gold;

	private static string CrystalKey = "Crystal";

	private Vector3 _Crystal;

	private static string ItemKeyKey = "ItemKey";

	private Vector3 _ItemKey;

	private static string HealKey = "Heal";

	private Vector3 _Heal;

	private static string TimeMoneyKey = "TimeMoney";

	private Vector3 _TimeMoney;

	private static string ConsumeKey = "Consume";

	private GDERandomDropData _Consume;

	private static string EquipKey = "Equip";

	private GDERandomDropData _Equip;

	private static string Item_PublicSkillKey = "Item_PublicSkill";

	private GDESkillData _Item_PublicSkill;

	private static string Reward_ExtendedKey = "Reward_Extended";

	public List<string> Reward_Extended;

	private static string Item_ConsumeKey = "Item_Consume";

	public List<GDEItem_ConsumeData> Item_Consume;

	private static string Item_PassiveKey = "Item_Passive";

	public List<GDEItem_PassiveData> Item_Passive;

	private static string Item_EquipKey = "Item_Equip";

	public List<GDEItem_EquipData> Item_Equip;

	public int Passive
	{
		get
		{
			return _Passive;
		}
		set
		{
			if (_Passive != value)
			{
				_Passive = value;
				GDEDataManager.SetInt(_key, PassiveKey, _Passive);
			}
		}
	}

	public int Active
	{
		get
		{
			return _Active;
		}
		set
		{
			if (_Active != value)
			{
				_Active = value;
				GDEDataManager.SetInt(_key, ActiveKey, _Active);
			}
		}
	}

	public int PublicSkill
	{
		get
		{
			return _PublicSkill;
		}
		set
		{
			if (_PublicSkill != value)
			{
				_PublicSkill = value;
				GDEDataManager.SetInt(_key, PublicSkillKey, _PublicSkill);
			}
		}
	}

	public int Scroll
	{
		get
		{
			return _Scroll;
		}
		set
		{
			if (_Scroll != value)
			{
				_Scroll = value;
				GDEDataManager.SetInt(_key, ScrollKey, _Scroll);
			}
		}
	}

	public int Potions
	{
		get
		{
			return _Potions;
		}
		set
		{
			if (_Potions != value)
			{
				_Potions = value;
				GDEDataManager.SetInt(_key, PotionsKey, _Potions);
			}
		}
	}

	public Vector2 ItemNum
	{
		get
		{
			return _ItemNum;
		}
		set
		{
			if (_ItemNum != value)
			{
				_ItemNum = value;
				GDEDataManager.SetVector2(_key, ItemNumKey, _ItemNum);
			}
		}
	}

	public Vector3 Soul
	{
		get
		{
			return _Soul;
		}
		set
		{
			if (_Soul != value)
			{
				_Soul = value;
				GDEDataManager.SetVector3(_key, SoulKey, _Soul);
			}
		}
	}

	public Vector3 Gold
	{
		get
		{
			return _Gold;
		}
		set
		{
			if (_Gold != value)
			{
				_Gold = value;
				GDEDataManager.SetVector3(_key, GoldKey, _Gold);
			}
		}
	}

	public Vector3 Crystal
	{
		get
		{
			return _Crystal;
		}
		set
		{
			if (_Crystal != value)
			{
				_Crystal = value;
				GDEDataManager.SetVector3(_key, CrystalKey, _Crystal);
			}
		}
	}

	public Vector3 ItemKey
	{
		get
		{
			return _ItemKey;
		}
		set
		{
			if (_ItemKey != value)
			{
				_ItemKey = value;
				GDEDataManager.SetVector3(_key, ItemKeyKey, _ItemKey);
			}
		}
	}

	public Vector3 Heal
	{
		get
		{
			return _Heal;
		}
		set
		{
			if (_Heal != value)
			{
				_Heal = value;
				GDEDataManager.SetVector3(_key, HealKey, _Heal);
			}
		}
	}

	public Vector3 TimeMoney
	{
		get
		{
			return _TimeMoney;
		}
		set
		{
			if (_TimeMoney != value)
			{
				_TimeMoney = value;
				GDEDataManager.SetVector3(_key, TimeMoneyKey, _TimeMoney);
			}
		}
	}

	public GDERandomDropData Consume
	{
		get
		{
			return _Consume;
		}
		set
		{
			if (_Consume != value)
			{
				_Consume = value;
				GDEDataManager.SetCustom(_key, ConsumeKey, _Consume);
			}
		}
	}

	public GDERandomDropData Equip
	{
		get
		{
			return _Equip;
		}
		set
		{
			if (_Equip != value)
			{
				_Equip = value;
				GDEDataManager.SetCustom(_key, EquipKey, _Equip);
			}
		}
	}

	public GDESkillData Item_PublicSkill
	{
		get
		{
			return _Item_PublicSkill;
		}
		set
		{
			if (_Item_PublicSkill != value)
			{
				_Item_PublicSkill = value;
				GDEDataManager.SetCustom(_key, Item_PublicSkillKey, _Item_PublicSkill);
			}
		}
	}

	public void Set_Reward_Extended()
	{
		GDEDataManager.SetStringList(_key, Reward_ExtendedKey, Reward_Extended);
	}

	public void Set_Item_Consume()
	{
		GDEDataManager.SetCustomList(_key, Item_ConsumeKey, Item_Consume);
	}

	public void Set_Item_Passive()
	{
		GDEDataManager.SetCustomList(_key, Item_PassiveKey, Item_Passive);
	}

	public void Set_Item_Equip()
	{
		GDEDataManager.SetCustomList(_key, Item_EquipKey, Item_Equip);
	}

	public GDERewardData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Reward");
		dictionary.Merge(true, Passive.ToGDEDict(PassiveKey));
		dictionary.Merge(true, Active.ToGDEDict(ActiveKey));
		dictionary.Merge(true, PublicSkill.ToGDEDict(PublicSkillKey));
		dictionary.Merge(true, Scroll.ToGDEDict(ScrollKey));
		dictionary.Merge(true, Potions.ToGDEDict(PotionsKey));
		dictionary.Merge(true, ItemNum.ToGDEDict(ItemNumKey));
		dictionary.Merge(true, Soul.ToGDEDict(SoulKey));
		dictionary.Merge(true, Gold.ToGDEDict(GoldKey));
		dictionary.Merge(true, Crystal.ToGDEDict(CrystalKey));
		dictionary.Merge(true, ItemKey.ToGDEDict(ItemKeyKey));
		dictionary.Merge(true, Heal.ToGDEDict(HealKey));
		dictionary.Merge(true, TimeMoney.ToGDEDict(TimeMoneyKey));
		dictionary.Merge(true, Reward_Extended.ToGDEDict(Reward_ExtendedKey));
		dictionary.Merge(true, Consume.ToGDEDict(ConsumeKey));
		dictionary.Merge(true, Equip.ToGDEDict(EquipKey));
		dictionary.Merge(true, Item_PublicSkill.ToGDEDict(Item_PublicSkillKey));
		dictionary.Merge(true, Item_Consume.ToGDEDict(Item_ConsumeKey));
		dictionary.Merge(true, Item_Passive.ToGDEDict(Item_PassiveKey));
		dictionary.Merge(true, Item_Equip.ToGDEDict(Item_EquipKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Consume, rebuildKeyList);
		Consume.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Equip, rebuildKeyList);
		Equip.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Item_PublicSkill, rebuildKeyList);
		Item_PublicSkill.UpdateCustomItems(rebuildKeyList);
		if (Item_Consume != null)
		{
			for (int i = 0; i < Item_Consume.Count; i++)
			{
				GDEDataManager.UpdateItem(Item_Consume[i], rebuildKeyList);
				Item_Consume[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Item_Passive != null)
		{
			for (int j = 0; j < Item_Passive.Count; j++)
			{
				GDEDataManager.UpdateItem(Item_Passive[j], rebuildKeyList);
				Item_Passive[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Item_Equip != null)
		{
			for (int k = 0; k < Item_Equip.Count; k++)
			{
				GDEDataManager.UpdateItem(Item_Equip[k], rebuildKeyList);
				Item_Equip[k].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetInt(PassiveKey, out _Passive, _key);
		dict.TryGetInt(ActiveKey, out _Active, _key);
		dict.TryGetInt(PublicSkillKey, out _PublicSkill, _key);
		dict.TryGetInt(ScrollKey, out _Scroll, _key);
		dict.TryGetInt(PotionsKey, out _Potions, _key);
		dict.TryGetVector2(ItemNumKey, out _ItemNum, _key);
		dict.TryGetVector3(SoulKey, out _Soul, _key);
		dict.TryGetVector3(GoldKey, out _Gold, _key);
		dict.TryGetVector3(CrystalKey, out _Crystal, _key);
		dict.TryGetVector3(ItemKeyKey, out _ItemKey, _key);
		dict.TryGetVector3(HealKey, out _Heal, _key);
		dict.TryGetVector3(TimeMoneyKey, out _TimeMoney, _key);
		dict.TryGetString(ConsumeKey, out var value);
		_Consume = new GDERandomDropData(value);
		dict.TryGetString(EquipKey, out value);
		_Equip = new GDERandomDropData(value);
		dict.TryGetString(Item_PublicSkillKey, out value);
		_Item_PublicSkill = new GDESkillData(value);
		dict.TryGetStringList(Reward_ExtendedKey, out Reward_Extended);
		dict.TryGetCustomList(Item_ConsumeKey, out Item_Consume);
		dict.TryGetCustomList(Item_PassiveKey, out Item_Passive);
		dict.TryGetCustomList(Item_EquipKey, out Item_Equip);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Passive = GDEDataManager.GetInt(_key, PassiveKey, _Passive);
		_Active = GDEDataManager.GetInt(_key, ActiveKey, _Active);
		_PublicSkill = GDEDataManager.GetInt(_key, PublicSkillKey, _PublicSkill);
		_Scroll = GDEDataManager.GetInt(_key, ScrollKey, _Scroll);
		_Potions = GDEDataManager.GetInt(_key, PotionsKey, _Potions);
		_ItemNum = GDEDataManager.GetVector2(_key, ItemNumKey, _ItemNum);
		_Soul = GDEDataManager.GetVector3(_key, SoulKey, _Soul);
		_Gold = GDEDataManager.GetVector3(_key, GoldKey, _Gold);
		_Crystal = GDEDataManager.GetVector3(_key, CrystalKey, _Crystal);
		_ItemKey = GDEDataManager.GetVector3(_key, ItemKeyKey, _ItemKey);
		_Heal = GDEDataManager.GetVector3(_key, HealKey, _Heal);
		_TimeMoney = GDEDataManager.GetVector3(_key, TimeMoneyKey, _TimeMoney);
		_Consume = GDEDataManager.GetCustom(_key, ConsumeKey, _Consume);
		_Equip = GDEDataManager.GetCustom(_key, EquipKey, _Equip);
		_Item_PublicSkill = GDEDataManager.GetCustom(_key, Item_PublicSkillKey, _Item_PublicSkill);
		Reward_Extended = GDEDataManager.GetStringList(_key, Reward_ExtendedKey, Reward_Extended);
		Item_Consume = GDEDataManager.GetCustomList(_key, Item_ConsumeKey, Item_Consume);
		Item_Passive = GDEDataManager.GetCustomList(_key, Item_PassiveKey, Item_Passive);
		Item_Equip = GDEDataManager.GetCustomList(_key, Item_EquipKey, Item_Equip);
	}

	public GDERewardData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDERewardData gDERewardData = new GDERewardData(key);
		gDERewardData.Passive = Passive;
		gDERewardData.Active = Active;
		gDERewardData.PublicSkill = PublicSkill;
		gDERewardData.Scroll = Scroll;
		gDERewardData.Potions = Potions;
		gDERewardData.ItemNum = ItemNum;
		gDERewardData.Soul = Soul;
		gDERewardData.Gold = Gold;
		gDERewardData.Crystal = Crystal;
		gDERewardData.ItemKey = ItemKey;
		gDERewardData.Heal = Heal;
		gDERewardData.TimeMoney = TimeMoney;
		gDERewardData.Consume = Consume;
		gDERewardData.Equip = Equip;
		gDERewardData.Item_PublicSkill = Item_PublicSkill;
		gDERewardData.Reward_Extended = new List<string>(Reward_Extended);
		gDERewardData.Set_Reward_Extended();
		gDERewardData.Item_Consume = new List<GDEItem_ConsumeData>(Item_Consume);
		gDERewardData.Set_Item_Consume();
		gDERewardData.Item_Passive = new List<GDEItem_PassiveData>(Item_Passive);
		gDERewardData.Set_Item_Passive();
		gDERewardData.Item_Equip = new List<GDEItem_EquipData>(Item_Equip);
		gDERewardData.Set_Item_Equip();
		return gDERewardData;
	}

	public GDERewardData DeepClone()
	{
		GDERewardData gDERewardData = ShallowClone();
		gDERewardData.Consume = Consume.DeepClone();
		gDERewardData.Equip = Equip.DeepClone();
		gDERewardData.Item_PublicSkill = Item_PublicSkill.DeepClone();
		gDERewardData.Item_Consume = new List<GDEItem_ConsumeData>();
		if (Item_Consume != null)
		{
			foreach (GDEItem_ConsumeData item in Item_Consume)
			{
				gDERewardData.Item_Consume.Add(item.DeepClone());
			}
		}
		gDERewardData.Set_Item_Consume();
		gDERewardData.Item_Passive = new List<GDEItem_PassiveData>();
		if (Item_Passive != null)
		{
			foreach (GDEItem_PassiveData item2 in Item_Passive)
			{
				gDERewardData.Item_Passive.Add(item2.DeepClone());
			}
		}
		gDERewardData.Set_Item_Passive();
		gDERewardData.Item_Equip = new List<GDEItem_EquipData>();
		if (Item_Equip != null)
		{
			foreach (GDEItem_EquipData item3 in Item_Equip)
			{
				gDERewardData.Item_Equip.Add(item3.DeepClone());
			}
		}
		gDERewardData.Set_Item_Equip();
		return gDERewardData;
	}

	public void Reset_Passive()
	{
		GDEDataManager.ResetToDefault(_key, PassiveKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PassiveKey, out _Passive, _key);
	}

	public void Reset_Active()
	{
		GDEDataManager.ResetToDefault(_key, ActiveKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(ActiveKey, out _Active, _key);
	}

	public void Reset_PublicSkill()
	{
		GDEDataManager.ResetToDefault(_key, PublicSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PublicSkillKey, out _PublicSkill, _key);
	}

	public void Reset_Scroll()
	{
		GDEDataManager.ResetToDefault(_key, ScrollKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(ScrollKey, out _Scroll, _key);
	}

	public void Reset_Potions()
	{
		GDEDataManager.ResetToDefault(_key, PotionsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(PotionsKey, out _Potions, _key);
	}

	public void Reset_ItemNum()
	{
		GDEDataManager.ResetToDefault(_key, ItemNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(ItemNumKey, out _ItemNum, _key);
	}

	public void Reset_Soul()
	{
		GDEDataManager.ResetToDefault(_key, SoulKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(SoulKey, out _Soul, _key);
	}

	public void Reset_Gold()
	{
		GDEDataManager.ResetToDefault(_key, GoldKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(GoldKey, out _Gold, _key);
	}

	public void Reset_Crystal()
	{
		GDEDataManager.ResetToDefault(_key, CrystalKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(CrystalKey, out _Crystal, _key);
	}

	public void Reset_ItemKey()
	{
		GDEDataManager.ResetToDefault(_key, ItemKeyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(ItemKeyKey, out _ItemKey, _key);
	}

	public void Reset_Heal()
	{
		GDEDataManager.ResetToDefault(_key, HealKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(HealKey, out _Heal, _key);
	}

	public void Reset_TimeMoney()
	{
		GDEDataManager.ResetToDefault(_key, TimeMoneyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3(TimeMoneyKey, out _TimeMoney, _key);
	}

	public void Reset_Reward_Extended()
	{
		GDEDataManager.ResetToDefault(_key, Reward_ExtendedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Reward_ExtendedKey, out Reward_Extended, _key);
	}

	public void Reset_Consume()
	{
		GDEDataManager.ResetToDefault(_key, ConsumeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ConsumeKey, out var value);
		_Consume = new GDERandomDropData(value);
		Consume.ResetAll();
	}

	public void Reset_Equip()
	{
		GDEDataManager.ResetToDefault(_key, EquipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EquipKey, out var value);
		_Equip = new GDERandomDropData(value);
		Equip.ResetAll();
	}

	public void Reset_Item_PublicSkill()
	{
		GDEDataManager.ResetToDefault(_key, Item_PublicSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Item_PublicSkillKey, out var value);
		_Item_PublicSkill = new GDESkillData(value);
		Item_PublicSkill.ResetAll();
	}

	public void Reset_Item_Consume()
	{
		GDEDataManager.ResetToDefault(_key, Item_ConsumeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(Item_ConsumeKey, out Item_Consume);
		Item_Consume = GDEDataManager.GetCustomList(_key, Item_ConsumeKey, Item_Consume);
		Item_Consume.ForEach(delegate(GDEItem_ConsumeData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Item_Passive()
	{
		GDEDataManager.ResetToDefault(_key, Item_PassiveKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(Item_PassiveKey, out Item_Passive);
		Item_Passive = GDEDataManager.GetCustomList(_key, Item_PassiveKey, Item_Passive);
		Item_Passive.ForEach(delegate(GDEItem_PassiveData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Item_Equip()
	{
		GDEDataManager.ResetToDefault(_key, Item_EquipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(Item_EquipKey, out Item_Equip);
		Item_Equip = GDEDataManager.GetCustomList(_key, Item_EquipKey, Item_Equip);
		Item_Equip.ForEach(delegate(GDEItem_EquipData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, SoulKey);
		GDEDataManager.ResetToDefault(_key, GoldKey);
		GDEDataManager.ResetToDefault(_key, ConsumeKey);
		GDEDataManager.ResetToDefault(_key, PassiveKey);
		GDEDataManager.ResetToDefault(_key, ItemNumKey);
		GDEDataManager.ResetToDefault(_key, CrystalKey);
		GDEDataManager.ResetToDefault(_key, ActiveKey);
		GDEDataManager.ResetToDefault(_key, ItemKeyKey);
		GDEDataManager.ResetToDefault(_key, HealKey);
		GDEDataManager.ResetToDefault(_key, Item_ConsumeKey);
		GDEDataManager.ResetToDefault(_key, Item_PassiveKey);
		GDEDataManager.ResetToDefault(_key, Item_EquipKey);
		GDEDataManager.ResetToDefault(_key, TimeMoneyKey);
		GDEDataManager.ResetToDefault(_key, EquipKey);
		GDEDataManager.ResetToDefault(_key, PublicSkillKey);
		GDEDataManager.ResetToDefault(_key, Item_PublicSkillKey);
		GDEDataManager.ResetToDefault(_key, ScrollKey);
		GDEDataManager.ResetToDefault(_key, Reward_ExtendedKey);
		GDEDataManager.ResetToDefault(_key, PotionsKey);
		Reset_Consume();
		Reset_Equip();
		Reset_Item_PublicSkill();
		Reset_Item_Consume();
		Reset_Item_Passive();
		Reset_Item_Equip();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
