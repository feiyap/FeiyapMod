using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEEnemyData : IGDEData
{
	private static string SchemaName = "Enemy";

	private static string BossKey = "Boss";

	private bool _Boss;

	private static string NotCursedKey = "NotCursed";

	private bool _NotCursed;

	private static string maxhpKey = "maxhp";

	private int _maxhp;

	private static string atkKey = "atk";

	private int _atk;

	private static string defKey = "def";

	private int _def;

	private static string criKey = "cri";

	private int _cri;

	private static string dodgeKey = "dodge";

	private int _dodge;

	private static string hitKey = "hit";

	private int _hit;

	private static string regKey = "reg";

	private int _reg;

	private static string spdKey = "spd";

	private int _spd;

	private static string RES_CCKey = "RES_CC";

	private int _RES_CC;

	private static string RES_DEBUFFKey = "RES_DEBUFF";

	private int _RES_DEBUFF;

	private static string RES_DOTKey = "RES_DOT";

	private int _RES_DOT;

	private static string CollactionEnemyKey = "CollactionEnemy";

	private int _CollactionEnemy;

	private static string MaxSoulStoneNumKey = "MaxSoulStoneNum";

	private int _MaxSoulStoneNum;

	private static string nameKey = "name";

	private string _name;

	private static string AIKey = "AI";

	private string _AI;

	private static string EnemyStoryKey = "EnemyStory";

	private string _EnemyStory;

	private static string SubNameKey = "SubName";

	private string _SubName;

	private static string BattleObjectKey = "BattleObject";

	private GameObject _BattleObject;

	public string BattleObject_Path;

	private static string FaceKey = "Face";

	private GameObject _Face;

	public string Face_Path;

	private static string CollactionSprite_CoverKey = "CollactionSprite_Cover";

	private Sprite _CollactionSprite_Cover;

	public string CollactionSprite_Cover_Path;

	private static string EnemyCateKey = "EnemyCate";

	private GDEEnemyCategoryData _EnemyCate;

	private static string PlusActCountKey = "PlusActCount";

	public List<int> PlusActCount;

	private static string SkillsKey = "Skills";

	public List<GDESkillData> Skills;

	private static string PassivesKey = "Passives";

	public List<GDEBuffData> Passives;

	public bool Boss
	{
		get
		{
			return _Boss;
		}
		set
		{
			if (_Boss != value)
			{
				_Boss = value;
				GDEDataManager.SetBool(_key, BossKey, _Boss);
			}
		}
	}

	public bool NotCursed
	{
		get
		{
			return _NotCursed;
		}
		set
		{
			if (_NotCursed != value)
			{
				_NotCursed = value;
				GDEDataManager.SetBool(_key, NotCursedKey, _NotCursed);
			}
		}
	}

	public int maxhp
	{
		get
		{
			return _maxhp;
		}
		set
		{
			if (_maxhp != value)
			{
				_maxhp = value;
				GDEDataManager.SetInt(_key, maxhpKey, _maxhp);
			}
		}
	}

	public int atk
	{
		get
		{
			return _atk;
		}
		set
		{
			if (_atk != value)
			{
				_atk = value;
				GDEDataManager.SetInt(_key, atkKey, _atk);
			}
		}
	}

	public int def
	{
		get
		{
			return _def;
		}
		set
		{
			if (_def != value)
			{
				_def = value;
				GDEDataManager.SetInt(_key, defKey, _def);
			}
		}
	}

	public int cri
	{
		get
		{
			return _cri;
		}
		set
		{
			if (_cri != value)
			{
				_cri = value;
				GDEDataManager.SetInt(_key, criKey, _cri);
			}
		}
	}

	public int dodge
	{
		get
		{
			return _dodge;
		}
		set
		{
			if (_dodge != value)
			{
				_dodge = value;
				GDEDataManager.SetInt(_key, dodgeKey, _dodge);
			}
		}
	}

	public int hit
	{
		get
		{
			return _hit;
		}
		set
		{
			if (_hit != value)
			{
				_hit = value;
				GDEDataManager.SetInt(_key, hitKey, _hit);
			}
		}
	}

	public int reg
	{
		get
		{
			return _reg;
		}
		set
		{
			if (_reg != value)
			{
				_reg = value;
				GDEDataManager.SetInt(_key, regKey, _reg);
			}
		}
	}

	public int spd
	{
		get
		{
			return _spd;
		}
		set
		{
			if (_spd != value)
			{
				_spd = value;
				GDEDataManager.SetInt(_key, spdKey, _spd);
			}
		}
	}

	public int RES_CC
	{
		get
		{
			return _RES_CC;
		}
		set
		{
			if (_RES_CC != value)
			{
				_RES_CC = value;
				GDEDataManager.SetInt(_key, RES_CCKey, _RES_CC);
			}
		}
	}

	public int RES_DEBUFF
	{
		get
		{
			return _RES_DEBUFF;
		}
		set
		{
			if (_RES_DEBUFF != value)
			{
				_RES_DEBUFF = value;
				GDEDataManager.SetInt(_key, RES_DEBUFFKey, _RES_DEBUFF);
			}
		}
	}

	public int RES_DOT
	{
		get
		{
			return _RES_DOT;
		}
		set
		{
			if (_RES_DOT != value)
			{
				_RES_DOT = value;
				GDEDataManager.SetInt(_key, RES_DOTKey, _RES_DOT);
			}
		}
	}

	public int CollactionEnemy
	{
		get
		{
			return _CollactionEnemy;
		}
		set
		{
			if (_CollactionEnemy != value)
			{
				_CollactionEnemy = value;
				GDEDataManager.SetInt(_key, CollactionEnemyKey, _CollactionEnemy);
			}
		}
	}

	public int MaxSoulStoneNum
	{
		get
		{
			return _MaxSoulStoneNum;
		}
		set
		{
			if (_MaxSoulStoneNum != value)
			{
				_MaxSoulStoneNum = value;
				GDEDataManager.SetInt(_key, MaxSoulStoneNumKey, _MaxSoulStoneNum);
			}
		}
	}

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				GDEDataManager.SetString(_key, nameKey, _name);
			}
		}
	}

	public string AI
	{
		get
		{
			return _AI;
		}
		set
		{
			if (_AI != value)
			{
				_AI = value;
				GDEDataManager.SetString(_key, AIKey, _AI);
			}
		}
	}

	public string EnemyStory
	{
		get
		{
			return _EnemyStory;
		}
		set
		{
			if (_EnemyStory != value)
			{
				_EnemyStory = value;
				GDEDataManager.SetString(_key, EnemyStoryKey, _EnemyStory);
			}
		}
	}

	public string SubName
	{
		get
		{
			return _SubName;
		}
		set
		{
			if (_SubName != value)
			{
				_SubName = value;
				GDEDataManager.SetString(_key, SubNameKey, _SubName);
			}
		}
	}

	private GameObject BattleObject
	{
		get
		{
			return null;
		}
		set
		{
			if (_BattleObject != value)
			{
				_BattleObject = value;
			}
		}
	}

	private GameObject Face
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face != value)
			{
				_Face = value;
			}
		}
	}

	private Sprite CollactionSprite_Cover
	{
		get
		{
			return null;
		}
		set
		{
			if (_CollactionSprite_Cover != value)
			{
				_CollactionSprite_Cover = value;
			}
		}
	}

	public GDEEnemyCategoryData EnemyCate
	{
		get
		{
			return _EnemyCate;
		}
		set
		{
			if (_EnemyCate != value)
			{
				_EnemyCate = value;
				GDEDataManager.SetCustom(_key, EnemyCateKey, _EnemyCate);
			}
		}
	}

	public void Set_PlusActCount()
	{
		GDEDataManager.SetIntList(_key, PlusActCountKey, PlusActCount);
	}

	public void Set_Skills()
	{
		GDEDataManager.SetCustomList(_key, SkillsKey, Skills);
	}

	public void Set_Passives()
	{
		GDEDataManager.SetCustomList(_key, PassivesKey, Passives);
	}

	public GDEEnemyData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Enemy");
		dictionary.Merge(true, Boss.ToGDEDict(BossKey));
		dictionary.Merge(true, NotCursed.ToGDEDict(NotCursedKey));
		dictionary.Merge(true, maxhp.ToGDEDict(maxhpKey));
		dictionary.Merge(true, atk.ToGDEDict(atkKey));
		dictionary.Merge(true, def.ToGDEDict(defKey));
		dictionary.Merge(true, cri.ToGDEDict(criKey));
		dictionary.Merge(true, dodge.ToGDEDict(dodgeKey));
		dictionary.Merge(true, hit.ToGDEDict(hitKey));
		dictionary.Merge(true, reg.ToGDEDict(regKey));
		dictionary.Merge(true, spd.ToGDEDict(spdKey));
		dictionary.Merge(true, RES_CC.ToGDEDict(RES_CCKey));
		dictionary.Merge(true, RES_DEBUFF.ToGDEDict(RES_DEBUFFKey));
		dictionary.Merge(true, RES_DOT.ToGDEDict(RES_DOTKey));
		dictionary.Merge(true, CollactionEnemy.ToGDEDict(CollactionEnemyKey));
		dictionary.Merge(true, MaxSoulStoneNum.ToGDEDict(MaxSoulStoneNumKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, AI.ToGDEDict(AIKey));
		dictionary.Merge(true, EnemyStory.ToGDEDict(EnemyStoryKey));
		dictionary.Merge(true, SubName.ToGDEDict(SubNameKey));
		dictionary.Merge(true, PlusActCount.ToGDEDict(PlusActCountKey));
		dictionary.Merge(true, EnemyCate.ToGDEDict(EnemyCateKey));
		dictionary.Merge(true, Skills.ToGDEDict(SkillsKey));
		dictionary.Merge(true, Passives.ToGDEDict(PassivesKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(EnemyCate, rebuildKeyList);
		EnemyCate.UpdateCustomItems(rebuildKeyList);
		if (Skills != null)
		{
			for (int i = 0; i < Skills.Count; i++)
			{
				GDEDataManager.UpdateItem(Skills[i], rebuildKeyList);
				Skills[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (Passives != null)
		{
			for (int j = 0; j < Passives.Count; j++)
			{
				GDEDataManager.UpdateItem(Passives[j], rebuildKeyList);
				Passives[j].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(BossKey, out _Boss, _key);
		dict.TryGetBool(NotCursedKey, out _NotCursed, _key);
		dict.TryGetInt(maxhpKey, out _maxhp, _key);
		dict.TryGetInt(atkKey, out _atk, _key);
		dict.TryGetInt(defKey, out _def, _key);
		dict.TryGetInt(criKey, out _cri, _key);
		dict.TryGetInt(dodgeKey, out _dodge, _key);
		dict.TryGetInt(hitKey, out _hit, _key);
		dict.TryGetInt(regKey, out _reg, _key);
		dict.TryGetInt(spdKey, out _spd, _key);
		dict.TryGetInt(RES_CCKey, out _RES_CC, _key);
		dict.TryGetInt(RES_DEBUFFKey, out _RES_DEBUFF, _key);
		dict.TryGetInt(RES_DOTKey, out _RES_DOT, _key);
		dict.TryGetInt(CollactionEnemyKey, out _CollactionEnemy, _key);
		dict.TryGetInt(MaxSoulStoneNumKey, out _MaxSoulStoneNum, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(AIKey, out _AI, _key);
		dict.TryGetString(EnemyStoryKey, out _EnemyStory, _key);
		dict.TryGetString(SubNameKey, out _SubName, _key);
		dict.TryGetString(BattleObjectKey, out BattleObject_Path);
		dict.TryGetString(FaceKey, out Face_Path);
		dict.TryGetString(CollactionSprite_CoverKey, out CollactionSprite_Cover_Path);
		dict.TryGetString(EnemyCateKey, out var value);
		_EnemyCate = new GDEEnemyCategoryData(value);
		dict.TryGetIntList(PlusActCountKey, out PlusActCount);
		dict.TryGetCustomList(SkillsKey, out Skills);
		dict.TryGetCustomList(PassivesKey, out Passives);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Boss = GDEDataManager.GetBool(_key, BossKey, _Boss);
		_NotCursed = GDEDataManager.GetBool(_key, NotCursedKey, _NotCursed);
		_maxhp = GDEDataManager.GetInt(_key, maxhpKey, _maxhp);
		_atk = GDEDataManager.GetInt(_key, atkKey, _atk);
		_def = GDEDataManager.GetInt(_key, defKey, _def);
		_cri = GDEDataManager.GetInt(_key, criKey, _cri);
		_dodge = GDEDataManager.GetInt(_key, dodgeKey, _dodge);
		_hit = GDEDataManager.GetInt(_key, hitKey, _hit);
		_reg = GDEDataManager.GetInt(_key, regKey, _reg);
		_spd = GDEDataManager.GetInt(_key, spdKey, _spd);
		_RES_CC = GDEDataManager.GetInt(_key, RES_CCKey, _RES_CC);
		_RES_DEBUFF = GDEDataManager.GetInt(_key, RES_DEBUFFKey, _RES_DEBUFF);
		_RES_DOT = GDEDataManager.GetInt(_key, RES_DOTKey, _RES_DOT);
		_CollactionEnemy = GDEDataManager.GetInt(_key, CollactionEnemyKey, _CollactionEnemy);
		_MaxSoulStoneNum = GDEDataManager.GetInt(_key, MaxSoulStoneNumKey, _MaxSoulStoneNum);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_AI = GDEDataManager.GetString(_key, AIKey, _AI);
		_EnemyStory = GDEDataManager.GetString(_key, EnemyStoryKey, _EnemyStory);
		_SubName = GDEDataManager.GetString(_key, SubNameKey, _SubName);
		BattleObject_Path = ModInfo.GetGameObjectPath(_key, BattleObjectKey, BattleObject_Path);
		Face_Path = ModInfo.GetGameObjectPath(_key, FaceKey, Face_Path);
		CollactionSprite_Cover_Path = ModInfo.GetSpritePath(_key, CollactionSprite_CoverKey, CollactionSprite_Cover_Path);
		_EnemyCate = GDEDataManager.GetCustom(_key, EnemyCateKey, _EnemyCate);
		PlusActCount = GDEDataManager.GetIntList(_key, PlusActCountKey, PlusActCount);
		Skills = GDEDataManager.GetCustomList(_key, SkillsKey, Skills);
		Passives = GDEDataManager.GetCustomList(_key, PassivesKey, Passives);
	}

	public GDEEnemyData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEEnemyData obj = new GDEEnemyData(key)
		{
			Boss = Boss,
			NotCursed = NotCursed,
			maxhp = maxhp,
			atk = atk,
			def = def,
			cri = cri,
			dodge = dodge,
			hit = hit,
			reg = reg,
			spd = spd,
			RES_CC = RES_CC,
			RES_DEBUFF = RES_DEBUFF,
			RES_DOT = RES_DOT,
			CollactionEnemy = CollactionEnemy,
			MaxSoulStoneNum = MaxSoulStoneNum,
			name = name,
			AI = AI,
			EnemyStory = EnemyStory,
			SubName = SubName
		};
		GDEDataManager.Get(_key, out var _);
		obj.BattleObject_Path = BattleObject_Path;
		obj.Face_Path = Face_Path;
		obj.CollactionSprite_Cover_Path = CollactionSprite_Cover_Path;
		obj.EnemyCate = EnemyCate;
		obj.PlusActCount = new List<int>(PlusActCount);
		obj.Set_PlusActCount();
		obj.Skills = new List<GDESkillData>(Skills);
		obj.Set_Skills();
		obj.Passives = new List<GDEBuffData>(Passives);
		obj.Set_Passives();
		return obj;
	}

	public GDEEnemyData DeepClone()
	{
		GDEEnemyData gDEEnemyData = ShallowClone();
		gDEEnemyData.EnemyCate = EnemyCate.DeepClone();
		gDEEnemyData.Skills = new List<GDESkillData>();
		if (Skills != null)
		{
			foreach (GDESkillData skill in Skills)
			{
				gDEEnemyData.Skills.Add(skill.DeepClone());
			}
		}
		gDEEnemyData.Set_Skills();
		gDEEnemyData.Passives = new List<GDEBuffData>();
		if (Passives != null)
		{
			foreach (GDEBuffData passife in Passives)
			{
				gDEEnemyData.Passives.Add(passife.DeepClone());
			}
		}
		gDEEnemyData.Set_Passives();
		return gDEEnemyData;
	}

	public void Reset_Boss()
	{
		GDEDataManager.ResetToDefault(_key, BossKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(BossKey, out _Boss, _key);
	}

	public void Reset_NotCursed()
	{
		GDEDataManager.ResetToDefault(_key, NotCursedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(NotCursedKey, out _NotCursed, _key);
	}

	public void Reset_maxhp()
	{
		GDEDataManager.ResetToDefault(_key, maxhpKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(maxhpKey, out _maxhp, _key);
	}

	public void Reset_atk()
	{
		GDEDataManager.ResetToDefault(_key, atkKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(atkKey, out _atk, _key);
	}

	public void Reset_def()
	{
		GDEDataManager.ResetToDefault(_key, defKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(defKey, out _def, _key);
	}

	public void Reset_cri()
	{
		GDEDataManager.ResetToDefault(_key, criKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(criKey, out _cri, _key);
	}

	public void Reset_dodge()
	{
		GDEDataManager.ResetToDefault(_key, dodgeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(dodgeKey, out _dodge, _key);
	}

	public void Reset_hit()
	{
		GDEDataManager.ResetToDefault(_key, hitKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(hitKey, out _hit, _key);
	}

	public void Reset_reg()
	{
		GDEDataManager.ResetToDefault(_key, regKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(regKey, out _reg, _key);
	}

	public void Reset_spd()
	{
		GDEDataManager.ResetToDefault(_key, spdKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(spdKey, out _spd, _key);
	}

	public void Reset_RES_CC()
	{
		GDEDataManager.ResetToDefault(_key, RES_CCKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RES_CCKey, out _RES_CC, _key);
	}

	public void Reset_RES_DEBUFF()
	{
		GDEDataManager.ResetToDefault(_key, RES_DEBUFFKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RES_DEBUFFKey, out _RES_DEBUFF, _key);
	}

	public void Reset_RES_DOT()
	{
		GDEDataManager.ResetToDefault(_key, RES_DOTKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(RES_DOTKey, out _RES_DOT, _key);
	}

	public void Reset_CollactionEnemy()
	{
		GDEDataManager.ResetToDefault(_key, CollactionEnemyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(CollactionEnemyKey, out _CollactionEnemy, _key);
	}

	public void Reset_MaxSoulStoneNum()
	{
		GDEDataManager.ResetToDefault(_key, MaxSoulStoneNumKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(MaxSoulStoneNumKey, out _MaxSoulStoneNum, _key);
	}

	public void Reset_name()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(nameKey, out _name, _key);
	}

	public void Reset_AI()
	{
		GDEDataManager.ResetToDefault(_key, AIKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(AIKey, out _AI, _key);
	}

	public void Reset_EnemyStory()
	{
		GDEDataManager.ResetToDefault(_key, EnemyStoryKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EnemyStoryKey, out _EnemyStory, _key);
	}

	public void Reset_SubName()
	{
		GDEDataManager.ResetToDefault(_key, SubNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SubNameKey, out _SubName, _key);
	}

	public void Reset_BattleObject()
	{
		GDEDataManager.ResetToDefault(_key, BattleObjectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(BattleObjectKey, out _BattleObject, _key);
	}

	public void Reset_Face()
	{
		GDEDataManager.ResetToDefault(_key, FaceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(FaceKey, out _Face, _key);
	}

	public void Reset_CollactionSprite_Cover()
	{
		GDEDataManager.ResetToDefault(_key, CollactionSprite_CoverKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(CollactionSprite_CoverKey, out _CollactionSprite_Cover, _key);
	}

	public void Reset_PlusActCount()
	{
		GDEDataManager.ResetToDefault(_key, PlusActCountKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetIntList(PlusActCountKey, out PlusActCount, _key);
	}

	public void Reset_EnemyCate()
	{
		GDEDataManager.ResetToDefault(_key, EnemyCateKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EnemyCateKey, out var value);
		_EnemyCate = new GDEEnemyCategoryData(value);
		EnemyCate.ResetAll();
	}

	public void Reset_Skills()
	{
		GDEDataManager.ResetToDefault(_key, SkillsKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(SkillsKey, out Skills);
		Skills = GDEDataManager.GetCustomList(_key, SkillsKey, Skills);
		Skills.ForEach(delegate(GDESkillData x)
		{
			x.ResetAll();
		});
	}

	public void Reset_Passives()
	{
		GDEDataManager.ResetToDefault(_key, PassivesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(PassivesKey, out Passives);
		Passives = GDEDataManager.GetCustomList(_key, PassivesKey, Passives);
		Passives.ForEach(delegate(GDEBuffData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, maxhpKey);
		GDEDataManager.ResetToDefault(_key, atkKey);
		GDEDataManager.ResetToDefault(_key, defKey);
		GDEDataManager.ResetToDefault(_key, criKey);
		GDEDataManager.ResetToDefault(_key, dodgeKey);
		GDEDataManager.ResetToDefault(_key, hitKey);
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, SkillsKey);
		GDEDataManager.ResetToDefault(_key, BattleObjectKey);
		GDEDataManager.ResetToDefault(_key, AIKey);
		GDEDataManager.ResetToDefault(_key, PassivesKey);
		GDEDataManager.ResetToDefault(_key, BossKey);
		GDEDataManager.ResetToDefault(_key, regKey);
		GDEDataManager.ResetToDefault(_key, spdKey);
		GDEDataManager.ResetToDefault(_key, RES_CCKey);
		GDEDataManager.ResetToDefault(_key, RES_DEBUFFKey);
		GDEDataManager.ResetToDefault(_key, RES_DOTKey);
		GDEDataManager.ResetToDefault(_key, PlusActCountKey);
		GDEDataManager.ResetToDefault(_key, EnemyCateKey);
		GDEDataManager.ResetToDefault(_key, NotCursedKey);
		GDEDataManager.ResetToDefault(_key, FaceKey);
		GDEDataManager.ResetToDefault(_key, CollactionEnemyKey);
		GDEDataManager.ResetToDefault(_key, CollactionSprite_CoverKey);
		GDEDataManager.ResetToDefault(_key, EnemyStoryKey);
		GDEDataManager.ResetToDefault(_key, SubNameKey);
		GDEDataManager.ResetToDefault(_key, MaxSoulStoneNumKey);
		Reset_EnemyCate();
		Reset_Skills();
		Reset_Passives();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
