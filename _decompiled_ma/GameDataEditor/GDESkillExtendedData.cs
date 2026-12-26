using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDESkillExtendedData : IGDEData
{
	private static string SchemaName = "SkillExtended";

	private static string AlwaysParticleKey = "AlwaysParticle";

	private bool _AlwaysParticle;

	private static string DebuffKey = "Debuff";

	private bool _Debuff;

	private static string IsOnesInitKey = "IsOnesInit";

	private bool _IsOnesInit;

	private static string DropKey = "Drop";

	private bool _Drop;

	private static string DesKey = "Des";

	private string _Des;

	private static string ClassNameKey = "ClassName";

	private string _ClassName;

	private static string NameKey = "Name";

	private string _Name;

	private static string EnforceStringKey = "EnforceString";

	private string _EnforceString;

	private static string NeedCharacterKey = "NeedCharacter";

	private string _NeedCharacter;

	private static string ParticleKey = "Particle";

	private GameObject _Particle;

	public string Particle_Path;

	private static string ImageKey = "Image";

	private Sprite _Image;

	public string Image_Path;

	private static string IsIconKey = "IsIcon";

	private Sprite _IsIcon;

	public string IsIcon_Path;

	public bool AlwaysParticle
	{
		get
		{
			return _AlwaysParticle;
		}
		set
		{
			if (_AlwaysParticle != value)
			{
				_AlwaysParticle = value;
				GDEDataManager.SetBool(_key, AlwaysParticleKey, _AlwaysParticle);
			}
		}
	}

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

	public bool IsOnesInit
	{
		get
		{
			return _IsOnesInit;
		}
		set
		{
			if (_IsOnesInit != value)
			{
				_IsOnesInit = value;
				GDEDataManager.SetBool(_key, IsOnesInitKey, _IsOnesInit);
			}
		}
	}

	public bool Drop
	{
		get
		{
			return _Drop;
		}
		set
		{
			if (_Drop != value)
			{
				_Drop = value;
				GDEDataManager.SetBool(_key, DropKey, _Drop);
			}
		}
	}

	public string Des
	{
		get
		{
			return _Des;
		}
		set
		{
			if (_Des != value)
			{
				_Des = value;
				GDEDataManager.SetString(_key, DesKey, _Des);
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

	public string EnforceString
	{
		get
		{
			return _EnforceString;
		}
		set
		{
			if (_EnforceString != value)
			{
				_EnforceString = value;
				GDEDataManager.SetString(_key, EnforceStringKey, _EnforceString);
			}
		}
	}

	public string NeedCharacter
	{
		get
		{
			return _NeedCharacter;
		}
		set
		{
			if (_NeedCharacter != value)
			{
				_NeedCharacter = value;
				GDEDataManager.SetString(_key, NeedCharacterKey, _NeedCharacter);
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

	private Sprite Image
	{
		get
		{
			return null;
		}
		set
		{
			if (_Image != value)
			{
				_Image = value;
			}
		}
	}

	private Sprite IsIcon
	{
		get
		{
			return null;
		}
		set
		{
			if (_IsIcon != value)
			{
				_IsIcon = value;
			}
		}
	}

	public GDESkillExtendedData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "SkillExtended");
		dictionary.Merge(true, AlwaysParticle.ToGDEDict(AlwaysParticleKey));
		dictionary.Merge(true, Debuff.ToGDEDict(DebuffKey));
		dictionary.Merge(true, IsOnesInit.ToGDEDict(IsOnesInitKey));
		dictionary.Merge(true, Drop.ToGDEDict(DropKey));
		dictionary.Merge(true, Des.ToGDEDict(DesKey));
		dictionary.Merge(true, ClassName.ToGDEDict(ClassNameKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, EnforceString.ToGDEDict(EnforceStringKey));
		dictionary.Merge(true, NeedCharacter.ToGDEDict(NeedCharacterKey));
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
		dict.TryGetBool(AlwaysParticleKey, out _AlwaysParticle, _key);
		dict.TryGetBool(DebuffKey, out _Debuff, _key);
		dict.TryGetBool(IsOnesInitKey, out _IsOnesInit, _key);
		dict.TryGetBool(DropKey, out _Drop, _key);
		dict.TryGetString(DesKey, out _Des, _key);
		dict.TryGetString(ClassNameKey, out _ClassName, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(EnforceStringKey, out _EnforceString, _key);
		dict.TryGetString(NeedCharacterKey, out _NeedCharacter, _key);
		dict.TryGetString(ParticleKey, out Particle_Path);
		dict.TryGetString(ImageKey, out Image_Path);
		dict.TryGetString(IsIconKey, out IsIcon_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_AlwaysParticle = GDEDataManager.GetBool(_key, AlwaysParticleKey, _AlwaysParticle);
		_Debuff = GDEDataManager.GetBool(_key, DebuffKey, _Debuff);
		_IsOnesInit = GDEDataManager.GetBool(_key, IsOnesInitKey, _IsOnesInit);
		_Drop = GDEDataManager.GetBool(_key, DropKey, _Drop);
		_Des = GDEDataManager.GetString(_key, DesKey, _Des);
		_ClassName = GDEDataManager.GetString(_key, ClassNameKey, _ClassName);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_EnforceString = GDEDataManager.GetString(_key, EnforceStringKey, _EnforceString);
		_NeedCharacter = GDEDataManager.GetString(_key, NeedCharacterKey, _NeedCharacter);
		Particle_Path = ModInfo.GetGameObjectPath(_key, ParticleKey, Particle_Path);
		Image_Path = ModInfo.GetSpritePath(_key, ImageKey, Image_Path);
		IsIcon_Path = ModInfo.GetSpritePath(_key, IsIconKey, IsIcon_Path);
	}

	public GDESkillExtendedData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDESkillExtendedData obj = new GDESkillExtendedData(key)
		{
			AlwaysParticle = AlwaysParticle,
			Debuff = Debuff,
			IsOnesInit = IsOnesInit,
			Drop = Drop,
			Des = Des,
			ClassName = ClassName,
			Name = Name,
			EnforceString = EnforceString,
			NeedCharacter = NeedCharacter
		};
		GDEDataManager.Get(_key, out var _);
		obj.Particle_Path = Particle_Path;
		obj.Image_Path = Image_Path;
		obj.IsIcon_Path = IsIcon_Path;
		return obj;
	}

	public GDESkillExtendedData DeepClone()
	{
		return ShallowClone();
	}

	public void Reset_AlwaysParticle()
	{
		GDEDataManager.ResetToDefault(_key, AlwaysParticleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(AlwaysParticleKey, out _AlwaysParticle, _key);
	}

	public void Reset_Debuff()
	{
		GDEDataManager.ResetToDefault(_key, DebuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DebuffKey, out _Debuff, _key);
	}

	public void Reset_IsOnesInit()
	{
		GDEDataManager.ResetToDefault(_key, IsOnesInitKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(IsOnesInitKey, out _IsOnesInit, _key);
	}

	public void Reset_Drop()
	{
		GDEDataManager.ResetToDefault(_key, DropKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(DropKey, out _Drop, _key);
	}

	public void Reset_Des()
	{
		GDEDataManager.ResetToDefault(_key, DesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DesKey, out _Des, _key);
	}

	public void Reset_ClassName()
	{
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(ClassNameKey, out _ClassName, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_EnforceString()
	{
		GDEDataManager.ResetToDefault(_key, EnforceStringKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EnforceStringKey, out _EnforceString, _key);
	}

	public void Reset_NeedCharacter()
	{
		GDEDataManager.ResetToDefault(_key, NeedCharacterKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NeedCharacterKey, out _NeedCharacter, _key);
	}

	public void Reset_Particle()
	{
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(ParticleKey, out _Particle, _key);
	}

	public void Reset_Image()
	{
		GDEDataManager.ResetToDefault(_key, ImageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(ImageKey, out _Image, _key);
	}

	public void Reset_IsIcon()
	{
		GDEDataManager.ResetToDefault(_key, IsIconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IsIconKey, out _IsIcon, _key);
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, ImageKey);
		GDEDataManager.ResetToDefault(_key, DesKey);
		GDEDataManager.ResetToDefault(_key, ClassNameKey);
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.ResetToDefault(_key, AlwaysParticleKey);
		GDEDataManager.ResetToDefault(_key, IsIconKey);
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, DebuffKey);
		GDEDataManager.ResetToDefault(_key, IsOnesInitKey);
		GDEDataManager.ResetToDefault(_key, DropKey);
		GDEDataManager.ResetToDefault(_key, EnforceStringKey);
		GDEDataManager.ResetToDefault(_key, NeedCharacterKey);
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
