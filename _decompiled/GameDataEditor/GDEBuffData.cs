using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEBuffData : IGDEData
{
	private static string SchemaName = "Buff";

	private static string DebuffKey = "Debuff";

	private bool _Debuff;

	private static string HideKey = "Hide";

	private bool _Hide;

	private static string CantdisableKey = "Cantdisable";

	private bool _Cantdisable;

	private static string CautionKey = "Caution";

	private bool _Caution;

	private static string IsFieldBuffKey = "IsFieldBuff";

	private bool _IsFieldBuff;

	private static string UseSkillDebuffKey = "UseSkillDebuff";

	private bool _UseSkillDebuff;

	private static string TauntStatKey = "TauntStat";

	private bool _TauntStat;

	private static string MaxStackKey = "MaxStack";

	private int _MaxStack;

	private static string BarrierKey = "Barrier";

	private int _Barrier;

	private static string TagPerKey = "TagPer";

	private int _TagPer;

	private static string LifeTimeKey = "LifeTime";

	private float _LifeTime;

	private static string NameKey = "Name";

	private string _Name;

	private static string ClassNameKey = "ClassName";

	private string _ClassName;

	private static string DescriptionKey = "Description";

	private string _Description;

	private static string BuffSoundEffectKey = "BuffSoundEffect";

	private string _BuffSoundEffect;

	private static string AllyBuffEffectKey = "AllyBuffEffect";

	private GameObject _AllyBuffEffect;

	public string AllyBuffEffect_Path;

	private static string EnemyBuffEffectKey = "EnemyBuffEffect";

	private GameObject _EnemyBuffEffect;

	public string EnemyBuffEffect_Path;

	private static string IconKey = "Icon";

	private Sprite _Icon;

	public string Icon_Path;

	private static string TickKey = "Tick";

	private GDESkillEffectData _Tick;

	private static string BuffTagKey = "BuffTag";

	private GDEBuffTagData _BuffTag;

	public bool Debuff
	{
		get
		{
			return _Debuff;
		}
		set
		{
			if (_Debuff != value)
			{
				_Debuff = value;
				GDEDataManager.SetBool(_key, DebuffKey, _Debuff);
			}
		}
	}

	public bool Hide
	{
		get
		{
			return _Hide;
		}
		set
		{
			if (_Hide != value)
			{
				_Hide = value;
				GDEDataManager.SetBool(_key, HideKey, _Hide);
			}
		}
	}

	public bool Cantdisable
	{
		get
		{
			return _Cantdisable;
		}
		set
		{
			if (_Cantdisable != value)
			{
				_Cantdisable = value;
				GDEDataManager.SetBool(_key, CantdisableKey, _Cantdisable);
			}
		}
	}

	public bool Caution
	{
		get
		{
			return _Caution;
		}
		set
		{
			if (_Caution != value)
			{
				_Caution = value;
				GDEDataManager.SetBool(_key, CautionKey, _Caution);
			}
		}
	}

	public bool IsFieldBuff
	{
		get
		{
			return _IsFieldBuff;
		}
		set
		{
			if (_IsFieldBuff != value)
			{
				_IsFieldBuff = value;
				GDEDataManager.SetBool(_key, IsFieldBuffKey, _IsFieldBuff);
			}
		}
	}

	public bool UseSkillDebuff
	{
		get
		{
			return _UseSkillDebuff;
		}
		set
		{
			if (_UseSkillDebuff != value)
			{
				_UseSkillDebuff = value;
				GDEDataManager.SetBool(_key, UseSkillDebuffKey, _UseSkillDebuff);
			}
		}
	}

	public bool TauntStat
	{
		get
		{
			return _TauntStat;
		}
		set
		{
			if (_TauntStat != value)
			{
				_TauntStat = value;
				GDEDataManager.SetBool(_key, TauntStatKey, _TauntStat);
			}
		}
	}

	public int MaxStack
	{
		get
		{
			return _MaxStack;
		}
		set
		{
			if (_MaxStack != value)
			{
				_MaxStack = value;
				GDEDataManager.SetInt(_key, MaxStackKey, _MaxStack);
			}
		}
	}

	public int Barrier
	{
		get
		{
			return _Barrier;
		}
		set
		{
			if (_Barrier != value)
			{
				_Barrier = value;
				GDEDataManager.SetInt(_key, BarrierKey, _Barrier);
			}
		}
	}

	public int TagPer
	{
		get
		{
			return _TagPer;
		}
		set
		{
			if (_TagPer != value)
			{
				_TagPer = value;
				GDEDataManager.SetInt(_key, TagPerKey, _TagPer);
			}
		}
	}

	public float LifeTime
	{
		get
		{
			return _LifeTime;
		}
		set
		{
			if (_LifeTime != value)
			{
				_LifeTime = value;
				GDEDataManager.SetFloat(_key, LifeTimeKey, _LifeTime);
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

	public string ClassName
	{
		get
		{
			return _ClassName;
		}
		set
		{
			if (_ClassName != value)
			{
				_ClassName = value;
				GDEDataManager.SetString(_key, ClassNameKey, _ClassName);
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

	public string BuffSoundEffect
	{
		get
		{
			return _BuffSoundEffect;
		}
		set
		{
			if (_BuffSoundEffect != value)
			{
				_BuffSoundEffect = value;
				GDEDataManager.SetString(_key, BuffSoundEffectKey, _BuffSoundEffect);
			}
		}
	}

	private GameObject AllyBuffEffect
	{
		get
		{
			return null;
		}
		set
		{
			if (_AllyBuffEffect != value)
			{
				_AllyBuffEffect = value;
			}
		}
	}

	private GameObject EnemyBuffEffect
	{
		get
		{
			return null;
		}
		set
		{
			if (_EnemyBuffEffect != value)
			{
				_EnemyBuffEffect = value;
			}
		}
	}

	private Sprite Icon
	{
		get
		{
			return null;
		}
		set
		{
			if (_Icon != value)
			{
				_Icon = value;
			}
		}
	}

	public GDESkillEffectData Tick
	{
		get
		{
			return _Tick;
		}
		set
		{
			if (_Tick != value)
			{
				_Tick = value;
				GDEDataManager.SetCustom(_key, TickKey, _Tick);
			}
		}
	}

	public GDEBuffTagData BuffTag
	{
		get
		{
			return _BuffTag;
		}
		set
		{
			if (_BuffTag != value)
			{
				_BuffTag = value;
				GDEDataManager.SetCustom(_key, BuffTagKey, _BuffTag);
			}
		}
	}

	public GDEBuffData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Buff");
		dictionary.Merge(true, Debuff.ToGDEDict(DebuffKey));
		dictionary.Merge(true, Hide.ToGDEDict(HideKey));
		dictionary.Merge(true, Cantdisable.ToGDEDict(CantdisableKey));
		dictionary.Merge(true, Caution.ToGDEDict(CautionKey));
		dictionary.Merge(true, IsFieldBuff.ToGDEDict(IsFieldBuffKey));
		dictionary.Merge(true, UseSkillDebuff.ToGDEDict(UseSkillDebuffKey));
		dictionary.Merge(true, TauntStat.ToGDEDict(TauntStatKey));
		dictionary.Merge(true, MaxStack.ToGDEDict(MaxStackKey));
		dictionary.Merge(true, Barrier.ToGDEDict(BarrierKey));
		dictionary.Merge(true, TagPer.ToGDEDict(TagPerKey));
		dictionary.Merge(true, LifeTime.ToGDEDict(LifeTimeKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, ClassName.ToGDEDict(ClassNameKey));
		dictionary.Merge(true, Description.ToGDEDict(DescriptionKey));
		dictionary.Merge(true, BuffSoundEffect.ToGDEDict(BuffSoundEffectKey));
		dictionary.Merge(true, Tick.ToGDEDict(TickKey));
		dictionary.Merge(true, BuffTag.ToGDEDict(BuffTagKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Tick, rebuildKeyList);
		Tick.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(BuffTag, rebuildKeyList);
		BuffTag.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(DebuffKey, out _Debuff, _key);
		dict.TryGetBool(HideKey, out _Hide, _key);
		dict.TryGetBool(CantdisableKey, out _Cantdisable, _key);
		dict.TryGetBool(CautionKey, out _Caution, _key);
		dict.TryGetBool(IsFieldBuffKey, out _IsFieldBuff, _key);
		dict.TryGetBool(UseSkillDebuffKey, out _UseSkillDebuff, _key);
		dict.TryGetBool(TauntStatKey, out _TauntStat, _key);
		dict.TryGetInt(MaxStackKey, out _MaxStack, _key);
		dict.TryGetInt(BarrierKey, out _Barrier, _key);
		dict.TryGetInt(TagPerKey, out _TagPer, _key);
		dict.TryGetFloat(LifeTimeKey, out _LifeTime, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(ClassNameKey, out _ClassName, _key);
		dict.TryGetString(DescriptionKey, out _Description, _key);
		dict.TryGetString(BuffSoundEffectKey, out _BuffSoundEffect, _key);
		dict.TryGetString(AllyBuffEffectKey, out AllyBuffEffect_Path);
		dict.TryGetString(EnemyBuffEffectKey, out EnemyBuffEffect_Path);
		dict.TryGetString(IconKey, out Icon_Path);
		dict.TryGetString(TickKey, out var value);
		_Tick = new GDESkillEffectData(value);
		dict.TryGetString(BuffTagKey, out value);
		_BuffTag = new GDEBuffTagData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Debuff = GDEDataManager.GetBool(_key, DebuffKey, _Debuff);
		_Hide = GDEDataManager.GetBool(_key, HideKey, _Hide);
		_Cantdisable = GDEDataManager.GetBool(_key, CantdisableKey, _Cantdisable);
		_Caution = GDEDataManager.GetBool(_key, CautionKey, _Caution);
		_IsFieldBuff = GDEDataManager.GetBool(_key, IsFieldBuffKey, _IsFieldBuff);
		_UseSkillDebuff = GDEDataManager.GetBool(_key, UseSkillDebuffKey, _UseSkillDebuff);
		_TauntStat = GDEDataManager.GetBool(_key, TauntStatKey, _TauntStat);
		_MaxStack = GDEDataManager.GetInt(_key, MaxStackKey, _MaxStack);
		_Barrier = GDEDataManager.GetInt(_key, BarrierKey, _Barrier);
		_TagPer = GDEDataManager.GetInt(_key, TagPerKey, _TagPer);
		_LifeTime = GDEDataManager.GetFloat(_key, LifeTimeKey, _LifeTime);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_ClassName = GDEDataManager.GetString(_key, ClassNameKey, _ClassName);
		_Description = GDEDataManager.GetString(_key, DescriptionKey, _Description);
		_BuffSoundEffect = GDEDataManager.GetString(_key, BuffSoundEffectKey, _BuffSoundEffect);
		AllyBuffEffect_Path = ModInfo.GetGameObjectPath(_key, AllyBuffEffectKey, AllyBuffEffect_Path);
		EnemyBuffEffect_Path = ModInfo.GetGameObjectPath(_key, EnemyBuffEffectKey, EnemyBuffEffect_Path);
		Icon_Path = ModInfo.GetSpritePath(_key, IconKey, Icon_Path);
		_Tick = GDEDataManager.GetCustom(_key, TickKey, _Tick);
		_BuffTag = GDEDataManager.GetCustom(_key, BuffTagKey, _BuffTag);
	}

	public GDEBuffData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEBuffData obj = new GDEBuffData(key)
		{
			Debuff = Debuff,
			Hide = Hide,
			Cantdisable = Cantdisable,
			Caution = Caution,
			IsFieldBuff = IsFieldBuff,
			UseSkillDebuff = UseSkillDebuff,
			TauntStat = TauntStat,
			MaxStack = MaxStack,
			Barrier = Barrier,
			TagPer = TagPer,
			LifeTime = LifeTime,
			Name = Name,
			ClassName = ClassName,
			Description = Description,
			BuffSoundEffect = BuffSoundEffect
		};
		GDEDataManager.Get(_key, out var _);
		obj.AllyBuffEffect_Path = AllyBuffEffect_Path;
		obj.EnemyBuffEffect_Path = EnemyBuffEffect_Path;
		obj.Icon_Path = Icon_Path;
		obj.Tick = Tick;
		obj.BuffTag = BuffTag;
		return obj;
	}

	public GDEBuffData DeepClone()
	{
		GDEBuffData gDEBuffData = ShallowClone();
		gDEBuffData.Tick = Tick.DeepClone();
		gDEBuffData.BuffTag = BuffTag.DeepClone();
		return gDEBuffData;
	}

	public void Reset_Debuff()
	{
		GDEDataManager.ResetToDefault(_key, DebuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DebuffKey, out _Debuff, _key);
	}

	public void Reset_Hide()
	{
		GDEDataManager.ResetToDefault(_key, HideKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(HideKey, out _Hide, _key);
	}

	public void Reset_Cantdisable()
	{
		GDEDataManager.ResetToDefault(_key, CantdisableKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CantdisableKey, out _Cantdisable, _key);
	}

	public void Reset_Caution()
	{
		GDEDataManager.ResetToDefault(_key, CautionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CautionKey, out _Caution, _key);
	}

	public void Reset_IsFieldBuff()
	{
		GDEDataManager.ResetToDefault(_key, IsFieldBuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(IsFieldBuffKey, out _IsFieldBuff, _key);
	}

	public void Reset_UseSkillDebuff()
	{
		GDEDataManager.ResetToDefault(_key, UseSkillDebuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(UseSkillDebuffKey, out _UseSkillDebuff, _key);
	}

	public void Reset_TauntStat()
	{
		GDEDataManager.ResetToDefault(_key, TauntStatKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(TauntStatKey, out _TauntStat, _key);
	}

	public void Reset_MaxStack()
	{
		GDEDataManager.ResetToDefault(_key, MaxStackKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(MaxStackKey, out _MaxStack, _key);
	}

	public void Reset_Barrier()
	{
		GDEDataManager.ResetToDefault(_key, BarrierKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(BarrierKey, out _Barrier, _key);
	}

	public void Reset_TagPer()
	{
		GDEDataManager.ResetToDefault(_key, TagPerKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(TagPerKey, out _TagPer, _key);
	}

	public void Reset_LifeTime()
	{
		GDEDataManager.ResetToDefault(_key, LifeTimeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetFloat(LifeTimeKey, out _LifeTime, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_ClassName()
	{
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ClassNameKey, out _ClassName, _key);
	}

	public void Reset_Description()
	{
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DescriptionKey, out _Description, _key);
	}

	public void Reset_BuffSoundEffect()
	{
		GDEDataManager.ResetToDefault(_key, BuffSoundEffectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BuffSoundEffectKey, out _BuffSoundEffect, _key);
	}

	public void Reset_AllyBuffEffect()
	{
		GDEDataManager.ResetToDefault(_key, AllyBuffEffectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(AllyBuffEffectKey, out _AllyBuffEffect, _key);
	}

	public void Reset_EnemyBuffEffect()
	{
		GDEDataManager.ResetToDefault(_key, EnemyBuffEffectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(EnemyBuffEffectKey, out _EnemyBuffEffect, _key);
	}

	public void Reset_Icon()
	{
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IconKey, out _Icon, _key);
	}

	public void Reset_Tick()
	{
		GDEDataManager.ResetToDefault(_key, TickKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(TickKey, out var value);
		_Tick = new GDESkillEffectData(value);
		Tick.ResetAll();
	}

	public void Reset_BuffTag()
	{
		GDEDataManager.ResetToDefault(_key, BuffTagKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BuffTagKey, out var value);
		_BuffTag = new GDEBuffTagData(value);
		BuffTag.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, DebuffKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.ResetToDefault(_key, LifeTimeKey);
		GDEDataManager.ResetToDefault(_key, MaxStackKey);
		GDEDataManager.ResetToDefault(_key, IconKey);
		GDEDataManager.ResetToDefault(_key, HideKey);
		GDEDataManager.ResetToDefault(_key, DescriptionKey);
		GDEDataManager.ResetToDefault(_key, CantdisableKey);
		GDEDataManager.ResetToDefault(_key, TickKey);
		GDEDataManager.ResetToDefault(_key, BarrierKey);
		GDEDataManager.ResetToDefault(_key, AllyBuffEffectKey);
		GDEDataManager.ResetToDefault(_key, EnemyBuffEffectKey);
		GDEDataManager.ResetToDefault(_key, BuffTagKey);
		GDEDataManager.ResetToDefault(_key, TagPerKey);
		GDEDataManager.ResetToDefault(_key, CautionKey);
		GDEDataManager.ResetToDefault(_key, BuffSoundEffectKey);
		GDEDataManager.ResetToDefault(_key, IsFieldBuffKey);
		GDEDataManager.ResetToDefault(_key, UseSkillDebuffKey);
		GDEDataManager.ResetToDefault(_key, TauntStatKey);
		Reset_Tick();
		Reset_BuffTag();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
