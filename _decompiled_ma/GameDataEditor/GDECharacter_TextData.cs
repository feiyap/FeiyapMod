using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDECharacter_TextData : IGDEData
{
	private static string LowHPKey = "LowHP";

	public List<string> LowHP;

	private static string HealingKey = "Healing";

	public List<string> Healing;

	private static string DeadKey = "Dead";

	public List<string> Dead;

	private static string Crit_HitKey = "Crit_Hit";

	public List<string> Crit_Hit;

	private static string Crit_AttackKey = "Crit_Attack";

	public List<string> Crit_Attack;

	private static string LastHitKey = "LastHit";

	public List<string> LastHit;

	public void Set_LowHP()
	{
		GDEDataManager.SetStringList(_key, LowHPKey, LowHP);
	}

	public void Set_Healing()
	{
		GDEDataManager.SetStringList(_key, HealingKey, Healing);
	}

	public void Set_Dead()
	{
		GDEDataManager.SetStringList(_key, DeadKey, Dead);
	}

	public void Set_Crit_Hit()
	{
		GDEDataManager.SetStringList(_key, Crit_HitKey, Crit_Hit);
	}

	public void Set_Crit_Attack()
	{
		GDEDataManager.SetStringList(_key, Crit_AttackKey, Crit_Attack);
	}

	public void Set_LastHit()
	{
		GDEDataManager.SetStringList(_key, LastHitKey, LastHit);
	}

	public GDECharacter_TextData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Character_Text");
		dictionary.Merge(true, LowHP.ToGDEDict(LowHPKey));
		dictionary.Merge(true, Healing.ToGDEDict(HealingKey));
		dictionary.Merge(true, Dead.ToGDEDict(DeadKey));
		dictionary.Merge(true, Crit_Hit.ToGDEDict(Crit_HitKey));
		dictionary.Merge(true, Crit_Attack.ToGDEDict(Crit_AttackKey));
		dictionary.Merge(true, LastHit.ToGDEDict(LastHitKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetStringList(LowHPKey, out LowHP);
		dict.TryGetStringList(HealingKey, out Healing);
		dict.TryGetStringList(DeadKey, out Dead);
		dict.TryGetStringList(Crit_HitKey, out Crit_Hit);
		dict.TryGetStringList(Crit_AttackKey, out Crit_Attack);
		dict.TryGetStringList(LastHitKey, out LastHit);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		LowHP = GDEDataManager.GetStringList(_key, LowHPKey, LowHP);
		Healing = GDEDataManager.GetStringList(_key, HealingKey, Healing);
		Dead = GDEDataManager.GetStringList(_key, DeadKey, Dead);
		Crit_Hit = GDEDataManager.GetStringList(_key, Crit_HitKey, Crit_Hit);
		Crit_Attack = GDEDataManager.GetStringList(_key, Crit_AttackKey, Crit_Attack);
		LastHit = GDEDataManager.GetStringList(_key, LastHitKey, LastHit);
	}

	public GDECharacter_TextData ShallowClone()
	{
		GDECharacter_TextData gDECharacter_TextData = new GDECharacter_TextData(Guid.NewGuid().ToString());
		gDECharacter_TextData.LowHP = new List<string>(LowHP);
		gDECharacter_TextData.Set_LowHP();
		gDECharacter_TextData.Healing = new List<string>(Healing);
		gDECharacter_TextData.Set_Healing();
		gDECharacter_TextData.Dead = new List<string>(Dead);
		gDECharacter_TextData.Set_Dead();
		gDECharacter_TextData.Crit_Hit = new List<string>(Crit_Hit);
		gDECharacter_TextData.Set_Crit_Hit();
		gDECharacter_TextData.Crit_Attack = new List<string>(Crit_Attack);
		gDECharacter_TextData.Set_Crit_Attack();
		gDECharacter_TextData.LastHit = new List<string>(LastHit);
		gDECharacter_TextData.Set_LastHit();
		return gDECharacter_TextData;
	}

	public GDECharacter_TextData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_LowHP()
	{
		GDEDataManager.ResetToDefault(_key, LowHPKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(LowHPKey, out LowHP);
	}

	public void Reset_Healing()
	{
		GDEDataManager.ResetToDefault(_key, HealingKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(HealingKey, out Healing);
	}

	public void Reset_Dead()
	{
		GDEDataManager.ResetToDefault(_key, DeadKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(DeadKey, out Dead);
	}

	public void Reset_Crit_Hit()
	{
		GDEDataManager.ResetToDefault(_key, Crit_HitKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Crit_HitKey, out Crit_Hit);
	}

	public void Reset_Crit_Attack()
	{
		GDEDataManager.ResetToDefault(_key, Crit_AttackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Crit_AttackKey, out Crit_Attack);
	}

	public void Reset_LastHit()
	{
		GDEDataManager.ResetToDefault(_key, LastHitKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(LastHitKey, out LastHit);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, LowHPKey);
		GDEDataManager.ResetToDefault(_key, HealingKey);
		GDEDataManager.ResetToDefault(_key, DeadKey);
		GDEDataManager.ResetToDefault(_key, Crit_HitKey);
		GDEDataManager.ResetToDefault(_key, Crit_AttackKey);
		GDEDataManager.ResetToDefault(_key, LastHitKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
