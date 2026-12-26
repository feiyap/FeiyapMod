using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDECharacter_SkinData : IGDEData
{
	private static string SchemaName = "Character_Skin";

	private static string SkinNameKey = "SkinName";

	private string _SkinName;

	private static string SkinDescKey = "SkinDesc";

	private string _SkinDesc;

	private static string UnlockStringKey = "UnlockString";

	private string _UnlockString;

	private static string LucySkinKeyKey = "LucySkinKey";

	private string _LucySkinKey;

	private static string BattleCharKey = "BattleChar";

	private GameObject _BattleChar;

	public string BattleChar_Path;

	private static string FaceOriginCharKey = "FaceOriginChar";

	private GameObject _FaceOriginChar;

	public string FaceOriginChar_Path;

	private static string FaceSmallCharKey = "FaceSmallChar";

	private GameObject _FaceSmallChar;

	public string FaceSmallChar_Path;

	private static string FaceSpriteKey = "FaceSprite";

	private Sprite _FaceSprite;

	public string FaceSprite_Path;

	private static string Face_SmallButtonKey = "Face_SmallButton";

	private Sprite _Face_SmallButton;

	public string Face_SmallButton_Path;

	private static string Face_BigButtonKey = "Face_BigButton";

	private Sprite _Face_BigButton;

	public string Face_BigButton_Path;

	private static string Face_CharSelectKey = "Face_CharSelect";

	private Sprite _Face_CharSelect;

	public string Face_CharSelect_Path;

	private static string CharacterKey = "Character";

	private GDECharacterData _Character;

	private static string OnlySkinSkillKey = "OnlySkinSkill";

	private GDESkillData _OnlySkinSkill;

	private static string SkinTypeKey = "SkinType";

	private GDECharacter_SkinTypeData _SkinType;

	private static string Text_Battle_IdleKey = "Text_Battle_Idle";

	public List<string> Text_Battle_Idle;

	private static string Text_Battle_NDKey = "Text_Battle_ND";

	public List<string> Text_Battle_ND;

	private static string Text_Battle_AllyNDKey = "Text_Battle_AllyND";

	public List<string> Text_Battle_AllyND;

	private static string Text_Battle_KillKey = "Text_Battle_Kill";

	public List<string> Text_Battle_Kill;

	private static string Text_Battle_StartKey = "Text_Battle_Start";

	public List<string> Text_Battle_Start;

	private static string Text_Battle_CriKey = "Text_Battle_Cri";

	public List<string> Text_Battle_Cri;

	private static string Text_Battle_HealedKey = "Text_Battle_Healed";

	public List<string> Text_Battle_Healed;

	private static string Text_Field_IdleKey = "Text_Field_Idle";

	public List<string> Text_Field_Idle;

	private static string Text_Field_GetItemKey = "Text_Field_GetItem";

	public List<string> Text_Field_GetItem;

	private static string Text_Field_Potion_NKey = "Text_Field_Potion_N";

	public List<string> Text_Field_Potion_N;

	private static string Text_Field_Potion_PKey = "Text_Field_Potion_P";

	public List<string> Text_Field_Potion_P;

	private static string Text_CharacterKey = "Text_Character";

	public List<string> Text_Character;

	private static string Text_PharosLeaderKey = "Text_PharosLeader";

	public List<string> Text_PharosLeader;

	private static string CampSDKey = "CampSD";

	public List<string> CampSD_Path = new List<string>();

	private List<Sprite> _CampSD;

	private static string VFXChangeSkillKey = "VFXChangeSkill";

	public List<GDEVFXSkillData> VFXChangeSkill;

	public string SkinName
	{
		get
		{
			return _SkinName;
		}
		set
		{
			if (_SkinName != value)
			{
				_SkinName = value;
				GDEDataManager.SetString(_key, SkinNameKey, _SkinName);
			}
		}
	}

	public string SkinDesc
	{
		get
		{
			return _SkinDesc;
		}
		set
		{
			if (_SkinDesc != value)
			{
				_SkinDesc = value;
				GDEDataManager.SetString(_key, SkinDescKey, _SkinDesc);
			}
		}
	}

	public string UnlockString
	{
		get
		{
			return _UnlockString;
		}
		set
		{
			if (_UnlockString != value)
			{
				_UnlockString = value;
				GDEDataManager.SetString(_key, UnlockStringKey, _UnlockString);
			}
		}
	}

	public string LucySkinKey
	{
		get
		{
			return _LucySkinKey;
		}
		set
		{
			if (_LucySkinKey != value)
			{
				_LucySkinKey = value;
				GDEDataManager.SetString(_key, LucySkinKeyKey, _LucySkinKey);
			}
		}
	}

	private GameObject BattleChar
	{
		get
		{
			return null;
		}
		set
		{
			if (_BattleChar != value)
			{
				_BattleChar = value;
			}
		}
	}

	private GameObject FaceOriginChar
	{
		get
		{
			return null;
		}
		set
		{
			if (_FaceOriginChar != value)
			{
				_FaceOriginChar = value;
			}
		}
	}

	private GameObject FaceSmallChar
	{
		get
		{
			return null;
		}
		set
		{
			if (_FaceSmallChar != value)
			{
				_FaceSmallChar = value;
			}
		}
	}

	private Sprite FaceSprite
	{
		get
		{
			return null;
		}
		set
		{
			if (_FaceSprite != value)
			{
				_FaceSprite = value;
			}
		}
	}

	private Sprite Face_SmallButton
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_SmallButton != value)
			{
				_Face_SmallButton = value;
			}
		}
	}

	private Sprite Face_BigButton
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_BigButton != value)
			{
				_Face_BigButton = value;
			}
		}
	}

	private Sprite Face_CharSelect
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_CharSelect != value)
			{
				_Face_CharSelect = value;
			}
		}
	}

	public GDECharacterData Character
	{
		get
		{
			return _Character;
		}
		set
		{
			if (_Character != value)
			{
				_Character = value;
				GDEDataManager.SetCustom(_key, CharacterKey, _Character);
			}
		}
	}

	public GDESkillData OnlySkinSkill
	{
		get
		{
			return _OnlySkinSkill;
		}
		set
		{
			if (_OnlySkinSkill != value)
			{
				_OnlySkinSkill = value;
				GDEDataManager.SetCustom(_key, OnlySkinSkillKey, _OnlySkinSkill);
			}
		}
	}

	public GDECharacter_SkinTypeData SkinType
	{
		get
		{
			return _SkinType;
		}
		set
		{
			if (_SkinType != value)
			{
				_SkinType = value;
				GDEDataManager.SetCustom(_key, SkinTypeKey, _SkinType);
			}
		}
	}

	private List<Sprite> CampSD
	{
		get
		{
			return null;
		}
		set
		{
			if (_CampSD != value)
			{
				_CampSD = value;
			}
		}
	}

	public void Set_Text_Battle_Idle()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_IdleKey, Text_Battle_Idle);
	}

	public void Set_Text_Battle_ND()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_NDKey, Text_Battle_ND);
	}

	public void Set_Text_Battle_AllyND()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_AllyNDKey, Text_Battle_AllyND);
	}

	public void Set_Text_Battle_Kill()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_KillKey, Text_Battle_Kill);
	}

	public void Set_Text_Battle_Start()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_StartKey, Text_Battle_Start);
	}

	public void Set_Text_Battle_Cri()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_CriKey, Text_Battle_Cri);
	}

	public void Set_Text_Battle_Healed()
	{
		GDEDataManager.SetStringList(_key, Text_Battle_HealedKey, Text_Battle_Healed);
	}

	public void Set_Text_Field_Idle()
	{
		GDEDataManager.SetStringList(_key, Text_Field_IdleKey, Text_Field_Idle);
	}

	public void Set_Text_Field_GetItem()
	{
		GDEDataManager.SetStringList(_key, Text_Field_GetItemKey, Text_Field_GetItem);
	}

	public void Set_Text_Field_Potion_N()
	{
		GDEDataManager.SetStringList(_key, Text_Field_Potion_NKey, Text_Field_Potion_N);
	}

	public void Set_Text_Field_Potion_P()
	{
		GDEDataManager.SetStringList(_key, Text_Field_Potion_PKey, Text_Field_Potion_P);
	}

	public void Set_Text_Character()
	{
		GDEDataManager.SetStringList(_key, Text_CharacterKey, Text_Character);
	}

	public void Set_Text_PharosLeader()
	{
		GDEDataManager.SetStringList(_key, Text_PharosLeaderKey, Text_PharosLeader);
	}

	public void Set_VFXChangeSkill()
	{
		GDEDataManager.SetCustomList(_key, VFXChangeSkillKey, VFXChangeSkill);
	}

	public GDECharacter_SkinData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Character_Skin");
		dictionary.Merge(true, SkinName.ToGDEDict(SkinNameKey));
		dictionary.Merge(true, SkinDesc.ToGDEDict(SkinDescKey));
		dictionary.Merge(true, UnlockString.ToGDEDict(UnlockStringKey));
		dictionary.Merge(true, LucySkinKey.ToGDEDict(LucySkinKeyKey));
		dictionary.Merge(true, Text_Battle_Idle.ToGDEDict(Text_Battle_IdleKey));
		dictionary.Merge(true, Text_Battle_ND.ToGDEDict(Text_Battle_NDKey));
		dictionary.Merge(true, Text_Battle_AllyND.ToGDEDict(Text_Battle_AllyNDKey));
		dictionary.Merge(true, Text_Battle_Kill.ToGDEDict(Text_Battle_KillKey));
		dictionary.Merge(true, Text_Battle_Start.ToGDEDict(Text_Battle_StartKey));
		dictionary.Merge(true, Text_Battle_Cri.ToGDEDict(Text_Battle_CriKey));
		dictionary.Merge(true, Text_Battle_Healed.ToGDEDict(Text_Battle_HealedKey));
		dictionary.Merge(true, Text_Field_Idle.ToGDEDict(Text_Field_IdleKey));
		dictionary.Merge(true, Text_Field_GetItem.ToGDEDict(Text_Field_GetItemKey));
		dictionary.Merge(true, Text_Field_Potion_N.ToGDEDict(Text_Field_Potion_NKey));
		dictionary.Merge(true, Text_Field_Potion_P.ToGDEDict(Text_Field_Potion_PKey));
		dictionary.Merge(true, Text_Character.ToGDEDict(Text_CharacterKey));
		dictionary.Merge(true, Text_PharosLeader.ToGDEDict(Text_PharosLeaderKey));
		dictionary.Merge(true, Character.ToGDEDict(CharacterKey));
		dictionary.Merge(true, OnlySkinSkill.ToGDEDict(OnlySkinSkillKey));
		dictionary.Merge(true, SkinType.ToGDEDict(SkinTypeKey));
		dictionary.Merge(true, VFXChangeSkill.ToGDEDict(VFXChangeSkillKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Character, rebuildKeyList);
		Character.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(OnlySkinSkill, rebuildKeyList);
		OnlySkinSkill.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(SkinType, rebuildKeyList);
		SkinType.UpdateCustomItems(rebuildKeyList);
		if (VFXChangeSkill != null)
		{
			for (int i = 0; i < VFXChangeSkill.Count; i++)
			{
				GDEDataManager.UpdateItem(VFXChangeSkill[i], rebuildKeyList);
				VFXChangeSkill[i].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetString(SkinNameKey, out _SkinName, _key);
		dict.TryGetString(SkinDescKey, out _SkinDesc, _key);
		dict.TryGetString(UnlockStringKey, out _UnlockString, _key);
		dict.TryGetString(LucySkinKeyKey, out _LucySkinKey, _key);
		dict.TryGetString(BattleCharKey, out BattleChar_Path);
		dict.TryGetString(FaceOriginCharKey, out FaceOriginChar_Path);
		dict.TryGetString(FaceSmallCharKey, out FaceSmallChar_Path);
		dict.TryGetString(FaceSpriteKey, out FaceSprite_Path);
		dict.TryGetString(Face_SmallButtonKey, out Face_SmallButton_Path);
		dict.TryGetString(Face_BigButtonKey, out Face_BigButton_Path);
		dict.TryGetString(Face_CharSelectKey, out Face_CharSelect_Path);
		dict.TryGetString(CharacterKey, out var value);
		_Character = new GDECharacterData(value);
		dict.TryGetString(OnlySkinSkillKey, out value);
		_OnlySkinSkill = new GDESkillData(value);
		dict.TryGetString(SkinTypeKey, out value);
		_SkinType = new GDECharacter_SkinTypeData(value);
		dict.TryGetStringList(Text_Battle_IdleKey, out Text_Battle_Idle);
		dict.TryGetStringList(Text_Battle_NDKey, out Text_Battle_ND);
		dict.TryGetStringList(Text_Battle_AllyNDKey, out Text_Battle_AllyND);
		dict.TryGetStringList(Text_Battle_KillKey, out Text_Battle_Kill);
		dict.TryGetStringList(Text_Battle_StartKey, out Text_Battle_Start);
		dict.TryGetStringList(Text_Battle_CriKey, out Text_Battle_Cri);
		dict.TryGetStringList(Text_Battle_HealedKey, out Text_Battle_Healed);
		dict.TryGetStringList(Text_Field_IdleKey, out Text_Field_Idle);
		dict.TryGetStringList(Text_Field_GetItemKey, out Text_Field_GetItem);
		dict.TryGetStringList(Text_Field_Potion_NKey, out Text_Field_Potion_N);
		dict.TryGetStringList(Text_Field_Potion_PKey, out Text_Field_Potion_P);
		dict.TryGetStringList(Text_CharacterKey, out Text_Character);
		dict.TryGetStringList(Text_PharosLeaderKey, out Text_PharosLeader);
		dict.TryGetStringList(CampSDKey, out CampSD_Path);
		dict.TryGetCustomList(VFXChangeSkillKey, out VFXChangeSkill);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_SkinName = GDEDataManager.GetString(_key, SkinNameKey, _SkinName);
		_SkinDesc = GDEDataManager.GetString(_key, SkinDescKey, _SkinDesc);
		_UnlockString = GDEDataManager.GetString(_key, UnlockStringKey, _UnlockString);
		_LucySkinKey = GDEDataManager.GetString(_key, LucySkinKeyKey, _LucySkinKey);
		BattleChar_Path = ModInfo.GetGameObjectPath(_key, BattleCharKey, BattleChar_Path);
		FaceOriginChar_Path = ModInfo.GetGameObjectPath(_key, FaceOriginCharKey, FaceOriginChar_Path);
		FaceSmallChar_Path = ModInfo.GetGameObjectPath(_key, FaceSmallCharKey, FaceSmallChar_Path);
		FaceSprite_Path = ModInfo.GetSpritePath(_key, FaceSpriteKey, FaceSprite_Path);
		Face_SmallButton_Path = ModInfo.GetSpritePath(_key, Face_SmallButtonKey, Face_SmallButton_Path);
		Face_BigButton_Path = ModInfo.GetSpritePath(_key, Face_BigButtonKey, Face_BigButton_Path);
		Face_CharSelect_Path = ModInfo.GetSpritePath(_key, Face_CharSelectKey, Face_CharSelect_Path);
		_Character = GDEDataManager.GetCustom(_key, CharacterKey, _Character);
		_OnlySkinSkill = GDEDataManager.GetCustom(_key, OnlySkinSkillKey, _OnlySkinSkill);
		_SkinType = GDEDataManager.GetCustom(_key, SkinTypeKey, _SkinType);
		Text_Battle_Idle = GDEDataManager.GetStringList(_key, Text_Battle_IdleKey, Text_Battle_Idle);
		Text_Battle_ND = GDEDataManager.GetStringList(_key, Text_Battle_NDKey, Text_Battle_ND);
		Text_Battle_AllyND = GDEDataManager.GetStringList(_key, Text_Battle_AllyNDKey, Text_Battle_AllyND);
		Text_Battle_Kill = GDEDataManager.GetStringList(_key, Text_Battle_KillKey, Text_Battle_Kill);
		Text_Battle_Start = GDEDataManager.GetStringList(_key, Text_Battle_StartKey, Text_Battle_Start);
		Text_Battle_Cri = GDEDataManager.GetStringList(_key, Text_Battle_CriKey, Text_Battle_Cri);
		Text_Battle_Healed = GDEDataManager.GetStringList(_key, Text_Battle_HealedKey, Text_Battle_Healed);
		Text_Field_Idle = GDEDataManager.GetStringList(_key, Text_Field_IdleKey, Text_Field_Idle);
		Text_Field_GetItem = GDEDataManager.GetStringList(_key, Text_Field_GetItemKey, Text_Field_GetItem);
		Text_Field_Potion_N = GDEDataManager.GetStringList(_key, Text_Field_Potion_NKey, Text_Field_Potion_N);
		Text_Field_Potion_P = GDEDataManager.GetStringList(_key, Text_Field_Potion_PKey, Text_Field_Potion_P);
		Text_Character = GDEDataManager.GetStringList(_key, Text_CharacterKey, Text_Character);
		Text_PharosLeader = GDEDataManager.GetStringList(_key, Text_PharosLeaderKey, Text_PharosLeader);
		CampSD_Path = ModInfo.GetSpriteListPath(_key, CampSDKey, CampSD_Path);
		VFXChangeSkill = GDEDataManager.GetCustomList(_key, VFXChangeSkillKey, VFXChangeSkill);
	}

	public GDECharacter_SkinData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDECharacter_SkinData obj = new GDECharacter_SkinData(key)
		{
			SkinName = SkinName,
			SkinDesc = SkinDesc,
			UnlockString = UnlockString,
			LucySkinKey = LucySkinKey
		};
		GDEDataManager.Get(_key, out var _);
		obj.BattleChar_Path = BattleChar_Path;
		obj.FaceOriginChar_Path = FaceOriginChar_Path;
		obj.FaceSmallChar_Path = FaceSmallChar_Path;
		obj.FaceSprite_Path = FaceSprite_Path;
		obj.Face_SmallButton_Path = Face_SmallButton_Path;
		obj.Face_BigButton_Path = Face_BigButton_Path;
		obj.Face_CharSelect_Path = Face_CharSelect_Path;
		obj.Character = Character;
		obj.OnlySkinSkill = OnlySkinSkill;
		obj.SkinType = SkinType;
		obj.Text_Battle_Idle = new List<string>(Text_Battle_Idle);
		obj.Set_Text_Battle_Idle();
		obj.Text_Battle_ND = new List<string>(Text_Battle_ND);
		obj.Set_Text_Battle_ND();
		obj.Text_Battle_AllyND = new List<string>(Text_Battle_AllyND);
		obj.Set_Text_Battle_AllyND();
		obj.Text_Battle_Kill = new List<string>(Text_Battle_Kill);
		obj.Set_Text_Battle_Kill();
		obj.Text_Battle_Start = new List<string>(Text_Battle_Start);
		obj.Set_Text_Battle_Start();
		obj.Text_Battle_Cri = new List<string>(Text_Battle_Cri);
		obj.Set_Text_Battle_Cri();
		obj.Text_Battle_Healed = new List<string>(Text_Battle_Healed);
		obj.Set_Text_Battle_Healed();
		obj.Text_Field_Idle = new List<string>(Text_Field_Idle);
		obj.Set_Text_Field_Idle();
		obj.Text_Field_GetItem = new List<string>(Text_Field_GetItem);
		obj.Set_Text_Field_GetItem();
		obj.Text_Field_Potion_N = new List<string>(Text_Field_Potion_N);
		obj.Set_Text_Field_Potion_N();
		obj.Text_Field_Potion_P = new List<string>(Text_Field_Potion_P);
		obj.Set_Text_Field_Potion_P();
		obj.Text_Character = new List<string>(Text_Character);
		obj.Set_Text_Character();
		obj.Text_PharosLeader = new List<string>(Text_PharosLeader);
		obj.Set_Text_PharosLeader();
		obj.CampSD_Path = CampSD_Path;
		obj.VFXChangeSkill = new List<GDEVFXSkillData>(VFXChangeSkill);
		obj.Set_VFXChangeSkill();
		return obj;
	}

	public GDECharacter_SkinData DeepClone()
	{
		GDECharacter_SkinData gDECharacter_SkinData = ShallowClone();
		gDECharacter_SkinData.Character = Character.DeepClone();
		gDECharacter_SkinData.OnlySkinSkill = OnlySkinSkill.DeepClone();
		gDECharacter_SkinData.SkinType = SkinType.DeepClone();
		gDECharacter_SkinData.VFXChangeSkill = new List<GDEVFXSkillData>();
		if (VFXChangeSkill != null)
		{
			foreach (GDEVFXSkillData item in VFXChangeSkill)
			{
				gDECharacter_SkinData.VFXChangeSkill.Add(item.DeepClone());
			}
		}
		gDECharacter_SkinData.Set_VFXChangeSkill();
		return gDECharacter_SkinData;
	}

	public void Reset_SkinName()
	{
		GDEDataManager.ResetToDefault(_key, SkinNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SkinNameKey, out _SkinName, _key);
	}

	public void Reset_SkinDesc()
	{
		GDEDataManager.ResetToDefault(_key, SkinDescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SkinDescKey, out _SkinDesc, _key);
	}

	public void Reset_UnlockString()
	{
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(UnlockStringKey, out _UnlockString, _key);
	}

	public void Reset_LucySkinKey()
	{
		GDEDataManager.ResetToDefault(_key, LucySkinKeyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(LucySkinKeyKey, out _LucySkinKey, _key);
	}

	public void Reset_BattleChar()
	{
		GDEDataManager.ResetToDefault(_key, BattleCharKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(BattleCharKey, out _BattleChar, _key);
	}

	public void Reset_FaceOriginChar()
	{
		GDEDataManager.ResetToDefault(_key, FaceOriginCharKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(FaceOriginCharKey, out _FaceOriginChar, _key);
	}

	public void Reset_FaceSmallChar()
	{
		GDEDataManager.ResetToDefault(_key, FaceSmallCharKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetGameObject(FaceSmallCharKey, out _FaceSmallChar, _key);
	}

	public void Reset_FaceSprite()
	{
		GDEDataManager.ResetToDefault(_key, FaceSpriteKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(FaceSpriteKey, out _FaceSprite, _key);
	}

	public void Reset_Face_SmallButton()
	{
		GDEDataManager.ResetToDefault(_key, Face_SmallButtonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_SmallButtonKey, out _Face_SmallButton, _key);
	}

	public void Reset_Face_BigButton()
	{
		GDEDataManager.ResetToDefault(_key, Face_BigButtonKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_BigButtonKey, out _Face_BigButton, _key);
	}

	public void Reset_Face_CharSelect()
	{
		GDEDataManager.ResetToDefault(_key, Face_CharSelectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_CharSelectKey, out _Face_CharSelect, _key);
	}

	public void Reset_Text_Battle_Idle()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_IdleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_IdleKey, out Text_Battle_Idle, _key);
	}

	public void Reset_Text_Battle_ND()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_NDKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_NDKey, out Text_Battle_ND, _key);
	}

	public void Reset_Text_Battle_AllyND()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_AllyNDKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_AllyNDKey, out Text_Battle_AllyND, _key);
	}

	public void Reset_Text_Battle_Kill()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_KillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_KillKey, out Text_Battle_Kill, _key);
	}

	public void Reset_Text_Battle_Start()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_StartKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_StartKey, out Text_Battle_Start, _key);
	}

	public void Reset_Text_Battle_Cri()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_CriKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_CriKey, out Text_Battle_Cri, _key);
	}

	public void Reset_Text_Battle_Healed()
	{
		GDEDataManager.ResetToDefault(_key, Text_Battle_HealedKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Battle_HealedKey, out Text_Battle_Healed, _key);
	}

	public void Reset_Text_Field_Idle()
	{
		GDEDataManager.ResetToDefault(_key, Text_Field_IdleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Field_IdleKey, out Text_Field_Idle, _key);
	}

	public void Reset_Text_Field_GetItem()
	{
		GDEDataManager.ResetToDefault(_key, Text_Field_GetItemKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Field_GetItemKey, out Text_Field_GetItem, _key);
	}

	public void Reset_Text_Field_Potion_N()
	{
		GDEDataManager.ResetToDefault(_key, Text_Field_Potion_NKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Field_Potion_NKey, out Text_Field_Potion_N, _key);
	}

	public void Reset_Text_Field_Potion_P()
	{
		GDEDataManager.ResetToDefault(_key, Text_Field_Potion_PKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_Field_Potion_PKey, out Text_Field_Potion_P, _key);
	}

	public void Reset_Text_Character()
	{
		GDEDataManager.ResetToDefault(_key, Text_CharacterKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_CharacterKey, out Text_Character, _key);
	}

	public void Reset_Text_PharosLeader()
	{
		GDEDataManager.ResetToDefault(_key, Text_PharosLeaderKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_PharosLeaderKey, out Text_PharosLeader, _key);
	}

	public void Reset_CampSD()
	{
		GDEDataManager.ResetToDefault(_key, CampSDKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSpriteList(CampSDKey, out _CampSD, _key);
	}

	public void Reset_Character()
	{
		GDEDataManager.ResetToDefault(_key, CharacterKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CharacterKey, out var value);
		_Character = new GDECharacterData(value);
		Character.ResetAll();
	}

	public void Reset_OnlySkinSkill()
	{
		GDEDataManager.ResetToDefault(_key, OnlySkinSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(OnlySkinSkillKey, out var value);
		_OnlySkinSkill = new GDESkillData(value);
		OnlySkinSkill.ResetAll();
	}

	public void Reset_SkinType()
	{
		GDEDataManager.ResetToDefault(_key, SkinTypeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SkinTypeKey, out var value);
		_SkinType = new GDECharacter_SkinTypeData(value);
		SkinType.ResetAll();
	}

	public void Reset_VFXChangeSkill()
	{
		GDEDataManager.ResetToDefault(_key, VFXChangeSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(VFXChangeSkillKey, out VFXChangeSkill);
		VFXChangeSkill = GDEDataManager.GetCustomList(_key, VFXChangeSkillKey, VFXChangeSkill);
		VFXChangeSkill.ForEach(delegate(GDEVFXSkillData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, CharacterKey);
		GDEDataManager.ResetToDefault(_key, SkinNameKey);
		GDEDataManager.ResetToDefault(_key, CampSDKey);
		GDEDataManager.ResetToDefault(_key, BattleCharKey);
		GDEDataManager.ResetToDefault(_key, FaceOriginCharKey);
		GDEDataManager.ResetToDefault(_key, FaceSmallCharKey);
		GDEDataManager.ResetToDefault(_key, FaceSpriteKey);
		GDEDataManager.ResetToDefault(_key, VFXChangeSkillKey);
		GDEDataManager.ResetToDefault(_key, SkinDescKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_IdleKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_NDKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_AllyNDKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_KillKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_StartKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_CriKey);
		GDEDataManager.ResetToDefault(_key, Text_Battle_HealedKey);
		GDEDataManager.ResetToDefault(_key, Text_Field_IdleKey);
		GDEDataManager.ResetToDefault(_key, Text_Field_GetItemKey);
		GDEDataManager.ResetToDefault(_key, Text_Field_Potion_NKey);
		GDEDataManager.ResetToDefault(_key, Text_Field_Potion_PKey);
		GDEDataManager.ResetToDefault(_key, Text_CharacterKey);
		GDEDataManager.ResetToDefault(_key, Text_PharosLeaderKey);
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.ResetToDefault(_key, LucySkinKeyKey);
		GDEDataManager.ResetToDefault(_key, OnlySkinSkillKey);
		GDEDataManager.ResetToDefault(_key, SkinTypeKey);
		GDEDataManager.ResetToDefault(_key, Face_SmallButtonKey);
		GDEDataManager.ResetToDefault(_key, Face_BigButtonKey);
		GDEDataManager.ResetToDefault(_key, Face_CharSelectKey);
		Reset_Character();
		Reset_OnlySkinSkill();
		Reset_SkinType();
		Reset_VFXChangeSkill();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
