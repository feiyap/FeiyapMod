using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEEnemyQueueData : IGDEData
{
	private static string SchemaName = "EnemyQueue";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string UseCustomPositionKey = "UseCustomPosition";

	private bool _UseCustomPosition;

	private static string CustomBGMKey = "CustomBGM";

	private bool _CustomBGM;

	private static string Wave2TurnKey = "Wave2Turn";

	private int _Wave2Turn;

	private static string Wave3TurnKey = "Wave3Turn";

	private int _Wave3Turn;

	private static string CustomeFogTurnKey = "CustomeFogTurn";

	private int _CustomeFogTurn;

	private static string BattleExtendedKey = "BattleExtended";

	private string _BattleExtended;

	private static string DialogueObjectKey = "DialogueObject";

	private GameObject _DialogueObject;

	public string DialogueObject_Path;

	private static string BattleRewardKey = "BattleReward";

	private GDERewardData _BattleReward;

	private static string PosKey = "Pos";

	public List<Vector3> Pos;

	private static string EnemysKey = "Enemys";

	public List<GDEEnemyData> Enemys;

	private static string Wave2Key = "Wave2";

	public List<GDEEnemyData> Wave2;

	private static string Wave3Key = "Wave3";

	public List<GDEEnemyData> Wave3;

	public bool Lock
	{
		get
		{
			return _Lock;
		}
		set
		{
			if (_Lock != value)
			{
				_Lock = value;
				GDEDataManager.SetBool(_key, LockKey, _Lock);
			}
		}
	}

	public bool UseCustomPosition
	{
		get
		{
			return _UseCustomPosition;
		}
		set
		{
			if (_UseCustomPosition != value)
			{
				_UseCustomPosition = value;
				GDEDataManager.SetBool(_key, UseCustomPositionKey, _UseCustomPosition);
			}
		}
	}

	public bool CustomBGM
	{
		get
		{
			return _CustomBGM;
		}
		set
		{
			if (_CustomBGM != value)
			{
				_CustomBGM = value;
				GDEDataManager.SetBool(_key, CustomBGMKey, _CustomBGM);
			}
		}
	}

	public int Wave2Turn
	{
		get
		{
			return _Wave2Turn;
		}
		set
		{
			if (_Wave2Turn != value)
			{
				_Wave2Turn = value;
				GDEDataManager.SetInt(_key, Wave2TurnKey, _Wave2Turn);
			}
		}
	}

	public int Wave3Turn
	{
		get
		{
			return _Wave3Turn;
		}
		set
		{
			if (_Wave3Turn != value)
			{
				_Wave3Turn = value;
				GDEDataManager.SetInt(_key, Wave3TurnKey, _Wave3Turn);
			}
		}
	}

	public int CustomeFogTurn
	{
		get
		{
			return _CustomeFogTurn;
		}
		set
		{
			if (_CustomeFogTurn != value)
			{
				_CustomeFogTurn = value;
				GDEDataManager.SetInt(_key, CustomeFogTurnKey, _CustomeFogTurn);
			}
		}
	}

	public string BattleExtended
	{
		get
		{
			return _BattleExtended;
		}
		set
		{
			if (_BattleExtended != value)
			{
				_BattleExtended = value;
				GDEDataManager.SetString(_key, BattleExtendedKey, _BattleExtended);
			}
		}
	}

	private GameObject DialogueObject
	{
		get
		{
			return null;
		}
		set
		{
			if (_DialogueObject != value)
			{
				_DialogueObject = value;
			}
		}
	}

	public GDERewardData BattleReward
	{
		get
		{
			return _BattleReward;
		}
		set
		{
			if (_BattleReward != value)
			{
				_BattleReward = value;
				GDEDataManager.SetCustom(_key, BattleRewardKey, _BattleReward);
			}
		}
	}

	public void Set_Pos()
	{
		GDEDataManager.SetVector3List(_key, PosKey, Pos);
	}

	public void Set_Enemys()
	{
		GDEDataManager.SetCustomList(_key, EnemysKey, Enemys);
	}

	public void Set_Wave2()
	{
		GDEDataManager.SetCustomList(_key, Wave2Key, Wave2);
	}

	public void Set_Wave3()
	{
		GDEDataManager.SetCustomList(_key, Wave3Key, Wave3);
	}

	public GDEEnemyQueueData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "EnemyQueue");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, UseCustomPosition.ToGDEDict(UseCustomPositionKey));
		dictionary.Merge(true, CustomBGM.ToGDEDict(CustomBGMKey));
		dictionary.Merge(true, Wave2Turn.ToGDEDict(Wave2TurnKey));
		dictionary.Merge(true, Wave3Turn.ToGDEDict(Wave3TurnKey));
		dictionary.Merge(true, CustomeFogTurn.ToGDEDict(CustomeFogTurnKey));
		dictionary.Merge(true, BattleExtended.ToGDEDict(BattleExtendedKey));
		dictionary.Merge(true, Pos.ToGDEDict(PosKey));
		dictionary.Merge(true, BattleReward.ToGDEDict(BattleRewardKey));
		dictionary.Merge(true, Enemys.ToGDEDict(EnemysKey));
		dictionary.Merge(true, Wave2.ToGDEDict(Wave2Key));
		dictionary.Merge(true, Wave3.ToGDEDict(Wave3Key));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(BattleReward, rebuildKeyList);
		BattleReward.UpdateCustomItems(rebuildKeyList);
		if (Enemys != null)
		{
			for (int i = 0; i < Enemys.Count; i++)
			{
				GDEDataManager.UpdateItem(Enemys[i], rebuildKeyList);
				Enemys[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Wave2 != null)
		{
			for (int j = 0; j < Wave2.Count; j++)
			{
				GDEDataManager.UpdateItem(Wave2[j], rebuildKeyList);
				Wave2[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Wave3 != null)
		{
			for (int k = 0; k < Wave3.Count; k++)
			{
				GDEDataManager.UpdateItem(Wave3[k], rebuildKeyList);
				Wave3[k].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetBool(UseCustomPositionKey, out _UseCustomPosition, _key);
		dict.TryGetBool(CustomBGMKey, out _CustomBGM, _key);
		dict.TryGetInt(Wave2TurnKey, out _Wave2Turn, _key);
		dict.TryGetInt(Wave3TurnKey, out _Wave3Turn, _key);
		dict.TryGetInt(CustomeFogTurnKey, out _CustomeFogTurn, _key);
		dict.TryGetString(BattleExtendedKey, out _BattleExtended, _key);
		dict.TryGetString(DialogueObjectKey, out DialogueObject_Path);
		dict.TryGetString(BattleRewardKey, out var value);
		_BattleReward = new GDERewardData(value);
		dict.TryGetVector3List(PosKey, out Pos);
		dict.TryGetCustomList(EnemysKey, out Enemys);
		dict.TryGetCustomList(Wave2Key, out Wave2);
		dict.TryGetCustomList(Wave3Key, out Wave3);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_UseCustomPosition = GDEDataManager.GetBool(_key, UseCustomPositionKey, _UseCustomPosition);
		_CustomBGM = GDEDataManager.GetBool(_key, CustomBGMKey, _CustomBGM);
		_Wave2Turn = GDEDataManager.GetInt(_key, Wave2TurnKey, _Wave2Turn);
		_Wave3Turn = GDEDataManager.GetInt(_key, Wave3TurnKey, _Wave3Turn);
		_CustomeFogTurn = GDEDataManager.GetInt(_key, CustomeFogTurnKey, _CustomeFogTurn);
		_BattleExtended = GDEDataManager.GetString(_key, BattleExtendedKey, _BattleExtended);
		DialogueObject_Path = ModInfo.GetGameObjectPath(_key, DialogueObjectKey, DialogueObject_Path);
		_BattleReward = GDEDataManager.GetCustom(_key, BattleRewardKey, _BattleReward);
		Pos = GDEDataManager.GetVector3List(_key, PosKey, Pos);
		Enemys = GDEDataManager.GetCustomList(_key, EnemysKey, Enemys);
		Wave2 = GDEDataManager.GetCustomList(_key, Wave2Key, Wave2);
		Wave3 = GDEDataManager.GetCustomList(_key, Wave3Key, Wave3);
	}

	public GDEEnemyQueueData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEEnemyQueueData obj = new GDEEnemyQueueData(key)
		{
			Lock = Lock,
			UseCustomPosition = UseCustomPosition,
			CustomBGM = CustomBGM,
			Wave2Turn = Wave2Turn,
			Wave3Turn = Wave3Turn,
			CustomeFogTurn = CustomeFogTurn,
			BattleExtended = BattleExtended
		};
		GDEDataManager.Get(_key, out var _);
		obj.DialogueObject_Path = DialogueObject_Path;
		obj.BattleReward = BattleReward;
		obj.Pos = new List<Vector3>(Pos);
		obj.Set_Pos();
		obj.Enemys = new List<GDEEnemyData>(Enemys);
		obj.Set_Enemys();
		obj.Wave2 = new List<GDEEnemyData>(Wave2);
		obj.Set_Wave2();
		obj.Wave3 = new List<GDEEnemyData>(Wave3);
		obj.Set_Wave3();
		return obj;
	}

	public GDEEnemyQueueData DeepClone()
	{
		GDEEnemyQueueData gDEEnemyQueueData = ShallowClone();
		gDEEnemyQueueData.BattleReward = BattleReward.DeepClone();
		gDEEnemyQueueData.Enemys = new List<GDEEnemyData>();
		if (Enemys != null)
		{
			foreach (GDEEnemyData enemy in Enemys)
			{
				gDEEnemyQueueData.Enemys.Add(enemy.DeepClone());
			}
		}
		gDEEnemyQueueData.Set_Enemys();
		gDEEnemyQueueData.Wave2 = new List<GDEEnemyData>();
		if (Wave2 != null)
		{
			foreach (GDEEnemyData item in Wave2)
			{
				gDEEnemyQueueData.Wave2.Add(item.DeepClone());
			}
		}
		gDEEnemyQueueData.Set_Wave2();
		gDEEnemyQueueData.Wave3 = new List<GDEEnemyData>();
		if (Wave3 != null)
		{
			foreach (GDEEnemyData item2 in Wave3)
			{
				gDEEnemyQueueData.Wave3.Add(item2.DeepClone());
			}
		}
		gDEEnemyQueueData.Set_Wave3();
		return gDEEnemyQueueData;
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_UseCustomPosition()
	{
		GDEDataManager.ResetToDefault(_key, UseCustomPositionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(UseCustomPositionKey, out _UseCustomPosition, _key);
	}

	public void Reset_CustomBGM()
	{
		GDEDataManager.ResetToDefault(_key, CustomBGMKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CustomBGMKey, out _CustomBGM, _key);
	}

	public void Reset_Wave2Turn()
	{
		GDEDataManager.ResetToDefault(_key, Wave2TurnKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(Wave2TurnKey, out _Wave2Turn, _key);
	}

	public void Reset_Wave3Turn()
	{
		GDEDataManager.ResetToDefault(_key, Wave3TurnKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(Wave3TurnKey, out _Wave3Turn, _key);
	}

	public void Reset_CustomeFogTurn()
	{
		GDEDataManager.ResetToDefault(_key, CustomeFogTurnKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(CustomeFogTurnKey, out _CustomeFogTurn, _key);
	}

	public void Reset_BattleExtended()
	{
		GDEDataManager.ResetToDefault(_key, BattleExtendedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleExtendedKey, out _BattleExtended, _key);
	}

	public void Reset_DialogueObject()
	{
		GDEDataManager.ResetToDefault(_key, DialogueObjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(DialogueObjectKey, out _DialogueObject, _key);
	}

	public void Reset_Pos()
	{
		GDEDataManager.ResetToDefault(_key, PosKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector3List(PosKey, out Pos, _key);
	}

	public void Reset_BattleReward()
	{
		GDEDataManager.ResetToDefault(_key, BattleRewardKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleRewardKey, out var value);
		_BattleReward = new GDERewardData(value);
		BattleReward.ResetAll();
	}

	public void Reset_Enemys()
	{
		GDEDataManager.ResetToDefault(_key, EnemysKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EnemysKey, out Enemys);
		Enemys = GDEDataManager.GetCustomList(_key, EnemysKey, Enemys);
		Enemys.ForEach(delegate(GDEEnemyData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Wave2()
	{
		GDEDataManager.ResetToDefault(_key, Wave2Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(Wave2Key, out Wave2);
		Wave2 = GDEDataManager.GetCustomList(_key, Wave2Key, Wave2);
		Wave2.ForEach(delegate(GDEEnemyData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Wave3()
	{
		GDEDataManager.ResetToDefault(_key, Wave3Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(Wave3Key, out Wave3);
		Wave3 = GDEDataManager.GetCustomList(_key, Wave3Key, Wave3);
		Wave3.ForEach(delegate(GDEEnemyData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, EnemysKey);
		GDEDataManager.ResetToDefault(_key, PosKey);
		GDEDataManager.ResetToDefault(_key, BattleRewardKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, UseCustomPositionKey);
		GDEDataManager.ResetToDefault(_key, Wave2Key);
		GDEDataManager.ResetToDefault(_key, Wave3Key);
		GDEDataManager.ResetToDefault(_key, Wave2TurnKey);
		GDEDataManager.ResetToDefault(_key, Wave3TurnKey);
		GDEDataManager.ResetToDefault(_key, CustomeFogTurnKey);
		GDEDataManager.ResetToDefault(_key, CustomBGMKey);
		GDEDataManager.ResetToDefault(_key, BattleExtendedKey);
		GDEDataManager.ResetToDefault(_key, DialogueObjectKey);
		Reset_BattleReward();
		Reset_Enemys();
		Reset_Wave2();
		Reset_Wave3();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
