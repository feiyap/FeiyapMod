using System;
using System.Collections.Generic;

namespace GameDataEditor;

public class GDESimpleCampDialogueData : IGDEData
{
	private static string SchemaName = "SimpleCampDialogue";

	private static string CharAKey = "CharA";

	private GDECharacterData _CharA;

	private static string CharBKey = "CharB";

	private GDECharacterData _CharB;

	private static string DialoguesKey = "Dialogues";

	public List<string> Dialogues;

	public GDECharacterData CharA
	{
		get
		{
			return _CharA;
		}
		set
		{
			if (_CharA != value)
			{
				_CharA = value;
				GDEDataManager.SetCustom(_key, CharAKey, _CharA);
			}
		}
	}

	public GDECharacterData CharB
	{
		get
		{
			return _CharB;
		}
		set
		{
			if (_CharB != value)
			{
				_CharB = value;
				GDEDataManager.SetCustom(_key, CharBKey, _CharB);
			}
		}
	}

	public void Set_Dialogues()
	{
		GDEDataManager.SetStringList(_key, DialoguesKey, Dialogues);
	}

	public GDESimpleCampDialogueData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SimpleCampDialogue");
		dictionary.Merge(true, Dialogues.ToGDEDict(DialoguesKey));
		dictionary.Merge(true, CharA.ToGDEDict(CharAKey));
		dictionary.Merge(true, CharB.ToGDEDict(CharBKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(CharA, rebuildKeyList);
		CharA.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(CharB, rebuildKeyList);
		CharB.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetString(CharAKey, out var value);
		_CharA = new GDECharacterData(value);
		dict.TryGetString(CharBKey, out value);
		_CharB = new GDECharacterData(value);
		dict.TryGetStringList(DialoguesKey, out Dialogues);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_CharA = GDEDataManager.GetCustom(_key, CharAKey, _CharA);
		_CharB = GDEDataManager.GetCustom(_key, CharBKey, _CharB);
		Dialogues = GDEDataManager.GetStringList(_key, DialoguesKey, Dialogues);
	}

	public GDESimpleCampDialogueData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDESimpleCampDialogueData gDESimpleCampDialogueData = new GDESimpleCampDialogueData(key);
		gDESimpleCampDialogueData.CharA = CharA;
		gDESimpleCampDialogueData.CharB = CharB;
		gDESimpleCampDialogueData.Dialogues = new List<string>(Dialogues);
		gDESimpleCampDialogueData.Set_Dialogues();
		return gDESimpleCampDialogueData;
	}

	public GDESimpleCampDialogueData DeepClone()
	{
		GDESimpleCampDialogueData gDESimpleCampDialogueData = ShallowClone();
		gDESimpleCampDialogueData.CharA = CharA.DeepClone();
		gDESimpleCampDialogueData.CharB = CharB.DeepClone();
		return gDESimpleCampDialogueData;
	}

	public void Reset_Dialogues()
	{
		GDEDataManager.ResetToDefault(_key, DialoguesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(DialoguesKey, out Dialogues, _key);
	}

	public void Reset_CharA()
	{
		GDEDataManager.ResetToDefault(_key, CharAKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CharAKey, out var value);
		_CharA = new GDECharacterData(value);
		CharA.ResetAll();
	}

	public void Reset_CharB()
	{
		GDEDataManager.ResetToDefault(_key, CharBKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CharBKey, out var value);
		_CharB = new GDECharacterData(value);
		CharB.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, CharAKey);
		GDEDataManager.ResetToDefault(_key, CharBKey);
		GDEDataManager.ResetToDefault(_key, DialoguesKey);
		Reset_CharA();
		Reset_CharB();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
