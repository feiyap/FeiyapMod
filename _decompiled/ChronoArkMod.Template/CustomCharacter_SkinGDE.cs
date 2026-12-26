using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomCharacter_SkinGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Character = "null";

	private string _SkinName = "";

	private List<string> _CampSD = new List<string>();

	private string _BattleChar = "";

	private string _FaceOriginChar = "";

	private string _FaceSmallChar = "";

	private string _FaceSprite = "";

	private List<string> _VFXChangeSkill = new List<string>();

	private string _SkinDesc = "";

	private List<string> _Text_Battle_Idle = new List<string>();

	private List<string> _Text_Battle_ND = new List<string>();

	private List<string> _Text_Battle_AllyND = new List<string>();

	private List<string> _Text_Battle_Kill = new List<string>();

	private List<string> _Text_Battle_Start = new List<string>();

	private List<string> _Text_Battle_Cri = new List<string>();

	private List<string> _Text_Battle_Healed = new List<string>();

	private List<string> _Text_Field_Idle = new List<string>();

	private List<string> _Text_Field_GetItem = new List<string>();

	private List<string> _Text_Field_Potion_N = new List<string>();

	private List<string> _Text_Field_Potion_P = new List<string>();

	private List<string> _Text_Character = new List<string>();

	private List<string> _Text_PharosLeader = new List<string>();

	private string _UnlockString = "";

	private string _LucySkinKey = "";

	private string _OnlySkinSkill = "null";

	private string _SkinType = "null";

	private string _Face_SmallButton = "";

	private string _Face_BigButton = "";

	private string _Face_CharSelect = "";

	public string Character
	{
		get
		{
			gdata["Character"] = _Character;
			return _Character;
		}
		set
		{
			_Character = value;
			gdata["Character"] = value;
		}
	}

	public string SkinName
	{
		get
		{
			gdata["SkinName"] = _SkinName;
			return _SkinName;
		}
		set
		{
			_SkinName = value;
			gdata["SkinName"] = value;
		}
	}

	public List<string> CampSD
	{
		get
		{
			gdata["CampSD"] = _CampSD;
			return _CampSD;
		}
		set
		{
			_CampSD = value;
			gdata["CampSD"] = value;
		}
	}

	public string BattleChar
	{
		get
		{
			gdata["BattleChar"] = _BattleChar;
			return _BattleChar;
		}
		set
		{
			_BattleChar = value;
			gdata["BattleChar"] = value;
		}
	}

	public string FaceOriginChar
	{
		get
		{
			gdata["FaceOriginChar"] = _FaceOriginChar;
			return _FaceOriginChar;
		}
		set
		{
			_FaceOriginChar = value;
			gdata["FaceOriginChar"] = value;
		}
	}

	public string FaceSmallChar
	{
		get
		{
			gdata["FaceSmallChar"] = _FaceSmallChar;
			return _FaceSmallChar;
		}
		set
		{
			_FaceSmallChar = value;
			gdata["FaceSmallChar"] = value;
		}
	}

	public string FaceSprite
	{
		get
		{
			gdata["FaceSprite"] = _FaceSprite;
			return _FaceSprite;
		}
		set
		{
			_FaceSprite = value;
			gdata["FaceSprite"] = value;
		}
	}

	public List<string> VFXChangeSkill
	{
		get
		{
			gdata["VFXChangeSkill"] = _VFXChangeSkill;
			return _VFXChangeSkill;
		}
		set
		{
			_VFXChangeSkill = value;
			gdata["VFXChangeSkill"] = value;
		}
	}

	public string SkinDesc
	{
		get
		{
			gdata["SkinDesc"] = _SkinDesc;
			return _SkinDesc;
		}
		set
		{
			_SkinDesc = value;
			gdata["SkinDesc"] = value;
		}
	}

	public List<string> Text_Battle_Idle
	{
		get
		{
			gdata["Text_Battle_Idle"] = _Text_Battle_Idle;
			return _Text_Battle_Idle;
		}
		set
		{
			_Text_Battle_Idle = value;
			gdata["Text_Battle_Idle"] = value;
		}
	}

	public List<string> Text_Battle_ND
	{
		get
		{
			gdata["Text_Battle_ND"] = _Text_Battle_ND;
			return _Text_Battle_ND;
		}
		set
		{
			_Text_Battle_ND = value;
			gdata["Text_Battle_ND"] = value;
		}
	}

	public List<string> Text_Battle_AllyND
	{
		get
		{
			gdata["Text_Battle_AllyND"] = _Text_Battle_AllyND;
			return _Text_Battle_AllyND;
		}
		set
		{
			_Text_Battle_AllyND = value;
			gdata["Text_Battle_AllyND"] = value;
		}
	}

	public List<string> Text_Battle_Kill
	{
		get
		{
			gdata["Text_Battle_Kill"] = _Text_Battle_Kill;
			return _Text_Battle_Kill;
		}
		set
		{
			_Text_Battle_Kill = value;
			gdata["Text_Battle_Kill"] = value;
		}
	}

	public List<string> Text_Battle_Start
	{
		get
		{
			gdata["Text_Battle_Start"] = _Text_Battle_Start;
			return _Text_Battle_Start;
		}
		set
		{
			_Text_Battle_Start = value;
			gdata["Text_Battle_Start"] = value;
		}
	}

	public List<string> Text_Battle_Cri
	{
		get
		{
			gdata["Text_Battle_Cri"] = _Text_Battle_Cri;
			return _Text_Battle_Cri;
		}
		set
		{
			_Text_Battle_Cri = value;
			gdata["Text_Battle_Cri"] = value;
		}
	}

	public List<string> Text_Battle_Healed
	{
		get
		{
			gdata["Text_Battle_Healed"] = _Text_Battle_Healed;
			return _Text_Battle_Healed;
		}
		set
		{
			_Text_Battle_Healed = value;
			gdata["Text_Battle_Healed"] = value;
		}
	}

	public List<string> Text_Field_Idle
	{
		get
		{
			gdata["Text_Field_Idle"] = _Text_Field_Idle;
			return _Text_Field_Idle;
		}
		set
		{
			_Text_Field_Idle = value;
			gdata["Text_Field_Idle"] = value;
		}
	}

	public List<string> Text_Field_GetItem
	{
		get
		{
			gdata["Text_Field_GetItem"] = _Text_Field_GetItem;
			return _Text_Field_GetItem;
		}
		set
		{
			_Text_Field_GetItem = value;
			gdata["Text_Field_GetItem"] = value;
		}
	}

	public List<string> Text_Field_Potion_N
	{
		get
		{
			gdata["Text_Field_Potion_N"] = _Text_Field_Potion_N;
			return _Text_Field_Potion_N;
		}
		set
		{
			_Text_Field_Potion_N = value;
			gdata["Text_Field_Potion_N"] = value;
		}
	}

	public List<string> Text_Field_Potion_P
	{
		get
		{
			gdata["Text_Field_Potion_P"] = _Text_Field_Potion_P;
			return _Text_Field_Potion_P;
		}
		set
		{
			_Text_Field_Potion_P = value;
			gdata["Text_Field_Potion_P"] = value;
		}
	}

	public List<string> Text_Character
	{
		get
		{
			gdata["Text_Character"] = _Text_Character;
			return _Text_Character;
		}
		set
		{
			_Text_Character = value;
			gdata["Text_Character"] = value;
		}
	}

	public List<string> Text_PharosLeader
	{
		get
		{
			gdata["Text_PharosLeader"] = _Text_PharosLeader;
			return _Text_PharosLeader;
		}
		set
		{
			_Text_PharosLeader = value;
			gdata["Text_PharosLeader"] = value;
		}
	}

	public string UnlockString
	{
		get
		{
			gdata["UnlockString"] = _UnlockString;
			return _UnlockString;
		}
		set
		{
			_UnlockString = value;
			gdata["UnlockString"] = value;
		}
	}

	public string LucySkinKey
	{
		get
		{
			gdata["LucySkinKey"] = _LucySkinKey;
			return _LucySkinKey;
		}
		set
		{
			_LucySkinKey = value;
			gdata["LucySkinKey"] = value;
		}
	}

	public string OnlySkinSkill
	{
		get
		{
			gdata["OnlySkinSkill"] = _OnlySkinSkill;
			return _OnlySkinSkill;
		}
		set
		{
			_OnlySkinSkill = value;
			gdata["OnlySkinSkill"] = value;
		}
	}

	public string SkinType
	{
		get
		{
			gdata["SkinType"] = _SkinType;
			return _SkinType;
		}
		set
		{
			_SkinType = value;
			gdata["SkinType"] = value;
		}
	}

	public string Face_SmallButton
	{
		get
		{
			gdata["Face_SmallButton"] = _Face_SmallButton;
			return _Face_SmallButton;
		}
		set
		{
			_Face_SmallButton = value;
			gdata["Face_SmallButton"] = value;
		}
	}

	public string Face_BigButton
	{
		get
		{
			gdata["Face_BigButton"] = _Face_BigButton;
			return _Face_BigButton;
		}
		set
		{
			_Face_BigButton = value;
			gdata["Face_BigButton"] = value;
		}
	}

	public string Face_CharSelect
	{
		get
		{
			gdata["Face_CharSelect"] = _Face_CharSelect;
			return _Face_CharSelect;
		}
		set
		{
			_Face_CharSelect = value;
			gdata["Face_CharSelect"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Character_Skin";
	}
}
