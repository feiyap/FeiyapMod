using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDESkillData : IGDEData
{
	private static string SchemaName = "Skill";

	private static string NODODKey = "NODOD";

	private bool _NODOD;

	private static string NotCountKey = "NotCount";

	private bool _NotCount;

	private static string ViewBuffKey = "ViewBuff";

	private bool _ViewBuff;

	private static string NotChuckKey = "NotChuck";

	private bool _NotChuck;

	private static string HealSkillKey = "HealSkill";

	private bool _HealSkill;

	private static string DisposableKey = "Disposable";

	private bool _Disposable;

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string NoDropKey = "NoDrop";

	private bool _NoDrop;

	private static string IgnoreTauntKey = "IgnoreTaunt";

	private bool _IgnoreTaunt;

	private static string ExceptKey = "Except";

	private bool _Except;

	private static string NoBasicSkillKey = "NoBasicSkill";

	private bool _NoBasicSkill;

	private static string BasicKey = "Basic";

	private bool _Basic;

	private static string TrackKey = "Track";

	private bool _Track;

	private static string RareKey = "Rare";

	private bool _Rare;

	private static string EnemyPreviewKey = "EnemyPreview";

	private bool _EnemyPreview;

	private static string UnknownTargetKey = "UnknownTarget";

	private bool _UnknownTarget;

	private static string FatalKey = "Fatal";

	private bool _Fatal;

	private static string SpecialUnlockKey = "SpecialUnlock";

	private bool _SpecialUnlock;

	private static string VFXKey = "VFX";

	private bool _VFX;

	private static string UseApKey = "UseAp";

	private int _UseAp;

	private static string AutoDeleteKey = "AutoDelete";

	private int _AutoDelete;

	private static string CountingKey = "Counting";

	private int _Counting;

	private static string EnemySkillSpeedKey = "EnemySkillSpeed";

	private int _EnemySkillSpeed;

	private static string NameKey = "Name";

	private string _Name;

	private static string KeyIDKey = "KeyID";

	private string _KeyID;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string UserKey = "User";

	private string _User;

	private static string LucyPartyDrawKey = "LucyPartyDraw";

	private string _LucyPartyDraw;

	private static string PlusSkillViewKey = "PlusSkillView";

	private string _PlusSkillView;

	private static string ParticleKey = "Particle";

	private GameObject _Particle;

	public string Particle_Path;

	private static string Image_2Key = "Image_2";

	private Sprite _Image_2;

	public string Image_2_Path;

	private static string Image_1Key = "Image_1";

	private Sprite _Image_1;

	public string Image_1_Path;

	private static string Image_0Key = "Image_0";

	private Sprite _Image_0;

	public string Image_0_Path;

	private static string TargetKey = "Target";

	private GDEs_targettypeData _Target;

	private static string Effect_TargetKey = "Effect_Target";

	private GDESkillEffectData _Effect_Target;

	private static string Effect_SelfKey = "Effect_Self";

	private GDESkillEffectData _Effect_Self;

	private static string CategoryKey = "Category";

	private GDESkillCategoryData _Category;

	private static string SkillExtendedKey = "SkillExtended";

	public List<string> SkillExtended;

	private static string SubParticleKey = "SubParticle";

	public List<string> SubParticle_Path = new List<string>();

	private List<GameObject> _SubParticle;

	private static string SKillExtendedItemKey = "SKillExtendedItem";

	public List<GDESkillExtendedData> SKillExtendedItem;

	private static string PlusViewBuffListKey = "PlusViewBuffList";

	public List<GDEBuffData> PlusViewBuffList;

	private static string PlusKeyWordsKey = "PlusKeyWords";

	public List<GDESkillKeywordData> PlusKeyWords;

	public bool NODOD
	{
		get
		{
			return _NODOD;
		}
		set
		{
			if (_NODOD != value)
			{
				_NODOD = value;
				GDEDataManager.SetBool(_key, NODODKey, _NODOD);
			}
		}
	}

	public bool NotCount
	{
		get
		{
			return _NotCount;
		}
		set
		{
			if (_NotCount != value)
			{
				_NotCount = value;
				GDEDataManager.SetBool(_key, NotCountKey, _NotCount);
			}
		}
	}

	public bool ViewBuff
	{
		get
		{
			return _ViewBuff;
		}
		set
		{
			if (_ViewBuff != value)
			{
				_ViewBuff = value;
				GDEDataManager.SetBool(_key, ViewBuffKey, _ViewBuff);
			}
		}
	}

	public bool NotChuck
	{
		get
		{
			return _NotChuck;
		}
		set
		{
			if (_NotChuck != value)
			{
				_NotChuck = value;
				GDEDataManager.SetBool(_key, NotChuckKey, _NotChuck);
			}
		}
	}

	public bool HealSkill
	{
		get
		{
			return _HealSkill;
		}
		set
		{
			if (_HealSkill != value)
			{
				_HealSkill = value;
				GDEDataManager.SetBool(_key, HealSkillKey, _HealSkill);
			}
		}
	}

	public bool Disposable
	{
		get
		{
			return _Disposable;
		}
		set
		{
			if (_Disposable != value)
			{
				_Disposable = value;
				GDEDataManager.SetBool(_key, DisposableKey, _Disposable);
			}
		}
	}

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

	public bool NoDrop
	{
		get
		{
			return _NoDrop;
		}
		set
		{
			if (_NoDrop != value)
			{
				_NoDrop = value;
				GDEDataManager.SetBool(_key, NoDropKey, _NoDrop);
			}
		}
	}

	public bool IgnoreTaunt
	{
		get
		{
			return _IgnoreTaunt;
		}
		set
		{
			if (_IgnoreTaunt != value)
			{
				_IgnoreTaunt = value;
				GDEDataManager.SetBool(_key, IgnoreTauntKey, _IgnoreTaunt);
			}
		}
	}

	public bool Except
	{
		get
		{
			return _Except;
		}
		set
		{
			if (_Except != value)
			{
				_Except = value;
				GDEDataManager.SetBool(_key, ExceptKey, _Except);
			}
		}
	}

	public bool NoBasicSkill
	{
		get
		{
			return _NoBasicSkill;
		}
		set
		{
			if (_NoBasicSkill != value)
			{
				_NoBasicSkill = value;
				GDEDataManager.SetBool(_key, NoBasicSkillKey, _NoBasicSkill);
			}
		}
	}

	public bool Basic
	{
		get
		{
			return _Basic;
		}
		set
		{
			if (_Basic != value)
			{
				_Basic = value;
				GDEDataManager.SetBool(_key, BasicKey, _Basic);
			}
		}
	}

	public bool Track
	{
		get
		{
			return _Track;
		}
		set
		{
			if (_Track != value)
			{
				_Track = value;
				GDEDataManager.SetBool(_key, TrackKey, _Track);
			}
		}
	}

	public bool Rare
	{
		get
		{
			return _Rare;
		}
		set
		{
			if (_Rare != value)
			{
				_Rare = value;
				GDEDataManager.SetBool(_key, RareKey, _Rare);
			}
		}
	}

	public bool EnemyPreview
	{
		get
		{
			return _EnemyPreview;
		}
		set
		{
			if (_EnemyPreview != value)
			{
				_EnemyPreview = value;
				GDEDataManager.SetBool(_key, EnemyPreviewKey, _EnemyPreview);
			}
		}
	}

	public bool UnknownTarget
	{
		get
		{
			return _UnknownTarget;
		}
		set
		{
			if (_UnknownTarget != value)
			{
				_UnknownTarget = value;
				GDEDataManager.SetBool(_key, UnknownTargetKey, _UnknownTarget);
			}
		}
	}

	public bool Fatal
	{
		get
		{
			return _Fatal;
		}
		set
		{
			if (_Fatal != value)
			{
				_Fatal = value;
				GDEDataManager.SetBool(_key, FatalKey, _Fatal);
			}
		}
	}

	public bool SpecialUnlock
	{
		get
		{
			return _SpecialUnlock;
		}
		set
		{
			if (_SpecialUnlock != value)
			{
				_SpecialUnlock = value;
				GDEDataManager.SetBool(_key, SpecialUnlockKey, _SpecialUnlock);
			}
		}
	}

	public bool VFX
	{
		get
		{
			return _VFX;
		}
		set
		{
			if (_VFX != value)
			{
				_VFX = value;
				GDEDataManager.SetBool(_key, VFXKey, _VFX);
			}
		}
	}

	public int UseAp
	{
		get
		{
			return _UseAp;
		}
		set
		{
			if (_UseAp != value)
			{
				_UseAp = value;
				GDEDataManager.SetInt(_key, UseApKey, _UseAp);
			}
		}
	}

	public int AutoDelete
	{
		get
		{
			return _AutoDelete;
		}
		set
		{
			if (_AutoDelete != value)
			{
				_AutoDelete = value;
				GDEDataManager.SetInt(_key, AutoDeleteKey, _AutoDelete);
			}
		}
	}

	public int Counting
	{
		get
		{
			return _Counting;
		}
		set
		{
			if (_Counting != value)
			{
				_Counting = value;
				GDEDataManager.SetInt(_key, CountingKey, _Counting);
			}
		}
	}

	public int EnemySkillSpeed
	{
		get
		{
			return _EnemySkillSpeed;
		}
		set
		{
			if (_EnemySkillSpeed != value)
			{
				_EnemySkillSpeed = value;
				GDEDataManager.SetInt(_key, EnemySkillSpeedKey, _EnemySkillSpeed);
			}
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				_Name = value;
				GDEDataManager.SetString(_key, NameKey, _Name);
			}
		}
	}

	public string KeyID
	{
		get
		{
			return _KeyID;
		}
		set
		{
			if (_KeyID != value)
			{
				_KeyID = value;
				GDEDataManager.SetString(_key, KeyIDKey, _KeyID);
			}
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			if (_Description != value)
			{
				_Description = value;
				GDEDataManager.SetString(_key, DescriptionKey, _Description);
			}
		}
	}

	public string User
	{
		get
		{
			return _User;
		}
		set
		{
			if (_User != value)
			{
				_User = value;
				GDEDataManager.SetString(_key, UserKey, _User);
			}
		}
	}

	public string LucyPartyDraw
	{
		get
		{
			return _LucyPartyDraw;
		}
		set
		{
			if (_LucyPartyDraw != value)
			{
				_LucyPartyDraw = value;
				GDEDataManager.SetString(_key, LucyPartyDrawKey, _LucyPartyDraw);
			}
		}
	}

	public string PlusSkillView
	{
		get
		{
			return _PlusSkillView;
		}
		set
		{
			if (_PlusSkillView != value)
			{
				_PlusSkillView = value;
				GDEDataManager.SetString(_key, PlusSkillViewKey, _PlusSkillView);
			}
		}
	}

	private GameObject Particle
	{
		get
		{
			return null;
		}
		set
		{
			if (_Particle != value)
			{
				_Particle = value;
			}
		}
	}

	private Sprite Image_2
	{
		get
		{
			return null;
		}
		set
		{
			if (_Image_2 != value)
			{
				_Image_2 = value;
			}
		}
	}

	private Sprite Image_1
	{
		get
		{
			return null;
		}
		set
		{
			if (_Image_1 != value)
			{
				_Image_1 = value;
			}
		}
	}

	private Sprite Image_0
	{
		get
		{
			return null;
		}
		set
		{
			if (_Image_0 != value)
			{
				_Image_0 = value;
			}
		}
	}

	public GDEs_targettypeData Target
	{
		get
		{
			return _Target;
		}
		set
		{
			if (_Target != value)
			{
				_Target = value;
				GDEDataManager.SetCustom(_key, TargetKey, _Target);
			}
		}
	}

	public GDESkillEffectData Effect_Target
	{
		get
		{
			return _Effect_Target;
		}
		set
		{
			if (_Effect_Target != value)
			{
				_Effect_Target = value;
				GDEDataManager.SetCustom(_key, Effect_TargetKey, _Effect_Target);
			}
		}
	}

	public GDESkillEffectData Effect_Self
	{
		get
		{
			return _Effect_Self;
		}
		set
		{
			if (_Effect_Self != value)
			{
				_Effect_Self = value;
				GDEDataManager.SetCustom(_key, Effect_SelfKey, _Effect_Self);
			}
		}
	}

	public GDESkillCategoryData Category
	{
		get
		{
			return _Category;
		}
		set
		{
			if (_Category != value)
			{
				_Category = value;
				GDEDataManager.SetCustom(_key, CategoryKey, _Category);
			}
		}
	}

	private List<GameObject> SubParticle
	{
		get
		{
			return null;
		}
		set
		{
			if (_SubParticle != value)
			{
				_SubParticle = value;
			}
		}
	}

	public void Set_SkillExtended()
	{
		GDEDataManager.SetStringList(_key, SkillExtendedKey, SkillExtended);
	}

	public void Set_SKillExtendedItem()
	{
		GDEDataManager.SetCustomList(_key, SKillExtendedItemKey, SKillExtendedItem);
	}

	public void Set_PlusViewBuffList()
	{
		GDEDataManager.SetCustomList(_key, PlusViewBuffListKey, PlusViewBuffList);
	}

	public void Set_PlusKeyWords()
	{
		GDEDataManager.SetCustomList(_key, PlusKeyWordsKey, PlusKeyWords);
	}

	public GDESkillData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Skill");
		dictionary.Merge(true, NODOD.ToGDEDict(NODODKey));
		dictionary.Merge(true, NotCount.ToGDEDict(NotCountKey));
		dictionary.Merge(true, ViewBuff.ToGDEDict(ViewBuffKey));
		dictionary.Merge(true, NotChuck.ToGDEDict(NotChuckKey));
		dictionary.Merge(true, HealSkill.ToGDEDict(HealSkillKey));
		dictionary.Merge(true, Disposable.ToGDEDict(DisposableKey));
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, NoDrop.ToGDEDict(NoDropKey));
		dictionary.Merge(true, IgnoreTaunt.ToGDEDict(IgnoreTauntKey));
		dictionary.Merge(true, Except.ToGDEDict(ExceptKey));
		dictionary.Merge(true, NoBasicSkill.ToGDEDict(NoBasicSkillKey));
		dictionary.Merge(true, Basic.ToGDEDict(BasicKey));
		dictionary.Merge(true, Track.ToGDEDict(TrackKey));
		dictionary.Merge(true, Rare.ToGDEDict(RareKey));
		dictionary.Merge(true, EnemyPreview.ToGDEDict(EnemyPreviewKey));
		dictionary.Merge(true, UnknownTarget.ToGDEDict(UnknownTargetKey));
		dictionary.Merge(true, Fatal.ToGDEDict(FatalKey));
		dictionary.Merge(true, SpecialUnlock.ToGDEDict(SpecialUnlockKey));
		dictionary.Merge(true, VFX.ToGDEDict(VFXKey));
		dictionary.Merge(true, UseAp.ToGDEDict(UseApKey));
		dictionary.Merge(true, AutoDelete.ToGDEDict(AutoDeleteKey));
		dictionary.Merge(true, Counting.ToGDEDict(CountingKey));
		dictionary.Merge(true, EnemySkillSpeed.ToGDEDict(EnemySkillSpeedKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, KeyID.ToGDEDict(KeyIDKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, User.ToGDEDict(UserKey));
		dictionary.Merge(true, LucyPartyDraw.ToGDEDict(LucyPartyDrawKey));
		dictionary.Merge(true, PlusSkillView.ToGDEDict(PlusSkillViewKey));
		dictionary.Merge(true, SkillExtended.ToGDEDict(SkillExtendedKey));
		dictionary.Merge(true, Target.ToGDEDict(TargetKey));
		dictionary.Merge(true, Effect_Target.ToGDEDict(Effect_TargetKey));
		dictionary.Merge(true, Effect_Self.ToGDEDict(Effect_SelfKey));
		dictionary.Merge(true, Category.ToGDEDict(CategoryKey));
		dictionary.Merge(true, SKillExtendedItem.ToGDEDict(SKillExtendedItemKey));
		dictionary.Merge(true, PlusViewBuffList.ToGDEDict(PlusViewBuffListKey));
		dictionary.Merge(true, PlusKeyWords.ToGDEDict(PlusKeyWordsKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Target, rebuildKeyList);
		Target.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Effect_Target, rebuildKeyList);
		Effect_Target.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Effect_Self, rebuildKeyList);
		Effect_Self.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(Category, rebuildKeyList);
		Category.UpdateCustomItems(rebuildKeyList);
		if (SKillExtendedItem != null)
		{
			for (int i = 0; i < SKillExtendedItem.Count; i++)
			{
				GDEDataManager.UpdateItem(SKillExtendedItem[i], rebuildKeyList);
				SKillExtendedItem[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (PlusViewBuffList != null)
		{
			for (int j = 0; j < PlusViewBuffList.Count; j++)
			{
				GDEDataManager.UpdateItem(PlusViewBuffList[j], rebuildKeyList);
				PlusViewBuffList[j].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (PlusKeyWords != null)
		{
			for (int k = 0; k < PlusKeyWords.Count; k++)
			{
				GDEDataManager.UpdateItem(PlusKeyWords[k], rebuildKeyList);
				PlusKeyWords[k].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(NODODKey, out _NODOD, _key);
		dict.TryGetBool(NotCountKey, out _NotCount, _key);
		dict.TryGetBool(ViewBuffKey, out _ViewBuff, _key);
		dict.TryGetBool(NotChuckKey, out _NotChuck, _key);
		dict.TryGetBool(HealSkillKey, out _HealSkill, _key);
		dict.TryGetBool(DisposableKey, out _Disposable, _key);
		dict.TryGetBool(LockKey, out _Lock, _key);
		dict.TryGetBool(NoDropKey, out _NoDrop, _key);
		dict.TryGetBool(IgnoreTauntKey, out _IgnoreTaunt, _key);
		dict.TryGetBool(ExceptKey, out _Except, _key);
		dict.TryGetBool(NoBasicSkillKey, out _NoBasicSkill, _key);
		dict.TryGetBool(BasicKey, out _Basic, _key);
		dict.TryGetBool(TrackKey, out _Track, _key);
		dict.TryGetBool(RareKey, out _Rare, _key);
		dict.TryGetBool(EnemyPreviewKey, out _EnemyPreview, _key);
		dict.TryGetBool(UnknownTargetKey, out _UnknownTarget, _key);
		dict.TryGetBool(FatalKey, out _Fatal, _key);
		dict.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
		dict.TryGetBool(VFXKey, out _VFX, _key);
		dict.TryGetInt(UseApKey, out _UseAp, _key);
		dict.TryGetInt(AutoDeleteKey, out _AutoDelete, _key);
		dict.TryGetInt(CountingKey, out _Counting, _key);
		dict.TryGetInt(EnemySkillSpeedKey, out _EnemySkillSpeed, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(KeyIDKey, out _KeyID, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(UserKey, out _User, _key);
		dict.TryGetString(LucyPartyDrawKey, out _LucyPartyDraw, _key);
		dict.TryGetString(PlusSkillViewKey, out _PlusSkillView, _key);
		dict.TryGetString(ParticleKey, out Particle_Path);
		dict.TryGetString(Image_2Key, out Image_2_Path);
		dict.TryGetString(Image_1Key, out Image_1_Path);
		dict.TryGetString(Image_0Key, out Image_0_Path);
		dict.TryGetString(TargetKey, out var value);
		_Target = new GDEs_targettypeData(value);
		dict.TryGetString(Effect_TargetKey, out value);
		_Effect_Target = new GDESkillEffectData(value);
		dict.TryGetString(Effect_SelfKey, out value);
		_Effect_Self = new GDESkillEffectData(value);
		dict.TryGetString(CategoryKey, out value);
		_Category = new GDESkillCategoryData(value);
		dict.TryGetStringList(SkillExtendedKey, out SkillExtended);
		dict.TryGetStringList(SubParticleKey, out SubParticle_Path);
		dict.TryGetCustomList(SKillExtendedItemKey, out SKillExtendedItem);
		dict.TryGetCustomList(PlusViewBuffListKey, out PlusViewBuffList);
		dict.TryGetCustomList(PlusKeyWordsKey, out PlusKeyWords);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_NODOD = GDEDataManager.GetBool(_key, NODODKey, _NODOD);
		_NotCount = GDEDataManager.GetBool(_key, NotCountKey, _NotCount);
		_ViewBuff = GDEDataManager.GetBool(_key, ViewBuffKey, _ViewBuff);
		_NotChuck = GDEDataManager.GetBool(_key, NotChuckKey, _NotChuck);
		_HealSkill = GDEDataManager.GetBool(_key, HealSkillKey, _HealSkill);
		_Disposable = GDEDataManager.GetBool(_key, DisposableKey, _Disposable);
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_NoDrop = GDEDataManager.GetBool(_key, NoDropKey, _NoDrop);
		_IgnoreTaunt = GDEDataManager.GetBool(_key, IgnoreTauntKey, _IgnoreTaunt);
		_Except = GDEDataManager.GetBool(_key, ExceptKey, _Except);
		_NoBasicSkill = GDEDataManager.GetBool(_key, NoBasicSkillKey, _NoBasicSkill);
		_Basic = GDEDataManager.GetBool(_key, BasicKey, _Basic);
		_Track = GDEDataManager.GetBool(_key, TrackKey, _Track);
		_Rare = GDEDataManager.GetBool(_key, RareKey, _Rare);
		_EnemyPreview = GDEDataManager.GetBool(_key, EnemyPreviewKey, _EnemyPreview);
		_UnknownTarget = GDEDataManager.GetBool(_key, UnknownTargetKey, _UnknownTarget);
		_Fatal = GDEDataManager.GetBool(_key, FatalKey, _Fatal);
		_SpecialUnlock = GDEDataManager.GetBool(_key, SpecialUnlockKey, _SpecialUnlock);
		_VFX = GDEDataManager.GetBool(_key, VFXKey, _VFX);
		_UseAp = GDEDataManager.GetInt(_key, UseApKey, _UseAp);
		_AutoDelete = GDEDataManager.GetInt(_key, AutoDeleteKey, _AutoDelete);
		_Counting = GDEDataManager.GetInt(_key, CountingKey, _Counting);
		_EnemySkillSpeed = GDEDataManager.GetInt(_key, EnemySkillSpeedKey, _EnemySkillSpeed);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_KeyID = GDEDataManager.GetString(_key, KeyIDKey, _KeyID);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_User = GDEDataManager.GetString(_key, UserKey, _User);
		_LucyPartyDraw = GDEDataManager.GetString(_key, LucyPartyDrawKey, _LucyPartyDraw);
		_PlusSkillView = GDEDataManager.GetString(_key, PlusSkillViewKey, _PlusSkillView);
		Particle_Path = ModInfo.GetGameObjectPath(_key, ParticleKey, Particle_Path);
		Image_2_Path = ModInfo.GetSpritePath(_key, Image_2Key, Image_2_Path);
		Image_1_Path = ModInfo.GetSpritePath(_key, Image_1Key, Image_1_Path);
		Image_0_Path = ModInfo.GetSpritePath(_key, Image_0Key, Image_0_Path);
		_Target = GDEDataManager.GetCustom(_key, TargetKey, _Target);
		_Effect_Target = GDEDataManager.GetCustom(_key, Effect_TargetKey, _Effect_Target);
		_Effect_Self = GDEDataManager.GetCustom(_key, Effect_SelfKey, _Effect_Self);
		_Category = GDEDataManager.GetCustom(_key, CategoryKey, _Category);
		SkillExtended = GDEDataManager.GetStringList(_key, SkillExtendedKey, SkillExtended);
		SubParticle_Path = ModInfo.GetGameObjectListPath(_key, SubParticleKey, SubParticle_Path);
		SKillExtendedItem = GDEDataManager.GetCustomList(_key, SKillExtendedItemKey, SKillExtendedItem);
		PlusViewBuffList = GDEDataManager.GetCustomList(_key, PlusViewBuffListKey, PlusViewBuffList);
		PlusKeyWords = GDEDataManager.GetCustomList(_key, PlusKeyWordsKey, PlusKeyWords);
	}

	public GDESkillData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDESkillData obj = new GDESkillData(key)
		{
			NODOD = NODOD,
			NotCount = NotCount,
			ViewBuff = ViewBuff,
			NotChuck = NotChuck,
			HealSkill = HealSkill,
			Disposable = Disposable,
			Lock = Lock,
			NoDrop = NoDrop,
			IgnoreTaunt = IgnoreTaunt,
			Except = Except,
			NoBasicSkill = NoBasicSkill,
			Basic = Basic,
			Track = Track,
			Rare = Rare,
			EnemyPreview = EnemyPreview,
			UnknownTarget = UnknownTarget,
			Fatal = Fatal,
			SpecialUnlock = SpecialUnlock,
			VFX = VFX,
			UseAp = UseAp,
			AutoDelete = AutoDelete,
			Counting = Counting,
			EnemySkillSpeed = EnemySkillSpeed,
			Name = Name,
			KeyID = KeyID,
			Description = Description,
			User = User,
			LucyPartyDraw = LucyPartyDraw,
			PlusSkillView = PlusSkillView
		};
		GDEDataManager.Get(_key, out var _);
		obj.Particle_Path = Particle_Path;
		obj.Image_2_Path = Image_2_Path;
		obj.Image_1_Path = Image_1_Path;
		obj.Image_0_Path = Image_0_Path;
		obj.Target = Target;
		obj.Effect_Target = Effect_Target;
		obj.Effect_Self = Effect_Self;
		obj.Category = Category;
		obj.SkillExtended = new List<string>(SkillExtended);
		obj.Set_SkillExtended();
		obj.SubParticle_Path = SubParticle_Path;
		obj.SKillExtendedItem = new List<GDESkillExtendedData>(SKillExtendedItem);
		obj.Set_SKillExtendedItem();
		obj.PlusViewBuffList = new List<GDEBuffData>(PlusViewBuffList);
		obj.Set_PlusViewBuffList();
		obj.PlusKeyWords = new List<GDESkillKeywordData>(PlusKeyWords);
		obj.Set_PlusKeyWords();
		return obj;
	}

	public GDESkillData DeepClone()
	{
		GDESkillData gDESkillData = ShallowClone();
		gDESkillData.Target = Target.DeepClone();
		gDESkillData.Effect_Target = Effect_Target.DeepClone();
		gDESkillData.Effect_Self = Effect_Self.DeepClone();
		gDESkillData.Category = Category.DeepClone();
		gDESkillData.SKillExtendedItem = new List<GDESkillExtendedData>();
		if (SKillExtendedItem != null)
		{
			foreach (GDESkillExtendedData item in SKillExtendedItem)
			{
				gDESkillData.SKillExtendedItem.Add(item.DeepClone());
			}
		}
		gDESkillData.Set_SKillExtendedItem();
		gDESkillData.PlusViewBuffList = new List<GDEBuffData>();
		if (PlusViewBuffList != null)
		{
			foreach (GDEBuffData plusViewBuff in PlusViewBuffList)
			{
				gDESkillData.PlusViewBuffList.Add(plusViewBuff.DeepClone());
			}
		}
		gDESkillData.Set_PlusViewBuffList();
		gDESkillData.PlusKeyWords = new List<GDESkillKeywordData>();
		if (PlusKeyWords != null)
		{
			foreach (GDESkillKeywordData plusKeyWord in PlusKeyWords)
			{
				gDESkillData.PlusKeyWords.Add(plusKeyWord.DeepClone());
			}
		}
		gDESkillData.Set_PlusKeyWords();
		return gDESkillData;
	}

	public void Reset_NODOD()
	{
		GDEDataManager.ResetToDefault(_key, NODODKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NODODKey, out _NODOD, _key);
	}

	public void Reset_NotCount()
	{
		GDEDataManager.ResetToDefault(_key, NotCountKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NotCountKey, out _NotCount, _key);
	}

	public void Reset_ViewBuff()
	{
		GDEDataManager.ResetToDefault(_key, ViewBuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ViewBuffKey, out _ViewBuff, _key);
	}

	public void Reset_NotChuck()
	{
		GDEDataManager.ResetToDefault(_key, NotChuckKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NotChuckKey, out _NotChuck, _key);
	}

	public void Reset_HealSkill()
	{
		GDEDataManager.ResetToDefault(_key, HealSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(HealSkillKey, out _HealSkill, _key);
	}

	public void Reset_Disposable()
	{
		GDEDataManager.ResetToDefault(_key, DisposableKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DisposableKey, out _Disposable, _key);
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_NoDrop()
	{
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NoDropKey, out _NoDrop, _key);
	}

	public void Reset_IgnoreTaunt()
	{
		GDEDataManager.ResetToDefault(_key, IgnoreTauntKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(IgnoreTauntKey, out _IgnoreTaunt, _key);
	}

	public void Reset_Except()
	{
		GDEDataManager.ResetToDefault(_key, ExceptKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(ExceptKey, out _Except, _key);
	}

	public void Reset_NoBasicSkill()
	{
		GDEDataManager.ResetToDefault(_key, NoBasicSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NoBasicSkillKey, out _NoBasicSkill, _key);
	}

	public void Reset_Basic()
	{
		GDEDataManager.ResetToDefault(_key, BasicKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(BasicKey, out _Basic, _key);
	}

	public void Reset_Track()
	{
		GDEDataManager.ResetToDefault(_key, TrackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(TrackKey, out _Track, _key);
	}

	public void Reset_Rare()
	{
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(RareKey, out _Rare, _key);
	}

	public void Reset_EnemyPreview()
	{
		GDEDataManager.ResetToDefault(_key, EnemyPreviewKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(EnemyPreviewKey, out _EnemyPreview, _key);
	}

	public void Reset_UnknownTarget()
	{
		GDEDataManager.ResetToDefault(_key, UnknownTargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(UnknownTargetKey, out _UnknownTarget, _key);
	}

	public void Reset_Fatal()
	{
		GDEDataManager.ResetToDefault(_key, FatalKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(FatalKey, out _Fatal, _key);
	}

	public void Reset_SpecialUnlock()
	{
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(SpecialUnlockKey, out _SpecialUnlock, _key);
	}

	public void Reset_VFX()
	{
		GDEDataManager.ResetToDefault(_key, VFXKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(VFXKey, out _VFX, _key);
	}

	public void Reset_UseAp()
	{
		GDEDataManager.ResetToDefault(_key, UseApKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(UseApKey, out _UseAp, _key);
	}

	public void Reset_AutoDelete()
	{
		GDEDataManager.ResetToDefault(_key, AutoDeleteKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(AutoDeleteKey, out _AutoDelete, _key);
	}

	public void Reset_Counting()
	{
		GDEDataManager.ResetToDefault(_key, CountingKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(CountingKey, out _Counting, _key);
	}

	public void Reset_EnemySkillSpeed()
	{
		GDEDataManager.ResetToDefault(_key, EnemySkillSpeedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(EnemySkillSpeedKey, out _EnemySkillSpeed, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_KeyID()
	{
		GDEDataManager.ResetToDefault(_key, KeyIDKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(KeyIDKey, out _KeyID, _key);
	}

	public void Reset_Description()
	{
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescriptionKey, out _Description, _key);
	}

	public void Reset_User()
	{
		GDEDataManager.ResetToDefault(_key, UserKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(UserKey, out _User, _key);
	}

	public void Reset_LucyPartyDraw()
	{
		GDEDataManager.ResetToDefault(_key, LucyPartyDrawKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(LucyPartyDrawKey, out _LucyPartyDraw, _key);
	}

	public void Reset_PlusSkillView()
	{
		GDEDataManager.ResetToDefault(_key, PlusSkillViewKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(PlusSkillViewKey, out _PlusSkillView, _key);
	}

	public void Reset_Particle()
	{
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(ParticleKey, out _Particle, _key);
	}

	public void Reset_Image_2()
	{
		GDEDataManager.ResetToDefault(_key, Image_2Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Image_2Key, out _Image_2, _key);
	}

	public void Reset_Image_1()
	{
		GDEDataManager.ResetToDefault(_key, Image_1Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Image_1Key, out _Image_1, _key);
	}

	public void Reset_Image_0()
	{
		GDEDataManager.ResetToDefault(_key, Image_0Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Image_0Key, out _Image_0, _key);
	}

	public void Reset_SkillExtended()
	{
		GDEDataManager.ResetToDefault(_key, SkillExtendedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(SkillExtendedKey, out SkillExtended, _key);
	}

	public void Reset_SubParticle()
	{
		GDEDataManager.ResetToDefault(_key, SubParticleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObjectList(SubParticleKey, out _SubParticle, _key);
	}

	public void Reset_Target()
	{
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(TargetKey, out var value);
		_Target = new GDEs_targettypeData(value);
		Target.ResetAll();
	}

	public void Reset_Effect_Target()
	{
		GDEDataManager.ResetToDefault(_key, Effect_TargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Effect_TargetKey, out var value);
		_Effect_Target = new GDESkillEffectData(value);
		Effect_Target.ResetAll();
	}

	public void Reset_Effect_Self()
	{
		GDEDataManager.ResetToDefault(_key, Effect_SelfKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Effect_SelfKey, out var value);
		_Effect_Self = new GDESkillEffectData(value);
		Effect_Self.ResetAll();
	}

	public void Reset_Category()
	{
		GDEDataManager.ResetToDefault(_key, CategoryKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CategoryKey, out var value);
		_Category = new GDESkillCategoryData(value);
		Category.ResetAll();
	}

	public void Reset_SKillExtendedItem()
	{
		GDEDataManager.ResetToDefault(_key, SKillExtendedItemKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(SKillExtendedItemKey, out SKillExtendedItem);
		SKillExtendedItem = GDEDataManager.GetCustomList(_key, SKillExtendedItemKey, SKillExtendedItem);
		SKillExtendedItem.ForEach(delegate(GDESkillExtendedData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_PlusViewBuffList()
	{
		GDEDataManager.ResetToDefault(_key, PlusViewBuffListKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PlusViewBuffListKey, out PlusViewBuffList);
		PlusViewBuffList = GDEDataManager.GetCustomList(_key, PlusViewBuffListKey, PlusViewBuffList);
		PlusViewBuffList.ForEach(delegate(GDEBuffData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_PlusKeyWords()
	{
		GDEDataManager.ResetToDefault(_key, PlusKeyWordsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PlusKeyWordsKey, out PlusKeyWords);
		PlusKeyWords = GDEDataManager.GetCustomList(_key, PlusKeyWordsKey, PlusKeyWords);
		PlusKeyWords.ForEach(delegate(GDESkillKeywordData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, UseApKey);
		GDEDataManager.ResetToDefault(_key, TargetKey);
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.ResetToDefault(_key, Effect_TargetKey);
		GDEDataManager.ResetToDefault(_key, Effect_SelfKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, KeyIDKey);
		GDEDataManager.ResetToDefault(_key, CategoryKey);
		GDEDataManager.ResetToDefault(_key, NODODKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, SkillExtendedKey);
		GDEDataManager.ResetToDefault(_key, AutoDeleteKey);
		GDEDataManager.ResetToDefault(_key, NotCountKey);
		GDEDataManager.ResetToDefault(_key, ViewBuffKey);
		GDEDataManager.ResetToDefault(_key, SKillExtendedItemKey);
		GDEDataManager.ResetToDefault(_key, NotChuckKey);
		GDEDataManager.ResetToDefault(_key, HealSkillKey);
		GDEDataManager.ResetToDefault(_key, DisposableKey);
		GDEDataManager.ResetToDefault(_key, UserKey);
		GDEDataManager.ResetToDefault(_key, PlusViewBuffListKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, NoDropKey);
		GDEDataManager.ResetToDefault(_key, IgnoreTauntKey);
		GDEDataManager.ResetToDefault(_key, Image_2Key);
		GDEDataManager.ResetToDefault(_key, Image_1Key);
		GDEDataManager.ResetToDefault(_key, Image_0Key);
		GDEDataManager.ResetToDefault(_key, ExceptKey);
		GDEDataManager.ResetToDefault(_key, NoBasicSkillKey);
		GDEDataManager.ResetToDefault(_key, BasicKey);
		GDEDataManager.ResetToDefault(_key, PlusKeyWordsKey);
		GDEDataManager.ResetToDefault(_key, CountingKey);
		GDEDataManager.ResetToDefault(_key, TrackKey);
		GDEDataManager.ResetToDefault(_key, RareKey);
		GDEDataManager.ResetToDefault(_key, LucyPartyDrawKey);
		GDEDataManager.ResetToDefault(_key, EnemyPreviewKey);
		GDEDataManager.ResetToDefault(_key, PlusSkillViewKey);
		GDEDataManager.ResetToDefault(_key, EnemySkillSpeedKey);
		GDEDataManager.ResetToDefault(_key, UnknownTargetKey);
		GDEDataManager.ResetToDefault(_key, FatalKey);
		GDEDataManager.ResetToDefault(_key, SpecialUnlockKey);
		GDEDataManager.ResetToDefault(_key, SubParticleKey);
		GDEDataManager.ResetToDefault(_key, VFXKey);
		Reset_Target();
		Reset_Effect_Target();
		Reset_Effect_Self();
		Reset_Category();
		Reset_SKillExtendedItem();
		Reset_PlusViewBuffList();
		Reset_PlusKeyWords();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
