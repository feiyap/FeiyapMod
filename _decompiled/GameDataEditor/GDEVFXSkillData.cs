using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEVFXSkillData : IGDEData
{
	private static string SchemaName = "VFXSkill";

	private static string IsPlusSkillKey = "IsPlusSkill";

	private bool _IsPlusSkill;

	private static string ParticleKey = "Particle";

	private GameObject _Particle;

	public string Particle_Path;

	private static string MySkillKey = "MySkill";

	private GDESkillData _MySkill;

	private static string SkillImageKey = "SkillImage";

	public List<string> SkillImage_Path = new List<string>();

	private List<Sprite> _SkillImage;

	public bool IsPlusSkill
	{
		get
		{
			return _IsPlusSkill;
		}
		set
		{
			if (_IsPlusSkill != value)
			{
				_IsPlusSkill = value;
				GDEDataManager.SetBool(_key, IsPlusSkillKey, _IsPlusSkill);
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

	public GDESkillData MySkill
	{
		get
		{
			return _MySkill;
		}
		set
		{
			if (_MySkill != value)
			{
				_MySkill = value;
				GDEDataManager.SetCustom(_key, MySkillKey, _MySkill);
			}
		}
	}

	private List<Sprite> SkillImage
	{
		get
		{
			return null;
		}
		set
		{
			if (_SkillImage != value)
			{
				_SkillImage = value;
			}
		}
	}

	public GDEVFXSkillData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "VFXSkill");
		dictionary.Merge(true, IsPlusSkill.ToGDEDict(IsPlusSkillKey));
		dictionary.Merge(true, MySkill.ToGDEDict(MySkillKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(MySkill, rebuildKeyList);
		MySkill.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(IsPlusSkillKey, out _IsPlusSkill, _key);
		dict.TryGetString(ParticleKey, out Particle_Path);
		dict.TryGetString(MySkillKey, out var value);
		_MySkill = new GDESkillData(value);
		dict.TryGetStringList(SkillImageKey, out SkillImage_Path);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_IsPlusSkill = GDEDataManager.GetBool(_key, IsPlusSkillKey, _IsPlusSkill);
		Particle_Path = ModInfo.GetGameObjectPath(_key, ParticleKey, Particle_Path);
		_MySkill = GDEDataManager.GetCustom(_key, MySkillKey, _MySkill);
		SkillImage_Path = ModInfo.GetSpriteListPath(_key, SkillImageKey, SkillImage_Path);
	}

	public GDEVFXSkillData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEVFXSkillData obj = new GDEVFXSkillData(key)
		{
			IsPlusSkill = IsPlusSkill
		};
		GDEDataManager.Get(_key, out var _);
		obj.Particle_Path = Particle_Path;
		obj.MySkill = MySkill;
		obj.SkillImage_Path = SkillImage_Path;
		return obj;
	}

	public GDEVFXSkillData DeepClone()
	{
		GDEVFXSkillData gDEVFXSkillData = ShallowClone();
		gDEVFXSkillData.MySkill = MySkill.DeepClone();
		return gDEVFXSkillData;
	}

	public void Reset_IsPlusSkill()
	{
		GDEDataManager.ResetToDefault(_key, IsPlusSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(IsPlusSkillKey, out _IsPlusSkill, _key);
	}

	public void Reset_Particle()
	{
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(ParticleKey, out _Particle, _key);
	}

	public void Reset_SkillImage()
	{
		GDEDataManager.ResetToDefault(_key, SkillImageKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSpriteList(SkillImageKey, out _SkillImage, _key);
	}

	public void Reset_MySkill()
	{
		GDEDataManager.ResetToDefault(_key, MySkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(MySkillKey, out var value);
		_MySkill = new GDESkillData(value);
		MySkill.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, ParticleKey);
		GDEDataManager.ResetToDefault(_key, SkillImageKey);
		GDEDataManager.ResetToDefault(_key, MySkillKey);
		GDEDataManager.ResetToDefault(_key, IsPlusSkillKey);
		Reset_MySkill();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
