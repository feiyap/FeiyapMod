using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEStageData : IGDEData
{
	private static string SchemaName = "Stage";

	private static string CampKey = "Camp";

	private bool _Camp;

	private static string Cursed_NomalEnemyKey = "Cursed_NomalEnemy";

	private bool _Cursed_NomalEnemy;

	private static string Cursed_EventEnemyKey = "Cursed_EventEnemy";

	private bool _Cursed_EventEnemy;

	private static string StoryMapKey = "StoryMap";

	private bool _StoryMap;

	private static string EnemyNumKey = "EnemyNum";

	private int _EnemyNum;

	private static string Event_SKey = "Event_S";

	private int _Event_S;

	private static string Event_LKey = "Event_L";

	private int _Event_L;

	private static string RareEvent_LKey = "RareEvent_L";

	private int _RareEvent_L;

	private static string RareEvent_SKey = "RareEvent_S";

	private int _RareEvent_S;

	private static string Event_EnemyNumKey = "Event_EnemyNum";

	private int _Event_EnemyNum;

	private static string DefultFogTurnKey = "DefultFogTurn";

	private int _DefultFogTurn;

	private static string StrongEnemyNumKey = "StrongEnemyNum";

	private int _StrongEnemyNum;

	private static string BattleSoulStoneNumKey = "BattleSoulStoneNum";

	private int _BattleSoulStoneNum;

	private static string BattleBossSouleStoneNumKey = "BattleBossSouleStoneNum";

	private int _BattleBossSouleStoneNum;

	private static string BlockPerKey = "BlockPer";

	private float _BlockPer;

	private static string MapSizeKey = "MapSize";

	private Vector2 _MapSize;

	private static string Tile_IsoKey = "Tile_Iso";

	private GameObject _Tile_Iso;

	public string Tile_Iso_Path;

	private static string StageEffectKey = "StageEffect";

	private GameObject _StageEffect;

	public string StageEffect_Path;

	private static string BattleMapKey = "BattleMap";

	private GDEBattleMapsData _BattleMap;

	private static string FixedObjectKey = "FixedObject";

	private GDEFieldObjectData _FixedObject;

	private static string FieldEnemyKey = "FieldEnemy";

	public List<GDEEnemyQueueData> FieldEnemy;

	private static string EventObject_SKey = "EventObject_S";

	public List<GDEFieldObjectData> EventObject_S;

	private static string EventObject_LKey = "EventObject_L";

	public List<GDEFieldObjectData> EventObject_L;

	private static string EventEnemyKey = "EventEnemy";

	public List<GDEEnemyQueueData> EventEnemy;

	private static string BossesKey = "Bosses";

	public List<GDEEnemyQueueData> Bosses;

	private static string RandomEventListKey = "RandomEventList";

	public List<GDERandomEventData> RandomEventList;

	public bool Camp
	{
		get
		{
			return _Camp;
		}
		set
		{
			if (_Camp != value)
			{
				_Camp = value;
				GDEDataManager.SetBool(_key, CampKey, _Camp);
			}
		}
	}

	public bool Cursed_NomalEnemy
	{
		get
		{
			return _Cursed_NomalEnemy;
		}
		set
		{
			if (_Cursed_NomalEnemy != value)
			{
				_Cursed_NomalEnemy = value;
				GDEDataManager.SetBool(_key, Cursed_NomalEnemyKey, _Cursed_NomalEnemy);
			}
		}
	}

	public bool Cursed_EventEnemy
	{
		get
		{
			return _Cursed_EventEnemy;
		}
		set
		{
			if (_Cursed_EventEnemy != value)
			{
				_Cursed_EventEnemy = value;
				GDEDataManager.SetBool(_key, Cursed_EventEnemyKey, _Cursed_EventEnemy);
			}
		}
	}

	public bool StoryMap
	{
		get
		{
			return _StoryMap;
		}
		set
		{
			if (_StoryMap != value)
			{
				_StoryMap = value;
				GDEDataManager.SetBool(_key, StoryMapKey, _StoryMap);
			}
		}
	}

	public int EnemyNum
	{
		get
		{
			return _EnemyNum;
		}
		set
		{
			if (_EnemyNum != value)
			{
				_EnemyNum = value;
				GDEDataManager.SetInt(_key, EnemyNumKey, _EnemyNum);
			}
		}
	}

	public int Event_S
	{
		get
		{
			return _Event_S;
		}
		set
		{
			if (_Event_S != value)
			{
				_Event_S = value;
				GDEDataManager.SetInt(_key, Event_SKey, _Event_S);
			}
		}
	}

	public int Event_L
	{
		get
		{
			return _Event_L;
		}
		set
		{
			if (_Event_L != value)
			{
				_Event_L = value;
				GDEDataManager.SetInt(_key, Event_LKey, _Event_L);
			}
		}
	}

	public int RareEvent_L
	{
		get
		{
			return _RareEvent_L;
		}
		set
		{
			if (_RareEvent_L != value)
			{
				_RareEvent_L = value;
				GDEDataManager.SetInt(_key, RareEvent_LKey, _RareEvent_L);
			}
		}
	}

	public int RareEvent_S
	{
		get
		{
			return _RareEvent_S;
		}
		set
		{
			if (_RareEvent_S != value)
			{
				_RareEvent_S = value;
				GDEDataManager.SetInt(_key, RareEvent_SKey, _RareEvent_S);
			}
		}
	}

	public int Event_EnemyNum
	{
		get
		{
			return _Event_EnemyNum;
		}
		set
		{
			if (_Event_EnemyNum != value)
			{
				_Event_EnemyNum = value;
				GDEDataManager.SetInt(_key, Event_EnemyNumKey, _Event_EnemyNum);
			}
		}
	}

	public int DefultFogTurn
	{
		get
		{
			return _DefultFogTurn;
		}
		set
		{
			if (_DefultFogTurn != value)
			{
				_DefultFogTurn = value;
				GDEDataManager.SetInt(_key, DefultFogTurnKey, _DefultFogTurn);
			}
		}
	}

	public int StrongEnemyNum
	{
		get
		{
			return _StrongEnemyNum;
		}
		set
		{
			if (_StrongEnemyNum != value)
			{
				_StrongEnemyNum = value;
				GDEDataManager.SetInt(_key, StrongEnemyNumKey, _StrongEnemyNum);
			}
		}
	}

	public int BattleSoulStoneNum
	{
		get
		{
			return _BattleSoulStoneNum;
		}
		set
		{
			if (_BattleSoulStoneNum != value)
			{
				_BattleSoulStoneNum = value;
				GDEDataManager.SetInt(_key, BattleSoulStoneNumKey, _BattleSoulStoneNum);
			}
		}
	}

	public int BattleBossSouleStoneNum
	{
		get
		{
			return _BattleBossSouleStoneNum;
		}
		set
		{
			if (_BattleBossSouleStoneNum != value)
			{
				_BattleBossSouleStoneNum = value;
				GDEDataManager.SetInt(_key, BattleBossSouleStoneNumKey, _BattleBossSouleStoneNum);
			}
		}
	}

	public float BlockPer
	{
		get
		{
			return _BlockPer;
		}
		set
		{
			if (_BlockPer != value)
			{
				_BlockPer = value;
				GDEDataManager.SetFloat(_key, BlockPerKey, _BlockPer);
			}
		}
	}

	public Vector2 MapSize
	{
		get
		{
			return _MapSize;
		}
		set
		{
			if (_MapSize != value)
			{
				_MapSize = value;
				GDEDataManager.SetVector2(_key, MapSizeKey, _MapSize);
			}
		}
	}

	private GameObject Tile_Iso
	{
		get
		{
			return null;
		}
		set
		{
			if (_Tile_Iso != value)
			{
				_Tile_Iso = value;
			}
		}
	}

	private GameObject StageEffect
	{
		get
		{
			return null;
		}
		set
		{
			if (_StageEffect != value)
			{
				_StageEffect = value;
			}
		}
	}

	public GDEBattleMapsData BattleMap
	{
		get
		{
			return _BattleMap;
		}
		set
		{
			if (_BattleMap != value)
			{
				_BattleMap = value;
				GDEDataManager.SetCustom(_key, BattleMapKey, _BattleMap);
			}
		}
	}

	public GDEFieldObjectData FixedObject
	{
		get
		{
			return _FixedObject;
		}
		set
		{
			if (_FixedObject != value)
			{
				_FixedObject = value;
				GDEDataManager.SetCustom(_key, FixedObjectKey, _FixedObject);
			}
		}
	}

	public void Set_FieldEnemy()
	{
		GDEDataManager.SetCustomList(_key, FieldEnemyKey, FieldEnemy);
	}

	public void Set_EventObject_S()
	{
		GDEDataManager.SetCustomList(_key, EventObject_SKey, EventObject_S);
	}

	public void Set_EventObject_L()
	{
		GDEDataManager.SetCustomList(_key, EventObject_LKey, EventObject_L);
	}

	public void Set_EventEnemy()
	{
		GDEDataManager.SetCustomList(_key, EventEnemyKey, EventEnemy);
	}

	public void Set_Bosses()
	{
		GDEDataManager.SetCustomList(_key, BossesKey, Bosses);
	}

	public void Set_RandomEventList()
	{
		GDEDataManager.SetCustomList(_key, RandomEventListKey, RandomEventList);
	}

	public GDEStageData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Stage");
		dictionary.Merge(true, Camp.ToGDEDict(CampKey));
		dictionary.Merge(true, Cursed_NomalEnemy.ToGDEDict(Cursed_NomalEnemyKey));
		dictionary.Merge(true, Cursed_EventEnemy.ToGDEDict(Cursed_EventEnemyKey));
		dictionary.Merge(true, StoryMap.ToGDEDict(StoryMapKey));
		dictionary.Merge(true, EnemyNum.ToGDEDict(EnemyNumKey));
		dictionary.Merge(true, Event_S.ToGDEDict(Event_SKey));
		dictionary.Merge(true, Event_L.ToGDEDict(Event_LKey));
		dictionary.Merge(true, RareEvent_L.ToGDEDict(RareEvent_LKey));
		dictionary.Merge(true, RareEvent_S.ToGDEDict(RareEvent_SKey));
		dictionary.Merge(true, Event_EnemyNum.ToGDEDict(Event_EnemyNumKey));
		dictionary.Merge(true, DefultFogTurn.ToGDEDict(DefultFogTurnKey));
		dictionary.Merge(true, StrongEnemyNum.ToGDEDict(StrongEnemyNumKey));
		dictionary.Merge(true, BattleSoulStoneNum.ToGDEDict(BattleSoulStoneNumKey));
		dictionary.Merge(true, BattleBossSouleStoneNum.ToGDEDict(BattleBossSouleStoneNumKey));
		dictionary.Merge(true, BlockPer.ToGDEDict(BlockPerKey));
		dictionary.Merge(true, MapSize.ToGDEDict(MapSizeKey));
		dictionary.Merge(true, BattleMap.ToGDEDict(BattleMapKey));
		dictionary.Merge(true, FixedObject.ToGDEDict(FixedObjectKey));
		dictionary.Merge(true, FieldEnemy.ToGDEDict(FieldEnemyKey));
		dictionary.Merge(true, EventObject_S.ToGDEDict(EventObject_SKey));
		dictionary.Merge(true, EventObject_L.ToGDEDict(EventObject_LKey));
		dictionary.Merge(true, EventEnemy.ToGDEDict(EventEnemyKey));
		dictionary.Merge(true, Bosses.ToGDEDict(BossesKey));
		dictionary.Merge(true, RandomEventList.ToGDEDict(RandomEventListKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(BattleMap, rebuildKeyList);
		BattleMap.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(FixedObject, rebuildKeyList);
		FixedObject.UpdateCustomItems(rebuildKeyList);
		if (FieldEnemy != null)
		{
			for (int i = 0; i < FieldEnemy.Count; i++)
			{
				GDEDataManager.UpdateItem(FieldEnemy[i], rebuildKeyList);
				FieldEnemy[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (EventObject_S != null)
		{
			for (int j = 0; j < EventObject_S.Count; j++)
			{
				GDEDataManager.UpdateItem(EventObject_S[j], rebuildKeyList);
				EventObject_S[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (EventObject_L != null)
		{
			for (int k = 0; k < EventObject_L.Count; k++)
			{
				GDEDataManager.UpdateItem(EventObject_L[k], rebuildKeyList);
				EventObject_L[k].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (EventEnemy != null)
		{
			for (int l = 0; l < EventEnemy.Count; l++)
			{
				GDEDataManager.UpdateItem(EventEnemy[l], rebuildKeyList);
				EventEnemy[l].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Bosses != null)
		{
			for (int m = 0; m < Bosses.Count; m++)
			{
				GDEDataManager.UpdateItem(Bosses[m], rebuildKeyList);
				Bosses[m].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (RandomEventList != null)
		{
			for (int n = 0; n < RandomEventList.Count; n++)
			{
				GDEDataManager.UpdateItem(RandomEventList[n], rebuildKeyList);
				RandomEventList[n].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(CampKey, out _Camp, _key);
		dict.TryGetBool(Cursed_NomalEnemyKey, out _Cursed_NomalEnemy, _key);
		dict.TryGetBool(Cursed_EventEnemyKey, out _Cursed_EventEnemy, _key);
		dict.TryGetBool(StoryMapKey, out _StoryMap, _key);
		dict.TryGetInt(EnemyNumKey, out _EnemyNum, _key);
		dict.TryGetInt(Event_SKey, out _Event_S, _key);
		dict.TryGetInt(Event_LKey, out _Event_L, _key);
		dict.TryGetInt(RareEvent_LKey, out _RareEvent_L, _key);
		dict.TryGetInt(RareEvent_SKey, out _RareEvent_S, _key);
		dict.TryGetInt(Event_EnemyNumKey, out _Event_EnemyNum, _key);
		dict.TryGetInt(DefultFogTurnKey, out _DefultFogTurn, _key);
		dict.TryGetInt(StrongEnemyNumKey, out _StrongEnemyNum, _key);
		dict.TryGetInt(BattleSoulStoneNumKey, out _BattleSoulStoneNum, _key);
		dict.TryGetInt(BattleBossSouleStoneNumKey, out _BattleBossSouleStoneNum, _key);
		dict.TryGetFloat(BlockPerKey, out _BlockPer, _key);
		dict.TryGetVector2(MapSizeKey, out _MapSize, _key);
		dict.TryGetString(Tile_IsoKey, out Tile_Iso_Path);
		dict.TryGetString(StageEffectKey, out StageEffect_Path);
		dict.TryGetString(BattleMapKey, out var value);
		_BattleMap = new GDEBattleMapsData(value);
		dict.TryGetString(FixedObjectKey, out value);
		_FixedObject = new GDEFieldObjectData(value);
		dict.TryGetCustomList(FieldEnemyKey, out FieldEnemy);
		dict.TryGetCustomList(EventObject_SKey, out EventObject_S);
		dict.TryGetCustomList(EventObject_LKey, out EventObject_L);
		dict.TryGetCustomList(EventEnemyKey, out EventEnemy);
		dict.TryGetCustomList(BossesKey, out Bosses);
		dict.TryGetCustomList(RandomEventListKey, out RandomEventList);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Camp = GDEDataManager.GetBool(_key, CampKey, _Camp);
		_Cursed_NomalEnemy = GDEDataManager.GetBool(_key, Cursed_NomalEnemyKey, _Cursed_NomalEnemy);
		_Cursed_EventEnemy = GDEDataManager.GetBool(_key, Cursed_EventEnemyKey, _Cursed_EventEnemy);
		_StoryMap = GDEDataManager.GetBool(_key, StoryMapKey, _StoryMap);
		_EnemyNum = GDEDataManager.GetInt(_key, EnemyNumKey, _EnemyNum);
		_Event_S = GDEDataManager.GetInt(_key, Event_SKey, _Event_S);
		_Event_L = GDEDataManager.GetInt(_key, Event_LKey, _Event_L);
		_RareEvent_L = GDEDataManager.GetInt(_key, RareEvent_LKey, _RareEvent_L);
		_RareEvent_S = GDEDataManager.GetInt(_key, RareEvent_SKey, _RareEvent_S);
		_Event_EnemyNum = GDEDataManager.GetInt(_key, Event_EnemyNumKey, _Event_EnemyNum);
		_DefultFogTurn = GDEDataManager.GetInt(_key, DefultFogTurnKey, _DefultFogTurn);
		_StrongEnemyNum = GDEDataManager.GetInt(_key, StrongEnemyNumKey, _StrongEnemyNum);
		_BattleSoulStoneNum = GDEDataManager.GetInt(_key, BattleSoulStoneNumKey, _BattleSoulStoneNum);
		_BattleBossSouleStoneNum = GDEDataManager.GetInt(_key, BattleBossSouleStoneNumKey, _BattleBossSouleStoneNum);
		_BlockPer = GDEDataManager.GetFloat(_key, BlockPerKey, _BlockPer);
		_MapSize = GDEDataManager.GetVector2(_key, MapSizeKey, _MapSize);
		Tile_Iso_Path = ModInfo.GetGameObjectPath(_key, Tile_IsoKey, Tile_Iso_Path);
		StageEffect_Path = ModInfo.GetGameObjectPath(_key, StageEffectKey, StageEffect_Path);
		_BattleMap = GDEDataManager.GetCustom(_key, BattleMapKey, _BattleMap);
		_FixedObject = GDEDataManager.GetCustom(_key, FixedObjectKey, _FixedObject);
		FieldEnemy = GDEDataManager.GetCustomList(_key, FieldEnemyKey, FieldEnemy);
		EventObject_S = GDEDataManager.GetCustomList(_key, EventObject_SKey, EventObject_S);
		EventObject_L = GDEDataManager.GetCustomList(_key, EventObject_LKey, EventObject_L);
		EventEnemy = GDEDataManager.GetCustomList(_key, EventEnemyKey, EventEnemy);
		Bosses = GDEDataManager.GetCustomList(_key, BossesKey, Bosses);
		RandomEventList = GDEDataManager.GetCustomList(_key, RandomEventListKey, RandomEventList);
	}

	public GDEStageData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEStageData obj = new GDEStageData(key)
		{
			Camp = Camp,
			Cursed_NomalEnemy = Cursed_NomalEnemy,
			Cursed_EventEnemy = Cursed_EventEnemy,
			StoryMap = StoryMap,
			EnemyNum = EnemyNum,
			Event_S = Event_S,
			Event_L = Event_L,
			RareEvent_L = RareEvent_L,
			RareEvent_S = RareEvent_S,
			Event_EnemyNum = Event_EnemyNum,
			DefultFogTurn = DefultFogTurn,
			StrongEnemyNum = StrongEnemyNum,
			BattleSoulStoneNum = BattleSoulStoneNum,
			BattleBossSouleStoneNum = BattleBossSouleStoneNum,
			BlockPer = BlockPer,
			MapSize = MapSize
		};
		GDEDataManager.Get(_key, out var _);
		obj.Tile_Iso_Path = Tile_Iso_Path;
		obj.StageEffect_Path = StageEffect_Path;
		obj.BattleMap = BattleMap;
		obj.FixedObject = FixedObject;
		obj.FieldEnemy = new List<GDEEnemyQueueData>(FieldEnemy);
		obj.Set_FieldEnemy();
		obj.EventObject_S = new List<GDEFieldObjectData>(EventObject_S);
		obj.Set_EventObject_S();
		obj.EventObject_L = new List<GDEFieldObjectData>(EventObject_L);
		obj.Set_EventObject_L();
		obj.EventEnemy = new List<GDEEnemyQueueData>(EventEnemy);
		obj.Set_EventEnemy();
		obj.Bosses = new List<GDEEnemyQueueData>(Bosses);
		obj.Set_Bosses();
		obj.RandomEventList = new List<GDERandomEventData>(RandomEventList);
		obj.Set_RandomEventList();
		return obj;
	}

	public GDEStageData DeepClone()
	{
		GDEStageData gDEStageData = ShallowClone();
		gDEStageData.BattleMap = BattleMap.DeepClone();
		gDEStageData.FixedObject = FixedObject.DeepClone();
		gDEStageData.FieldEnemy = new List<GDEEnemyQueueData>();
		if (FieldEnemy != null)
		{
			foreach (GDEEnemyQueueData item in FieldEnemy)
			{
				gDEStageData.FieldEnemy.Add(item.DeepClone());
			}
		}
		gDEStageData.Set_FieldEnemy();
		gDEStageData.EventObject_S = new List<GDEFieldObjectData>();
		if (EventObject_S != null)
		{
			foreach (GDEFieldObjectData eventObject_ in EventObject_S)
			{
				gDEStageData.EventObject_S.Add(eventObject_.DeepClone());
			}
		}
		gDEStageData.Set_EventObject_S();
		gDEStageData.EventObject_L = new List<GDEFieldObjectData>();
		if (EventObject_L != null)
		{
			foreach (GDEFieldObjectData item2 in EventObject_L)
			{
				gDEStageData.EventObject_L.Add(item2.DeepClone());
			}
		}
		gDEStageData.Set_EventObject_L();
		gDEStageData.EventEnemy = new List<GDEEnemyQueueData>();
		if (EventEnemy != null)
		{
			foreach (GDEEnemyQueueData item3 in EventEnemy)
			{
				gDEStageData.EventEnemy.Add(item3.DeepClone());
			}
		}
		gDEStageData.Set_EventEnemy();
		gDEStageData.Bosses = new List<GDEEnemyQueueData>();
		if (Bosses != null)
		{
			foreach (GDEEnemyQueueData boss in Bosses)
			{
				gDEStageData.Bosses.Add(boss.DeepClone());
			}
		}
		gDEStageData.Set_Bosses();
		gDEStageData.RandomEventList = new List<GDERandomEventData>();
		if (RandomEventList != null)
		{
			foreach (GDERandomEventData randomEvent in RandomEventList)
			{
				gDEStageData.RandomEventList.Add(randomEvent.DeepClone());
			}
		}
		gDEStageData.Set_RandomEventList();
		return gDEStageData;
	}

	public void Reset_Camp()
	{
		GDEDataManager.ResetToDefault(_key, CampKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CampKey, out _Camp, _key);
	}

	public void Reset_Cursed_NomalEnemy()
	{
		GDEDataManager.ResetToDefault(_key, Cursed_NomalEnemyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(Cursed_NomalEnemyKey, out _Cursed_NomalEnemy, _key);
	}

	public void Reset_Cursed_EventEnemy()
	{
		GDEDataManager.ResetToDefault(_key, Cursed_EventEnemyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(Cursed_EventEnemyKey, out _Cursed_EventEnemy, _key);
	}

	public void Reset_StoryMap()
	{
		GDEDataManager.ResetToDefault(_key, StoryMapKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(StoryMapKey, out _StoryMap, _key);
	}

	public void Reset_EnemyNum()
	{
		GDEDataManager.ResetToDefault(_key, EnemyNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(EnemyNumKey, out _EnemyNum, _key);
	}

	public void Reset_Event_S()
	{
		GDEDataManager.ResetToDefault(_key, Event_SKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(Event_SKey, out _Event_S, _key);
	}

	public void Reset_Event_L()
	{
		GDEDataManager.ResetToDefault(_key, Event_LKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(Event_LKey, out _Event_L, _key);
	}

	public void Reset_RareEvent_L()
	{
		GDEDataManager.ResetToDefault(_key, RareEvent_LKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RareEvent_LKey, out _RareEvent_L, _key);
	}

	public void Reset_RareEvent_S()
	{
		GDEDataManager.ResetToDefault(_key, RareEvent_SKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RareEvent_SKey, out _RareEvent_S, _key);
	}

	public void Reset_Event_EnemyNum()
	{
		GDEDataManager.ResetToDefault(_key, Event_EnemyNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(Event_EnemyNumKey, out _Event_EnemyNum, _key);
	}

	public void Reset_DefultFogTurn()
	{
		GDEDataManager.ResetToDefault(_key, DefultFogTurnKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(DefultFogTurnKey, out _DefultFogTurn, _key);
	}

	public void Reset_StrongEnemyNum()
	{
		GDEDataManager.ResetToDefault(_key, StrongEnemyNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StrongEnemyNumKey, out _StrongEnemyNum, _key);
	}

	public void Reset_BattleSoulStoneNum()
	{
		GDEDataManager.ResetToDefault(_key, BattleSoulStoneNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(BattleSoulStoneNumKey, out _BattleSoulStoneNum, _key);
	}

	public void Reset_BattleBossSouleStoneNum()
	{
		GDEDataManager.ResetToDefault(_key, BattleBossSouleStoneNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(BattleBossSouleStoneNumKey, out _BattleBossSouleStoneNum, _key);
	}

	public void Reset_BlockPer()
	{
		GDEDataManager.ResetToDefault(_key, BlockPerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetFloat(BlockPerKey, out _BlockPer, _key);
	}

	public void Reset_MapSize()
	{
		GDEDataManager.ResetToDefault(_key, MapSizeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(MapSizeKey, out _MapSize, _key);
	}

	public void Reset_Tile_Iso()
	{
		GDEDataManager.ResetToDefault(_key, Tile_IsoKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(Tile_IsoKey, out _Tile_Iso, _key);
	}

	public void Reset_StageEffect()
	{
		GDEDataManager.ResetToDefault(_key, StageEffectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(StageEffectKey, out _StageEffect, _key);
	}

	public void Reset_BattleMap()
	{
		GDEDataManager.ResetToDefault(_key, BattleMapKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BattleMapKey, out var value);
		_BattleMap = new GDEBattleMapsData(value);
		BattleMap.ResetAll();
	}

	public void Reset_FixedObject()
	{
		GDEDataManager.ResetToDefault(_key, FixedObjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(FixedObjectKey, out var value);
		_FixedObject = new GDEFieldObjectData(value);
		FixedObject.ResetAll();
	}

	public void Reset_FieldEnemy()
	{
		GDEDataManager.ResetToDefault(_key, FieldEnemyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(FieldEnemyKey, out FieldEnemy);
		FieldEnemy = GDEDataManager.GetCustomList(_key, FieldEnemyKey, FieldEnemy);
		FieldEnemy.ForEach(delegate(GDEEnemyQueueData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_EventObject_S()
	{
		GDEDataManager.ResetToDefault(_key, EventObject_SKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EventObject_SKey, out EventObject_S);
		EventObject_S = GDEDataManager.GetCustomList(_key, EventObject_SKey, EventObject_S);
		EventObject_S.ForEach(delegate(GDEFieldObjectData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_EventObject_L()
	{
		GDEDataManager.ResetToDefault(_key, EventObject_LKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EventObject_LKey, out EventObject_L);
		EventObject_L = GDEDataManager.GetCustomList(_key, EventObject_LKey, EventObject_L);
		EventObject_L.ForEach(delegate(GDEFieldObjectData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_EventEnemy()
	{
		GDEDataManager.ResetToDefault(_key, EventEnemyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(EventEnemyKey, out EventEnemy);
		EventEnemy = GDEDataManager.GetCustomList(_key, EventEnemyKey, EventEnemy);
		EventEnemy.ForEach(delegate(GDEEnemyQueueData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Bosses()
	{
		GDEDataManager.ResetToDefault(_key, BossesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(BossesKey, out Bosses);
		Bosses = GDEDataManager.GetCustomList(_key, BossesKey, Bosses);
		Bosses.ForEach(delegate(GDEEnemyQueueData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_RandomEventList()
	{
		GDEDataManager.ResetToDefault(_key, RandomEventListKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(RandomEventListKey, out RandomEventList);
		RandomEventList = GDEDataManager.GetCustomList(_key, RandomEventListKey, RandomEventList);
		RandomEventList.ForEach(delegate(GDERandomEventData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, FieldEnemyKey);
		GDEDataManager.ResetToDefault(_key, MapSizeKey);
		GDEDataManager.ResetToDefault(_key, BlockPerKey);
		GDEDataManager.ResetToDefault(_key, EventObject_SKey);
		GDEDataManager.ResetToDefault(_key, EventObject_LKey);
		GDEDataManager.ResetToDefault(_key, EventEnemyKey);
		GDEDataManager.ResetToDefault(_key, EnemyNumKey);
		GDEDataManager.ResetToDefault(_key, Event_SKey);
		GDEDataManager.ResetToDefault(_key, Event_LKey);
		GDEDataManager.ResetToDefault(_key, BossesKey);
		GDEDataManager.ResetToDefault(_key, BattleMapKey);
		GDEDataManager.ResetToDefault(_key, RareEvent_LKey);
		GDEDataManager.ResetToDefault(_key, RareEvent_SKey);
		GDEDataManager.ResetToDefault(_key, Tile_IsoKey);
		GDEDataManager.ResetToDefault(_key, StageEffectKey);
		GDEDataManager.ResetToDefault(_key, Event_EnemyNumKey);
		GDEDataManager.ResetToDefault(_key, RandomEventListKey);
		GDEDataManager.ResetToDefault(_key, CampKey);
		GDEDataManager.ResetToDefault(_key, DefultFogTurnKey);
		GDEDataManager.ResetToDefault(_key, Cursed_NomalEnemyKey);
		GDEDataManager.ResetToDefault(_key, Cursed_EventEnemyKey);
		GDEDataManager.ResetToDefault(_key, FixedObjectKey);
		GDEDataManager.ResetToDefault(_key, StrongEnemyNumKey);
		GDEDataManager.ResetToDefault(_key, BattleSoulStoneNumKey);
		GDEDataManager.ResetToDefault(_key, BattleBossSouleStoneNumKey);
		GDEDataManager.ResetToDefault(_key, StoryMapKey);
		Reset_BattleMap();
		Reset_FixedObject();
		Reset_FieldEnemy();
		Reset_EventObject_S();
		Reset_EventObject_L();
		Reset_EventEnemy();
		Reset_Bosses();
		Reset_RandomEventList();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
