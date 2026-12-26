using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDECharacterData : IGDEData
{
	private static string SchemaName = "Character";

	private static string LockKey = "Lock";

	private bool _Lock;

	private static string OffKey = "Off";

	private bool _Off;

	private static string PassiveUnlockLV1Key = "PassiveUnlockLV1";

	private bool _PassiveUnlockLV1;

	private static string CanFriendShipKey = "CanFriendShip";

	private bool _CanFriendShip;

	private static string StatView_AtkKey = "StatView_Atk";

	private int _StatView_Atk;

	private static string StatView_SupKey = "StatView_Sup";

	private int _StatView_Sup;

	private static string StatView_DefKey = "StatView_Def";

	private int _StatView_Def;

	private static string StatView_DotKey = "StatView_Dot";

	private int _StatView_Dot;

	private static string StatView_CCKey = "StatView_CC";

	private int _StatView_CC;

	private static string StatView_DebuffKey = "StatView_Debuff";

	private int _StatView_Debuff;

	private static string StatView_DifficultKey = "StatView_Difficult";

	private int _StatView_Difficult;

	private static string StatView_HealKey = "StatView_Heal";

	private int _StatView_Heal;

	private static string GenderKey = "Gender";

	private int _Gender;

	private static string nameKey = "name";

	private string _name;

	private static string PassiveClassNameKey = "PassiveClassName";

	private string _PassiveClassName;

	private static string PassiveNameKey = "PassiveName";

	private string _PassiveName;

	private static string PassiveDesKey = "PassiveDes";

	private string _PassiveDes;

	private static string SelectInfoKey = "SelectInfo";

	private string _SelectInfo;

	private static string NameAfter1Key = "NameAfter1";

	private string _NameAfter1;

	private static string NameAfter2Key = "NameAfter2";

	private string _NameAfter2;

	private static string UnlockStringKey = "UnlockString";

	private string _UnlockString;

	private static string Dialogue_NomalGiftTalkKey = "Dialogue_NomalGiftTalk";

	private string _Dialogue_NomalGiftTalk;

	private static string CampSelectWordKey = "CampSelectWord";

	private string _CampSelectWord;

	private static string Dialogue_LastStoryKey = "Dialogue_LastStory";

	private string _Dialogue_LastStory;

	private static string Text_MasterTargetKey = "Text_MasterTarget";

	private string _Text_MasterTarget;

	private static string Dialogue_FinalKey = "Dialogue_Final";

	private string _Dialogue_Final;

	private static string SkinDescKey = "SkinDesc";

	private string _SkinDesc;

	private static string MAXHPKey = "MAXHP";

	private Vector2 _MAXHP;

	private static string ATKKey = "ATK";

	private Vector2 _ATK;

	private static string DEFKey = "DEF";

	private Vector2 _DEF;

	private static string CRIKey = "CRI";

	private Vector2 _CRI;

	private static string DODGEKey = "DODGE";

	private Vector2 _DODGE;

	private static string HITKey = "HIT";

	private Vector2 _HIT;

	private static string HIT_DOTKey = "HIT_DOT";

	private Vector2 _HIT_DOT;

	private static string REGKey = "REG";

	private Vector2 _REG;

	private static string RES_CCKey = "RES_CC";

	private Vector2 _RES_CC;

	private static string RES_DEBUFFKey = "RES_DEBUFF";

	private Vector2 _RES_DEBUFF;

	private static string HIT_CCKey = "HIT_CC";

	private Vector2 _HIT_CC;

	private static string HIT_DEBUFFKey = "HIT_DEBUFF";

	private Vector2 _HIT_DEBUFF;

	private static string RES_DOTKey = "RES_DOT";

	private Vector2 _RES_DOT;

	private static string BattleCharKey = "BattleChar";

	private GameObject _BattleChar;

	public string BattleChar_Path;

	private static string FaceOriginCharKey = "FaceOriginChar";

	private GameObject _FaceOriginChar;

	public string FaceOriginChar_Path;

	private static string FaceSmallCharKey = "FaceSmallChar";

	private GameObject _FaceSmallChar;

	public string FaceSmallChar_Path;

	private static string Illust_NoGlassKey = "Illust_NoGlass";

	private Sprite _Illust_NoGlass;

	public string Illust_NoGlass_Path;

	private static string faceKey = "face";

	private Sprite _face;

	public string face_Path;

	private static string PassiveIconKey = "PassiveIcon";

	private Sprite _PassiveIcon;

	public string PassiveIcon_Path;

	private static string Face_NoGlassKey = "Face_NoGlass";

	private Sprite _Face_NoGlass;

	public string Face_NoGlass_Path;

	private static string CollectionSprite_CoverKey = "CollectionSprite_Cover";

	private Sprite _CollectionSprite_Cover;

	public string CollectionSprite_Cover_Path;

	private static string CollectionSprite_SkillFaceKey = "CollectionSprite_SkillFace";

	private Sprite _CollectionSprite_SkillFace;

	public string CollectionSprite_SkillFace_Path;

	private static string FriendShipSpriteKey = "FriendShipSprite";

	private Sprite _FriendShipSprite;

	public string FriendShipSprite_Path;

	private static string Face_SmallButtonKey = "Face_SmallButton";

	private Sprite _Face_SmallButton;

	public string Face_SmallButton_Path;

	private static string Face_BigButtonKey = "Face_BigButton";

	private Sprite _Face_BigButton;

	public string Face_BigButton_Path;

	private static string Face_SmallButton_NGKey = "Face_SmallButton_NG";

	private Sprite _Face_SmallButton_NG;

	public string Face_SmallButton_NG_Path;

	private static string Face_BigButton_NGKey = "Face_BigButton_NG";

	private Sprite _Face_BigButton_NG;

	public string Face_BigButton_NG_Path;

	private static string Face_CharSelectKey = "Face_CharSelect";

	private Sprite _Face_CharSelect;

	public string Face_CharSelect_Path;

	private static string Face_CharSelect_NGKey = "Face_CharSelect_NG";

	private Sprite _Face_CharSelect_NG;

	public string Face_CharSelect_NG_Path;

	private static string RoleKey = "Role";

	private GDECharRoleData _Role;

	private static string FirstSkillKey = "FirstSkill";

	private GDESkillData _FirstSkill;

	private static string FixedBasicSkillKey = "FixedBasicSkill";

	private GDESkillData _FixedBasicSkill;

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

	private static string Dialogue_GoodGiftTalksKey = "Dialogue_GoodGiftTalks";

	public List<string> Dialogue_GoodGiftTalks;

	private static string Dialogue_FriendShipLVTalksKey = "Dialogue_FriendShipLVTalks";

	public List<string> Dialogue_FriendShipLVTalks;

	private static string Dialogue_TrueEndKey = "Dialogue_TrueEnd";

	public List<string> Dialogue_TrueEnd;

	private static string Text_WitchKey = "Text_Witch";

	public List<string> Text_Witch;

	private static string CampSDKey = "CampSD";

	public List<string> CampSD_Path = new List<string>();

	private List<Sprite> _CampSD;

	private static string SkillsKey = "Skills";

	public List<GDESkillData> Skills;

	private static string GoodGiftKey = "GoodGift";

	public List<GDEItem_FriendshipData> GoodGift;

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

	public bool Off
	{
		get
		{
			return _Off;
		}
		set
		{
			if (_Off != value)
			{
				_Off = value;
				GDEDataManager.SetBool(_key, OffKey, _Off);
			}
		}
	}

	public bool PassiveUnlockLV1
	{
		get
		{
			return _PassiveUnlockLV1;
		}
		set
		{
			if (_PassiveUnlockLV1 != value)
			{
				_PassiveUnlockLV1 = value;
				GDEDataManager.SetBool(_key, PassiveUnlockLV1Key, _PassiveUnlockLV1);
			}
		}
	}

	public bool CanFriendShip
	{
		get
		{
			return _CanFriendShip;
		}
		set
		{
			if (_CanFriendShip != value)
			{
				_CanFriendShip = value;
				GDEDataManager.SetBool(_key, CanFriendShipKey, _CanFriendShip);
			}
		}
	}

	public int StatView_Atk
	{
		get
		{
			return _StatView_Atk;
		}
		set
		{
			if (_StatView_Atk != value)
			{
				_StatView_Atk = value;
				GDEDataManager.SetInt(_key, StatView_AtkKey, _StatView_Atk);
			}
		}
	}

	public int StatView_Sup
	{
		get
		{
			return _StatView_Sup;
		}
		set
		{
			if (_StatView_Sup != value)
			{
				_StatView_Sup = value;
				GDEDataManager.SetInt(_key, StatView_SupKey, _StatView_Sup);
			}
		}
	}

	public int StatView_Def
	{
		get
		{
			return _StatView_Def;
		}
		set
		{
			if (_StatView_Def != value)
			{
				_StatView_Def = value;
				GDEDataManager.SetInt(_key, StatView_DefKey, _StatView_Def);
			}
		}
	}

	public int StatView_Dot
	{
		get
		{
			return _StatView_Dot;
		}
		set
		{
			if (_StatView_Dot != value)
			{
				_StatView_Dot = value;
				GDEDataManager.SetInt(_key, StatView_DotKey, _StatView_Dot);
			}
		}
	}

	public int StatView_CC
	{
		get
		{
			return _StatView_CC;
		}
		set
		{
			if (_StatView_CC != value)
			{
				_StatView_CC = value;
				GDEDataManager.SetInt(_key, StatView_CCKey, _StatView_CC);
			}
		}
	}

	public int StatView_Debuff
	{
		get
		{
			return _StatView_Debuff;
		}
		set
		{
			if (_StatView_Debuff != value)
			{
				_StatView_Debuff = value;
				GDEDataManager.SetInt(_key, StatView_DebuffKey, _StatView_Debuff);
			}
		}
	}

	public int StatView_Difficult
	{
		get
		{
			return _StatView_Difficult;
		}
		set
		{
			if (_StatView_Difficult != value)
			{
				_StatView_Difficult = value;
				GDEDataManager.SetInt(_key, StatView_DifficultKey, _StatView_Difficult);
			}
		}
	}

	public int StatView_Heal
	{
		get
		{
			return _StatView_Heal;
		}
		set
		{
			if (_StatView_Heal != value)
			{
				_StatView_Heal = value;
				GDEDataManager.SetInt(_key, StatView_HealKey, _StatView_Heal);
			}
		}
	}

	public int Gender
	{
		get
		{
			return _Gender;
		}
		set
		{
			if (_Gender != value)
			{
				_Gender = value;
				GDEDataManager.SetInt(_key, GenderKey, _Gender);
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

	public string PassiveClassName
	{
		get
		{
			return _PassiveClassName;
		}
		set
		{
			if (_PassiveClassName != value)
			{
				_PassiveClassName = value;
				GDEDataManager.SetString(_key, PassiveClassNameKey, _PassiveClassName);
			}
		}
	}

	public string PassiveName
	{
		get
		{
			return _PassiveName;
		}
		set
		{
			if (_PassiveName != value)
			{
				_PassiveName = value;
				GDEDataManager.SetString(_key, PassiveNameKey, _PassiveName);
			}
		}
	}

	public string PassiveDes
	{
		get
		{
			return _PassiveDes;
		}
		set
		{
			if (_PassiveDes != value)
			{
				_PassiveDes = value;
				GDEDataManager.SetString(_key, PassiveDesKey, _PassiveDes);
			}
		}
	}

	public string SelectInfo
	{
		get
		{
			return _SelectInfo;
		}
		set
		{
			if (_SelectInfo != value)
			{
				_SelectInfo = value;
				GDEDataManager.SetString(_key, SelectInfoKey, _SelectInfo);
			}
		}
	}

	public string NameAfter1
	{
		get
		{
			return _NameAfter1;
		}
		set
		{
			if (_NameAfter1 != value)
			{
				_NameAfter1 = value;
				GDEDataManager.SetString(_key, NameAfter1Key, _NameAfter1);
			}
		}
	}

	public string NameAfter2
	{
		get
		{
			return _NameAfter2;
		}
		set
		{
			if (_NameAfter2 != value)
			{
				_NameAfter2 = value;
				GDEDataManager.SetString(_key, NameAfter2Key, _NameAfter2);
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

	public string Dialogue_NomalGiftTalk
	{
		get
		{
			return _Dialogue_NomalGiftTalk;
		}
		set
		{
			if (_Dialogue_NomalGiftTalk != value)
			{
				_Dialogue_NomalGiftTalk = value;
				GDEDataManager.SetString(_key, Dialogue_NomalGiftTalkKey, _Dialogue_NomalGiftTalk);
			}
		}
	}

	public string CampSelectWord
	{
		get
		{
			return _CampSelectWord;
		}
		set
		{
			if (_CampSelectWord != value)
			{
				_CampSelectWord = value;
				GDEDataManager.SetString(_key, CampSelectWordKey, _CampSelectWord);
			}
		}
	}

	public string Dialogue_LastStory
	{
		get
		{
			return _Dialogue_LastStory;
		}
		set
		{
			if (_Dialogue_LastStory != value)
			{
				_Dialogue_LastStory = value;
				GDEDataManager.SetString(_key, Dialogue_LastStoryKey, _Dialogue_LastStory);
			}
		}
	}

	public string Text_MasterTarget
	{
		get
		{
			return _Text_MasterTarget;
		}
		set
		{
			if (_Text_MasterTarget != value)
			{
				_Text_MasterTarget = value;
				GDEDataManager.SetString(_key, Text_MasterTargetKey, _Text_MasterTarget);
			}
		}
	}

	public string Dialogue_Final
	{
		get
		{
			return _Dialogue_Final;
		}
		set
		{
			if (_Dialogue_Final != value)
			{
				_Dialogue_Final = value;
				GDEDataManager.SetString(_key, Dialogue_FinalKey, _Dialogue_Final);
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

	public Vector2 MAXHP
	{
		get
		{
			return _MAXHP;
		}
		set
		{
			if (_MAXHP != value)
			{
				_MAXHP = value;
				GDEDataManager.SetVector2(_key, MAXHPKey, _MAXHP);
			}
		}
	}

	public Vector2 ATK
	{
		get
		{
			return _ATK;
		}
		set
		{
			if (_ATK != value)
			{
				_ATK = value;
				GDEDataManager.SetVector2(_key, ATKKey, _ATK);
			}
		}
	}

	public Vector2 DEF
	{
		get
		{
			return _DEF;
		}
		set
		{
			if (_DEF != value)
			{
				_DEF = value;
				GDEDataManager.SetVector2(_key, DEFKey, _DEF);
			}
		}
	}

	public Vector2 CRI
	{
		get
		{
			return _CRI;
		}
		set
		{
			if (_CRI != value)
			{
				_CRI = value;
				GDEDataManager.SetVector2(_key, CRIKey, _CRI);
			}
		}
	}

	public Vector2 DODGE
	{
		get
		{
			return _DODGE;
		}
		set
		{
			if (_DODGE != value)
			{
				_DODGE = value;
				GDEDataManager.SetVector2(_key, DODGEKey, _DODGE);
			}
		}
	}

	public Vector2 HIT
	{
		get
		{
			return _HIT;
		}
		set
		{
			if (_HIT != value)
			{
				_HIT = value;
				GDEDataManager.SetVector2(_key, HITKey, _HIT);
			}
		}
	}

	public Vector2 HIT_DOT
	{
		get
		{
			return _HIT_DOT;
		}
		set
		{
			if (_HIT_DOT != value)
			{
				_HIT_DOT = value;
				GDEDataManager.SetVector2(_key, HIT_DOTKey, _HIT_DOT);
			}
		}
	}

	public Vector2 REG
	{
		get
		{
			return _REG;
		}
		set
		{
			if (_REG != value)
			{
				_REG = value;
				GDEDataManager.SetVector2(_key, REGKey, _REG);
			}
		}
	}

	public Vector2 RES_CC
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
				GDEDataManager.SetVector2(_key, RES_CCKey, _RES_CC);
			}
		}
	}

	public Vector2 RES_DEBUFF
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
				GDEDataManager.SetVector2(_key, RES_DEBUFFKey, _RES_DEBUFF);
			}
		}
	}

	public Vector2 HIT_CC
	{
		get
		{
			return _HIT_CC;
		}
		set
		{
			if (_HIT_CC != value)
			{
				_HIT_CC = value;
				GDEDataManager.SetVector2(_key, HIT_CCKey, _HIT_CC);
			}
		}
	}

	public Vector2 HIT_DEBUFF
	{
		get
		{
			return _HIT_DEBUFF;
		}
		set
		{
			if (_HIT_DEBUFF != value)
			{
				_HIT_DEBUFF = value;
				GDEDataManager.SetVector2(_key, HIT_DEBUFFKey, _HIT_DEBUFF);
			}
		}
	}

	public Vector2 RES_DOT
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
				GDEDataManager.SetVector2(_key, RES_DOTKey, _RES_DOT);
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

	private Sprite Illust_NoGlass
	{
		get
		{
			return null;
		}
		set
		{
			if (_Illust_NoGlass != value)
			{
				_Illust_NoGlass = value;
			}
		}
	}

	private Sprite face
	{
		get
		{
			return null;
		}
		set
		{
			if (_face != value)
			{
				_face = value;
			}
		}
	}

	private Sprite PassiveIcon
	{
		get
		{
			return null;
		}
		set
		{
			if (_PassiveIcon != value)
			{
				_PassiveIcon = value;
			}
		}
	}

	private Sprite Face_NoGlass
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_NoGlass != value)
			{
				_Face_NoGlass = value;
			}
		}
	}

	private Sprite CollectionSprite_Cover
	{
		get
		{
			return null;
		}
		set
		{
			if (_CollectionSprite_Cover != value)
			{
				_CollectionSprite_Cover = value;
			}
		}
	}

	private Sprite CollectionSprite_SkillFace
	{
		get
		{
			return null;
		}
		set
		{
			if (_CollectionSprite_SkillFace != value)
			{
				_CollectionSprite_SkillFace = value;
			}
		}
	}

	private Sprite FriendShipSprite
	{
		get
		{
			return null;
		}
		set
		{
			if (_FriendShipSprite != value)
			{
				_FriendShipSprite = value;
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

	private Sprite Face_SmallButton_NG
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_SmallButton_NG != value)
			{
				_Face_SmallButton_NG = value;
			}
		}
	}

	private Sprite Face_BigButton_NG
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_BigButton_NG != value)
			{
				_Face_BigButton_NG = value;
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

	private Sprite Face_CharSelect_NG
	{
		get
		{
			return null;
		}
		set
		{
			if (_Face_CharSelect_NG != value)
			{
				_Face_CharSelect_NG = value;
			}
		}
	}

	public GDECharRoleData Role
	{
		get
		{
			return _Role;
		}
		set
		{
			if (_Role != value)
			{
				_Role = value;
				GDEDataManager.SetCustom(_key, RoleKey, _Role);
			}
		}
	}

	public GDESkillData FirstSkill
	{
		get
		{
			return _FirstSkill;
		}
		set
		{
			if (_FirstSkill != value)
			{
				_FirstSkill = value;
				GDEDataManager.SetCustom(_key, FirstSkillKey, _FirstSkill);
			}
		}
	}

	public GDESkillData FixedBasicSkill
	{
		get
		{
			return _FixedBasicSkill;
		}
		set
		{
			if (_FixedBasicSkill != value)
			{
				_FixedBasicSkill = value;
				GDEDataManager.SetCustom(_key, FixedBasicSkillKey, _FixedBasicSkill);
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

	public void Set_Dialogue_GoodGiftTalks()
	{
		GDEDataManager.SetStringList(_key, Dialogue_GoodGiftTalksKey, Dialogue_GoodGiftTalks);
	}

	public void Set_Dialogue_FriendShipLVTalks()
	{
		GDEDataManager.SetStringList(_key, Dialogue_FriendShipLVTalksKey, Dialogue_FriendShipLVTalks);
	}

	public void Set_Dialogue_TrueEnd()
	{
		GDEDataManager.SetStringList(_key, Dialogue_TrueEndKey, Dialogue_TrueEnd);
	}

	public void Set_Text_Witch()
	{
		GDEDataManager.SetStringList(_key, Text_WitchKey, Text_Witch);
	}

	public void Set_Skills()
	{
		GDEDataManager.SetCustomList(_key, SkillsKey, Skills);
	}

	public void Set_GoodGift()
	{
		GDEDataManager.SetCustomList(_key, GoodGiftKey, GoodGift);
	}

	public GDECharacterData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Character");
		dictionary.Merge(true, Lock.ToGDEDict(LockKey));
		dictionary.Merge(true, Off.ToGDEDict(OffKey));
		dictionary.Merge(true, PassiveUnlockLV1.ToGDEDict(PassiveUnlockLV1Key));
		dictionary.Merge(true, CanFriendShip.ToGDEDict(CanFriendShipKey));
		dictionary.Merge(true, StatView_Atk.ToGDEDict(StatView_AtkKey));
		dictionary.Merge(true, StatView_Sup.ToGDEDict(StatView_SupKey));
		dictionary.Merge(true, StatView_Def.ToGDEDict(StatView_DefKey));
		dictionary.Merge(true, StatView_Dot.ToGDEDict(StatView_DotKey));
		dictionary.Merge(true, StatView_CC.ToGDEDict(StatView_CCKey));
		dictionary.Merge(true, StatView_Debuff.ToGDEDict(StatView_DebuffKey));
		dictionary.Merge(true, StatView_Difficult.ToGDEDict(StatView_DifficultKey));
		dictionary.Merge(true, StatView_Heal.ToGDEDict(StatView_HealKey));
		dictionary.Merge(true, Gender.ToGDEDict(GenderKey));
		dictionary.Merge(true, name.ToGDEDict(nameKey));
		dictionary.Merge(true, PassiveClassName.ToGDEDict(PassiveClassNameKey));
		dictionary.Merge(true, PassiveName.ToGDEDict(PassiveNameKey));
		dictionary.Merge(true, PassiveDes.ToGDEDict(PassiveDesKey));
		dictionary.Merge(true, SelectInfo.ToGDEDict(SelectInfoKey));
		dictionary.Merge(true, NameAfter1.ToGDEDict(NameAfter1Key));
		dictionary.Merge(true, NameAfter2.ToGDEDict(NameAfter2Key));
		dictionary.Merge(true, UnlockString.ToGDEDict(UnlockStringKey));
		dictionary.Merge(true, Dialogue_NomalGiftTalk.ToGDEDict(Dialogue_NomalGiftTalkKey));
		dictionary.Merge(true, CampSelectWord.ToGDEDict(CampSelectWordKey));
		dictionary.Merge(true, Dialogue_LastStory.ToGDEDict(Dialogue_LastStoryKey));
		dictionary.Merge(true, Text_MasterTarget.ToGDEDict(Text_MasterTargetKey));
		dictionary.Merge(true, Dialogue_Final.ToGDEDict(Dialogue_FinalKey));
		dictionary.Merge(true, SkinDesc.ToGDEDict(SkinDescKey));
		dictionary.Merge(true, MAXHP.ToGDEDict(MAXHPKey));
		dictionary.Merge(true, ATK.ToGDEDict(ATKKey));
		dictionary.Merge(true, DEF.ToGDEDict(DEFKey));
		dictionary.Merge(true, CRI.ToGDEDict(CRIKey));
		dictionary.Merge(true, DODGE.ToGDEDict(DODGEKey));
		dictionary.Merge(true, HIT.ToGDEDict(HITKey));
		dictionary.Merge(true, HIT_DOT.ToGDEDict(HIT_DOTKey));
		dictionary.Merge(true, REG.ToGDEDict(REGKey));
		dictionary.Merge(true, RES_CC.ToGDEDict(RES_CCKey));
		dictionary.Merge(true, RES_DEBUFF.ToGDEDict(RES_DEBUFFKey));
		dictionary.Merge(true, HIT_CC.ToGDEDict(HIT_CCKey));
		dictionary.Merge(true, HIT_DEBUFF.ToGDEDict(HIT_DEBUFFKey));
		dictionary.Merge(true, RES_DOT.ToGDEDict(RES_DOTKey));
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
		dictionary.Merge(true, Dialogue_GoodGiftTalks.ToGDEDict(Dialogue_GoodGiftTalksKey));
		dictionary.Merge(true, Dialogue_FriendShipLVTalks.ToGDEDict(Dialogue_FriendShipLVTalksKey));
		dictionary.Merge(true, Dialogue_TrueEnd.ToGDEDict(Dialogue_TrueEndKey));
		dictionary.Merge(true, Text_Witch.ToGDEDict(Text_WitchKey));
		dictionary.Merge(true, Role.ToGDEDict(RoleKey));
		dictionary.Merge(true, FirstSkill.ToGDEDict(FirstSkillKey));
		dictionary.Merge(true, FixedBasicSkill.ToGDEDict(FixedBasicSkillKey));
		dictionary.Merge(true, Skills.ToGDEDict(SkillsKey));
		dictionary.Merge(true, GoodGift.ToGDEDict(GoodGiftKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Role, rebuildKeyList);
		Role.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(FirstSkill, rebuildKeyList);
		FirstSkill.UpdateCustomItems(rebuildKeyList);
		GDEDataManager.UpdateItem(FixedBasicSkill, rebuildKeyList);
		FixedBasicSkill.UpdateCustomItems(rebuildKeyList);
		if (Skills != null)
		{
			for (int i = 0; i < Skills.Count; i++)
			{
				GDEDataManager.UpdateItem(Skills[i], rebuildKeyList);
				Skills[i].UpdateCustomItems(rebuildKeyList);
			}
		}
		if (GoodGift != null)
		{
			for (int j = 0; j < GoodGift.Count; j++)
			{
				GDEDataManager.UpdateItem(GoodGift[j], rebuildKeyList);
				GoodGift[j].UpdateCustomItems(rebuildKeyList);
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
		dict.TryGetBool(OffKey, out _Off, _key);
		dict.TryGetBool(PassiveUnlockLV1Key, out _PassiveUnlockLV1, _key);
		dict.TryGetBool(CanFriendShipKey, out _CanFriendShip, _key);
		dict.TryGetInt(StatView_AtkKey, out _StatView_Atk, _key);
		dict.TryGetInt(StatView_SupKey, out _StatView_Sup, _key);
		dict.TryGetInt(StatView_DefKey, out _StatView_Def, _key);
		dict.TryGetInt(StatView_DotKey, out _StatView_Dot, _key);
		dict.TryGetInt(StatView_CCKey, out _StatView_CC, _key);
		dict.TryGetInt(StatView_DebuffKey, out _StatView_Debuff, _key);
		dict.TryGetInt(StatView_DifficultKey, out _StatView_Difficult, _key);
		dict.TryGetInt(StatView_HealKey, out _StatView_Heal, _key);
		dict.TryGetInt(GenderKey, out _Gender, _key);
		dict.TryGetString(nameKey, out _name, _key);
		dict.TryGetString(PassiveClassNameKey, out _PassiveClassName, _key);
		dict.TryGetString(PassiveNameKey, out _PassiveName, _key);
		dict.TryGetString(PassiveDesKey, out _PassiveDes, _key);
		dict.TryGetString(SelectInfoKey, out _SelectInfo, _key);
		dict.TryGetString(NameAfter1Key, out _NameAfter1, _key);
		dict.TryGetString(NameAfter2Key, out _NameAfter2, _key);
		dict.TryGetString(UnlockStringKey, out _UnlockString, _key);
		dict.TryGetString(Dialogue_NomalGiftTalkKey, out _Dialogue_NomalGiftTalk, _key);
		dict.TryGetString(CampSelectWordKey, out _CampSelectWord, _key);
		dict.TryGetString(Dialogue_LastStoryKey, out _Dialogue_LastStory, _key);
		dict.TryGetString(Text_MasterTargetKey, out _Text_MasterTarget, _key);
		dict.TryGetString(Dialogue_FinalKey, out _Dialogue_Final, _key);
		dict.TryGetString(SkinDescKey, out _SkinDesc, _key);
		dict.TryGetVector2(MAXHPKey, out _MAXHP, _key);
		dict.TryGetVector2(ATKKey, out _ATK, _key);
		dict.TryGetVector2(DEFKey, out _DEF, _key);
		dict.TryGetVector2(CRIKey, out _CRI, _key);
		dict.TryGetVector2(DODGEKey, out _DODGE, _key);
		dict.TryGetVector2(HITKey, out _HIT, _key);
		dict.TryGetVector2(HIT_DOTKey, out _HIT_DOT, _key);
		dict.TryGetVector2(REGKey, out _REG, _key);
		dict.TryGetVector2(RES_CCKey, out _RES_CC, _key);
		dict.TryGetVector2(RES_DEBUFFKey, out _RES_DEBUFF, _key);
		dict.TryGetVector2(HIT_CCKey, out _HIT_CC, _key);
		dict.TryGetVector2(HIT_DEBUFFKey, out _HIT_DEBUFF, _key);
		dict.TryGetVector2(RES_DOTKey, out _RES_DOT, _key);
		dict.TryGetString(BattleCharKey, out BattleChar_Path);
		dict.TryGetString(FaceOriginCharKey, out FaceOriginChar_Path);
		dict.TryGetString(FaceSmallCharKey, out FaceSmallChar_Path);
		dict.TryGetString(Illust_NoGlassKey, out Illust_NoGlass_Path);
		dict.TryGetString(faceKey, out face_Path);
		dict.TryGetString(PassiveIconKey, out PassiveIcon_Path);
		dict.TryGetString(Face_NoGlassKey, out Face_NoGlass_Path);
		dict.TryGetString(CollectionSprite_CoverKey, out CollectionSprite_Cover_Path);
		dict.TryGetString(CollectionSprite_SkillFaceKey, out CollectionSprite_SkillFace_Path);
		dict.TryGetString(FriendShipSpriteKey, out FriendShipSprite_Path);
		dict.TryGetString(Face_SmallButtonKey, out Face_SmallButton_Path);
		dict.TryGetString(Face_BigButtonKey, out Face_BigButton_Path);
		dict.TryGetString(Face_SmallButton_NGKey, out Face_SmallButton_NG_Path);
		dict.TryGetString(Face_BigButton_NGKey, out Face_BigButton_NG_Path);
		dict.TryGetString(Face_CharSelectKey, out Face_CharSelect_Path);
		dict.TryGetString(Face_CharSelect_NGKey, out Face_CharSelect_NG_Path);
		dict.TryGetString(RoleKey, out var value);
		_Role = new GDECharRoleData(value);
		dict.TryGetString(FirstSkillKey, out value);
		_FirstSkill = new GDESkillData(value);
		dict.TryGetString(FixedBasicSkillKey, out value);
		_FixedBasicSkill = new GDESkillData(value);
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
		dict.TryGetStringList(Dialogue_GoodGiftTalksKey, out Dialogue_GoodGiftTalks);
		dict.TryGetStringList(Dialogue_FriendShipLVTalksKey, out Dialogue_FriendShipLVTalks);
		dict.TryGetStringList(Dialogue_TrueEndKey, out Dialogue_TrueEnd);
		dict.TryGetStringList(Text_WitchKey, out Text_Witch);
		dict.TryGetStringList(CampSDKey, out CampSD_Path);
		dict.TryGetCustomList(SkillsKey, out Skills);
		dict.TryGetCustomList(GoodGiftKey, out GoodGift);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Lock = GDEDataManager.GetBool(_key, LockKey, _Lock);
		_Off = GDEDataManager.GetBool(_key, OffKey, _Off);
		_PassiveUnlockLV1 = GDEDataManager.GetBool(_key, PassiveUnlockLV1Key, _PassiveUnlockLV1);
		_CanFriendShip = GDEDataManager.GetBool(_key, CanFriendShipKey, _CanFriendShip);
		_StatView_Atk = GDEDataManager.GetInt(_key, StatView_AtkKey, _StatView_Atk);
		_StatView_Sup = GDEDataManager.GetInt(_key, StatView_SupKey, _StatView_Sup);
		_StatView_Def = GDEDataManager.GetInt(_key, StatView_DefKey, _StatView_Def);
		_StatView_Dot = GDEDataManager.GetInt(_key, StatView_DotKey, _StatView_Dot);
		_StatView_CC = GDEDataManager.GetInt(_key, StatView_CCKey, _StatView_CC);
		_StatView_Debuff = GDEDataManager.GetInt(_key, StatView_DebuffKey, _StatView_Debuff);
		_StatView_Difficult = GDEDataManager.GetInt(_key, StatView_DifficultKey, _StatView_Difficult);
		_StatView_Heal = GDEDataManager.GetInt(_key, StatView_HealKey, _StatView_Heal);
		_Gender = GDEDataManager.GetInt(_key, GenderKey, _Gender);
		_name = GDEDataManager.GetString(_key, nameKey, _name);
		_PassiveClassName = GDEDataManager.GetString(_key, PassiveClassNameKey, _PassiveClassName);
		_PassiveName = GDEDataManager.GetString(_key, PassiveNameKey, _PassiveName);
		_PassiveDes = GDEDataManager.GetString(_key, PassiveDesKey, _PassiveDes);
		_SelectInfo = GDEDataManager.GetString(_key, SelectInfoKey, _SelectInfo);
		_NameAfter1 = GDEDataManager.GetString(_key, NameAfter1Key, _NameAfter1);
		_NameAfter2 = GDEDataManager.GetString(_key, NameAfter2Key, _NameAfter2);
		_UnlockString = GDEDataManager.GetString(_key, UnlockStringKey, _UnlockString);
		_Dialogue_NomalGiftTalk = GDEDataManager.GetString(_key, Dialogue_NomalGiftTalkKey, _Dialogue_NomalGiftTalk);
		_CampSelectWord = GDEDataManager.GetString(_key, CampSelectWordKey, _CampSelectWord);
		_Dialogue_LastStory = GDEDataManager.GetString(_key, Dialogue_LastStoryKey, _Dialogue_LastStory);
		_Text_MasterTarget = GDEDataManager.GetString(_key, Text_MasterTargetKey, _Text_MasterTarget);
		_Dialogue_Final = GDEDataManager.GetString(_key, Dialogue_FinalKey, _Dialogue_Final);
		_SkinDesc = GDEDataManager.GetString(_key, SkinDescKey, _SkinDesc);
		_MAXHP = GDEDataManager.GetVector2(_key, MAXHPKey, _MAXHP);
		_ATK = GDEDataManager.GetVector2(_key, ATKKey, _ATK);
		_DEF = GDEDataManager.GetVector2(_key, DEFKey, _DEF);
		_CRI = GDEDataManager.GetVector2(_key, CRIKey, _CRI);
		_DODGE = GDEDataManager.GetVector2(_key, DODGEKey, _DODGE);
		_HIT = GDEDataManager.GetVector2(_key, HITKey, _HIT);
		_HIT_DOT = GDEDataManager.GetVector2(_key, HIT_DOTKey, _HIT_DOT);
		_REG = GDEDataManager.GetVector2(_key, REGKey, _REG);
		_RES_CC = GDEDataManager.GetVector2(_key, RES_CCKey, _RES_CC);
		_RES_DEBUFF = GDEDataManager.GetVector2(_key, RES_DEBUFFKey, _RES_DEBUFF);
		_HIT_CC = GDEDataManager.GetVector2(_key, HIT_CCKey, _HIT_CC);
		_HIT_DEBUFF = GDEDataManager.GetVector2(_key, HIT_DEBUFFKey, _HIT_DEBUFF);
		_RES_DOT = GDEDataManager.GetVector2(_key, RES_DOTKey, _RES_DOT);
		BattleChar_Path = ModInfo.GetGameObjectPath(_key, BattleCharKey, BattleChar_Path);
		FaceOriginChar_Path = ModInfo.GetGameObjectPath(_key, FaceOriginCharKey, FaceOriginChar_Path);
		FaceSmallChar_Path = ModInfo.GetGameObjectPath(_key, FaceSmallCharKey, FaceSmallChar_Path);
		Illust_NoGlass_Path = ModInfo.GetSpritePath(_key, Illust_NoGlassKey, Illust_NoGlass_Path);
		face_Path = ModInfo.GetSpritePath(_key, faceKey, face_Path);
		PassiveIcon_Path = ModInfo.GetSpritePath(_key, PassiveIconKey, PassiveIcon_Path);
		Face_NoGlass_Path = ModInfo.GetSpritePath(_key, Face_NoGlassKey, Face_NoGlass_Path);
		CollectionSprite_Cover_Path = ModInfo.GetSpritePath(_key, CollectionSprite_CoverKey, CollectionSprite_Cover_Path);
		CollectionSprite_SkillFace_Path = ModInfo.GetSpritePath(_key, CollectionSprite_SkillFaceKey, CollectionSprite_SkillFace_Path);
		FriendShipSprite_Path = ModInfo.GetSpritePath(_key, FriendShipSpriteKey, FriendShipSprite_Path);
		Face_SmallButton_Path = ModInfo.GetSpritePath(_key, Face_SmallButtonKey, Face_SmallButton_Path);
		Face_BigButton_Path = ModInfo.GetSpritePath(_key, Face_BigButtonKey, Face_BigButton_Path);
		Face_SmallButton_NG_Path = ModInfo.GetSpritePath(_key, Face_SmallButton_NGKey, Face_SmallButton_NG_Path);
		Face_BigButton_NG_Path = ModInfo.GetSpritePath(_key, Face_BigButton_NGKey, Face_BigButton_NG_Path);
		Face_CharSelect_Path = ModInfo.GetSpritePath(_key, Face_CharSelectKey, Face_CharSelect_Path);
		Face_CharSelect_NG_Path = ModInfo.GetSpritePath(_key, Face_CharSelect_NGKey, Face_CharSelect_NG_Path);
		_Role = GDEDataManager.GetCustom(_key, RoleKey, _Role);
		_FirstSkill = GDEDataManager.GetCustom(_key, FirstSkillKey, _FirstSkill);
		_FixedBasicSkill = GDEDataManager.GetCustom(_key, FixedBasicSkillKey, _FixedBasicSkill);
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
		Dialogue_GoodGiftTalks = GDEDataManager.GetStringList(_key, Dialogue_GoodGiftTalksKey, Dialogue_GoodGiftTalks);
		Dialogue_FriendShipLVTalks = GDEDataManager.GetStringList(_key, Dialogue_FriendShipLVTalksKey, Dialogue_FriendShipLVTalks);
		Dialogue_TrueEnd = GDEDataManager.GetStringList(_key, Dialogue_TrueEndKey, Dialogue_TrueEnd);
		Text_Witch = GDEDataManager.GetStringList(_key, Text_WitchKey, Text_Witch);
		CampSD_Path = ModInfo.GetSpriteListPath(_key, CampSDKey, CampSD_Path);
		Skills = GDEDataManager.GetCustomList(_key, SkillsKey, Skills);
		GoodGift = GDEDataManager.GetCustomList(_key, GoodGiftKey, GoodGift);
	}

	public GDECharacterData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDECharacterData obj = new GDECharacterData(key)
		{
			Lock = Lock,
			Off = Off,
			PassiveUnlockLV1 = PassiveUnlockLV1,
			CanFriendShip = CanFriendShip,
			StatView_Atk = StatView_Atk,
			StatView_Sup = StatView_Sup,
			StatView_Def = StatView_Def,
			StatView_Dot = StatView_Dot,
			StatView_CC = StatView_CC,
			StatView_Debuff = StatView_Debuff,
			StatView_Difficult = StatView_Difficult,
			StatView_Heal = StatView_Heal,
			Gender = Gender,
			name = name,
			PassiveClassName = PassiveClassName,
			PassiveName = PassiveName,
			PassiveDes = PassiveDes,
			SelectInfo = SelectInfo,
			NameAfter1 = NameAfter1,
			NameAfter2 = NameAfter2,
			UnlockString = UnlockString,
			Dialogue_NomalGiftTalk = Dialogue_NomalGiftTalk,
			CampSelectWord = CampSelectWord,
			Dialogue_LastStory = Dialogue_LastStory,
			Text_MasterTarget = Text_MasterTarget,
			Dialogue_Final = Dialogue_Final,
			SkinDesc = SkinDesc,
			MAXHP = MAXHP,
			ATK = ATK,
			DEF = DEF,
			CRI = CRI,
			DODGE = DODGE,
			HIT = HIT,
			HIT_DOT = HIT_DOT,
			REG = REG,
			RES_CC = RES_CC,
			RES_DEBUFF = RES_DEBUFF,
			HIT_CC = HIT_CC,
			HIT_DEBUFF = HIT_DEBUFF,
			RES_DOT = RES_DOT
		};
		GDEDataManager.Get(_key, out var _);
		obj.BattleChar_Path = BattleChar_Path;
		obj.FaceOriginChar_Path = FaceOriginChar_Path;
		obj.FaceSmallChar_Path = FaceSmallChar_Path;
		obj.Illust_NoGlass_Path = Illust_NoGlass_Path;
		obj.face_Path = face_Path;
		obj.PassiveIcon_Path = PassiveIcon_Path;
		obj.Face_NoGlass_Path = Face_NoGlass_Path;
		obj.CollectionSprite_Cover_Path = CollectionSprite_Cover_Path;
		obj.CollectionSprite_SkillFace_Path = CollectionSprite_SkillFace_Path;
		obj.FriendShipSprite_Path = FriendShipSprite_Path;
		obj.Face_SmallButton_Path = Face_SmallButton_Path;
		obj.Face_BigButton_Path = Face_BigButton_Path;
		obj.Face_SmallButton_NG_Path = Face_SmallButton_NG_Path;
		obj.Face_BigButton_NG_Path = Face_BigButton_NG_Path;
		obj.Face_CharSelect_Path = Face_CharSelect_Path;
		obj.Face_CharSelect_NG_Path = Face_CharSelect_NG_Path;
		obj.Role = Role;
		obj.FirstSkill = FirstSkill;
		obj.FixedBasicSkill = FixedBasicSkill;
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
		obj.Dialogue_GoodGiftTalks = new List<string>(Dialogue_GoodGiftTalks);
		obj.Set_Dialogue_GoodGiftTalks();
		obj.Dialogue_FriendShipLVTalks = new List<string>(Dialogue_FriendShipLVTalks);
		obj.Set_Dialogue_FriendShipLVTalks();
		obj.Dialogue_TrueEnd = new List<string>(Dialogue_TrueEnd);
		obj.Set_Dialogue_TrueEnd();
		obj.Text_Witch = new List<string>(Text_Witch);
		obj.Set_Text_Witch();
		obj.CampSD_Path = CampSD_Path;
		obj.Skills = new List<GDESkillData>(Skills);
		obj.Set_Skills();
		obj.GoodGift = new List<GDEItem_FriendshipData>(GoodGift);
		obj.Set_GoodGift();
		return obj;
	}

	public GDECharacterData DeepClone()
	{
		GDECharacterData gDECharacterData = ShallowClone();
		gDECharacterData.Role = Role.DeepClone();
		gDECharacterData.FirstSkill = FirstSkill.DeepClone();
		gDECharacterData.FixedBasicSkill = FixedBasicSkill.DeepClone();
		gDECharacterData.Skills = new List<GDESkillData>();
		if (Skills != null)
		{
			foreach (GDESkillData skill in Skills)
			{
				gDECharacterData.Skills.Add(skill.DeepClone());
			}
		}
		gDECharacterData.Set_Skills();
		gDECharacterData.GoodGift = new List<GDEItem_FriendshipData>();
		if (GoodGift != null)
		{
			foreach (GDEItem_FriendshipData item in GoodGift)
			{
				gDECharacterData.GoodGift.Add(item.DeepClone());
			}
		}
		gDECharacterData.Set_GoodGift();
		return gDECharacterData;
	}

	public void Reset_Lock()
	{
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(LockKey, out _Lock, _key);
	}

	public void Reset_Off()
	{
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(OffKey, out _Off, _key);
	}

	public void Reset_PassiveUnlockLV1()
	{
		GDEDataManager.ResetToDefault(_key, PassiveUnlockLV1Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(PassiveUnlockLV1Key, out _PassiveUnlockLV1, _key);
	}

	public void Reset_CanFriendShip()
	{
		GDEDataManager.ResetToDefault(_key, CanFriendShipKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(CanFriendShipKey, out _CanFriendShip, _key);
	}

	public void Reset_StatView_Atk()
	{
		GDEDataManager.ResetToDefault(_key, StatView_AtkKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_AtkKey, out _StatView_Atk, _key);
	}

	public void Reset_StatView_Sup()
	{
		GDEDataManager.ResetToDefault(_key, StatView_SupKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_SupKey, out _StatView_Sup, _key);
	}

	public void Reset_StatView_Def()
	{
		GDEDataManager.ResetToDefault(_key, StatView_DefKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_DefKey, out _StatView_Def, _key);
	}

	public void Reset_StatView_Dot()
	{
		GDEDataManager.ResetToDefault(_key, StatView_DotKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_DotKey, out _StatView_Dot, _key);
	}

	public void Reset_StatView_CC()
	{
		GDEDataManager.ResetToDefault(_key, StatView_CCKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_CCKey, out _StatView_CC, _key);
	}

	public void Reset_StatView_Debuff()
	{
		GDEDataManager.ResetToDefault(_key, StatView_DebuffKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_DebuffKey, out _StatView_Debuff, _key);
	}

	public void Reset_StatView_Difficult()
	{
		GDEDataManager.ResetToDefault(_key, StatView_DifficultKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_DifficultKey, out _StatView_Difficult, _key);
	}

	public void Reset_StatView_Heal()
	{
		GDEDataManager.ResetToDefault(_key, StatView_HealKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(StatView_HealKey, out _StatView_Heal, _key);
	}

	public void Reset_Gender()
	{
		GDEDataManager.ResetToDefault(_key, GenderKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetInt(GenderKey, out _Gender, _key);
	}

	public void Reset_name()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(nameKey, out _name, _key);
	}

	public void Reset_PassiveClassName()
	{
		GDEDataManager.ResetToDefault(_key, PassiveClassNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(PassiveClassNameKey, out _PassiveClassName, _key);
	}

	public void Reset_PassiveName()
	{
		GDEDataManager.ResetToDefault(_key, PassiveNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(PassiveNameKey, out _PassiveName, _key);
	}

	public void Reset_PassiveDes()
	{
		GDEDataManager.ResetToDefault(_key, PassiveDesKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(PassiveDesKey, out _PassiveDes, _key);
	}

	public void Reset_SelectInfo()
	{
		GDEDataManager.ResetToDefault(_key, SelectInfoKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SelectInfoKey, out _SelectInfo, _key);
	}

	public void Reset_NameAfter1()
	{
		GDEDataManager.ResetToDefault(_key, NameAfter1Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameAfter1Key, out _NameAfter1, _key);
	}

	public void Reset_NameAfter2()
	{
		GDEDataManager.ResetToDefault(_key, NameAfter2Key);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameAfter2Key, out _NameAfter2, _key);
	}

	public void Reset_UnlockString()
	{
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(UnlockStringKey, out _UnlockString, _key);
	}

	public void Reset_Dialogue_NomalGiftTalk()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_NomalGiftTalkKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Dialogue_NomalGiftTalkKey, out _Dialogue_NomalGiftTalk, _key);
	}

	public void Reset_CampSelectWord()
	{
		GDEDataManager.ResetToDefault(_key, CampSelectWordKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CampSelectWordKey, out _CampSelectWord, _key);
	}

	public void Reset_Dialogue_LastStory()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_LastStoryKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Dialogue_LastStoryKey, out _Dialogue_LastStory, _key);
	}

	public void Reset_Text_MasterTarget()
	{
		GDEDataManager.ResetToDefault(_key, Text_MasterTargetKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Text_MasterTargetKey, out _Text_MasterTarget, _key);
	}

	public void Reset_Dialogue_Final()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_FinalKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Dialogue_FinalKey, out _Dialogue_Final, _key);
	}

	public void Reset_SkinDesc()
	{
		GDEDataManager.ResetToDefault(_key, SkinDescKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(SkinDescKey, out _SkinDesc, _key);
	}

	public void Reset_MAXHP()
	{
		GDEDataManager.ResetToDefault(_key, MAXHPKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(MAXHPKey, out _MAXHP, _key);
	}

	public void Reset_ATK()
	{
		GDEDataManager.ResetToDefault(_key, ATKKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(ATKKey, out _ATK, _key);
	}

	public void Reset_DEF()
	{
		GDEDataManager.ResetToDefault(_key, DEFKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(DEFKey, out _DEF, _key);
	}

	public void Reset_CRI()
	{
		GDEDataManager.ResetToDefault(_key, CRIKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(CRIKey, out _CRI, _key);
	}

	public void Reset_DODGE()
	{
		GDEDataManager.ResetToDefault(_key, DODGEKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(DODGEKey, out _DODGE, _key);
	}

	public void Reset_HIT()
	{
		GDEDataManager.ResetToDefault(_key, HITKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(HITKey, out _HIT, _key);
	}

	public void Reset_HIT_DOT()
	{
		GDEDataManager.ResetToDefault(_key, HIT_DOTKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(HIT_DOTKey, out _HIT_DOT, _key);
	}

	public void Reset_REG()
	{
		GDEDataManager.ResetToDefault(_key, REGKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(REGKey, out _REG, _key);
	}

	public void Reset_RES_CC()
	{
		GDEDataManager.ResetToDefault(_key, RES_CCKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(RES_CCKey, out _RES_CC, _key);
	}

	public void Reset_RES_DEBUFF()
	{
		GDEDataManager.ResetToDefault(_key, RES_DEBUFFKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(RES_DEBUFFKey, out _RES_DEBUFF, _key);
	}

	public void Reset_HIT_CC()
	{
		GDEDataManager.ResetToDefault(_key, HIT_CCKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(HIT_CCKey, out _HIT_CC, _key);
	}

	public void Reset_HIT_DEBUFF()
	{
		GDEDataManager.ResetToDefault(_key, HIT_DEBUFFKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(HIT_DEBUFFKey, out _HIT_DEBUFF, _key);
	}

	public void Reset_RES_DOT()
	{
		GDEDataManager.ResetToDefault(_key, RES_DOTKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetVector2(RES_DOTKey, out _RES_DOT, _key);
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

	public void Reset_Illust_NoGlass()
	{
		GDEDataManager.ResetToDefault(_key, Illust_NoGlassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Illust_NoGlassKey, out _Illust_NoGlass, _key);
	}

	public void Reset_face()
	{
		GDEDataManager.ResetToDefault(_key, faceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(faceKey, out _face, _key);
	}

	public void Reset_PassiveIcon()
	{
		GDEDataManager.ResetToDefault(_key, PassiveIconKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(PassiveIconKey, out _PassiveIcon, _key);
	}

	public void Reset_Face_NoGlass()
	{
		GDEDataManager.ResetToDefault(_key, Face_NoGlassKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_NoGlassKey, out _Face_NoGlass, _key);
	}

	public void Reset_CollectionSprite_Cover()
	{
		GDEDataManager.ResetToDefault(_key, CollectionSprite_CoverKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(CollectionSprite_CoverKey, out _CollectionSprite_Cover, _key);
	}

	public void Reset_CollectionSprite_SkillFace()
	{
		GDEDataManager.ResetToDefault(_key, CollectionSprite_SkillFaceKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(CollectionSprite_SkillFaceKey, out _CollectionSprite_SkillFace, _key);
	}

	public void Reset_FriendShipSprite()
	{
		GDEDataManager.ResetToDefault(_key, FriendShipSpriteKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(FriendShipSpriteKey, out _FriendShipSprite, _key);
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

	public void Reset_Face_SmallButton_NG()
	{
		GDEDataManager.ResetToDefault(_key, Face_SmallButton_NGKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_SmallButton_NGKey, out _Face_SmallButton_NG, _key);
	}

	public void Reset_Face_BigButton_NG()
	{
		GDEDataManager.ResetToDefault(_key, Face_BigButton_NGKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_BigButton_NGKey, out _Face_BigButton_NG, _key);
	}

	public void Reset_Face_CharSelect()
	{
		GDEDataManager.ResetToDefault(_key, Face_CharSelectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_CharSelectKey, out _Face_CharSelect, _key);
	}

	public void Reset_Face_CharSelect_NG()
	{
		GDEDataManager.ResetToDefault(_key, Face_CharSelect_NGKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(Face_CharSelect_NGKey, out _Face_CharSelect_NG, _key);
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

	public void Reset_Dialogue_GoodGiftTalks()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_GoodGiftTalksKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Dialogue_GoodGiftTalksKey, out Dialogue_GoodGiftTalks, _key);
	}

	public void Reset_Dialogue_FriendShipLVTalks()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_FriendShipLVTalksKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Dialogue_FriendShipLVTalksKey, out Dialogue_FriendShipLVTalks, _key);
	}

	public void Reset_Dialogue_TrueEnd()
	{
		GDEDataManager.ResetToDefault(_key, Dialogue_TrueEndKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Dialogue_TrueEndKey, out Dialogue_TrueEnd, _key);
	}

	public void Reset_Text_Witch()
	{
		GDEDataManager.ResetToDefault(_key, Text_WitchKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetStringList(Text_WitchKey, out Text_Witch, _key);
	}

	public void Reset_CampSD()
	{
		GDEDataManager.ResetToDefault(_key, CampSDKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSpriteList(CampSDKey, out _CampSD, _key);
	}

	public void Reset_Role()
	{
		GDEDataManager.ResetToDefault(_key, RoleKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(RoleKey, out var value);
		_Role = new GDECharRoleData(value);
		Role.ResetAll();
	}

	public void Reset_FirstSkill()
	{
		GDEDataManager.ResetToDefault(_key, FirstSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(FirstSkillKey, out var value);
		_FirstSkill = new GDESkillData(value);
		FirstSkill.ResetAll();
	}

	public void Reset_FixedBasicSkill()
	{
		GDEDataManager.ResetToDefault(_key, FixedBasicSkillKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(FixedBasicSkillKey, out var value);
		_FixedBasicSkill = new GDESkillData(value);
		FixedBasicSkill.ResetAll();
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

	public void Reset_GoodGift()
	{
		GDEDataManager.ResetToDefault(_key, GoodGiftKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetCustomList(GoodGiftKey, out GoodGift);
		GoodGift = GDEDataManager.GetCustomList(_key, GoodGiftKey, GoodGift);
		GoodGift.ForEach(delegate(GDEItem_FriendshipData x)
		{
			x.ResetAll();
		});
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, nameKey);
		GDEDataManager.ResetToDefault(_key, SkillsKey);
		GDEDataManager.ResetToDefault(_key, Illust_NoGlassKey);
		GDEDataManager.ResetToDefault(_key, faceKey);
		GDEDataManager.ResetToDefault(_key, PassiveClassNameKey);
		GDEDataManager.ResetToDefault(_key, PassiveNameKey);
		GDEDataManager.ResetToDefault(_key, PassiveDesKey);
		GDEDataManager.ResetToDefault(_key, BattleCharKey);
		GDEDataManager.ResetToDefault(_key, FaceOriginCharKey);
		GDEDataManager.ResetToDefault(_key, MAXHPKey);
		GDEDataManager.ResetToDefault(_key, ATKKey);
		GDEDataManager.ResetToDefault(_key, DEFKey);
		GDEDataManager.ResetToDefault(_key, CRIKey);
		GDEDataManager.ResetToDefault(_key, DODGEKey);
		GDEDataManager.ResetToDefault(_key, HITKey);
		GDEDataManager.ResetToDefault(_key, HIT_DOTKey);
		GDEDataManager.ResetToDefault(_key, REGKey);
		GDEDataManager.ResetToDefault(_key, RES_CCKey);
		GDEDataManager.ResetToDefault(_key, RES_DEBUFFKey);
		GDEDataManager.ResetToDefault(_key, HIT_CCKey);
		GDEDataManager.ResetToDefault(_key, HIT_DEBUFFKey);
		GDEDataManager.ResetToDefault(_key, RES_DOTKey);
		GDEDataManager.ResetToDefault(_key, PassiveIconKey);
		GDEDataManager.ResetToDefault(_key, LockKey);
		GDEDataManager.ResetToDefault(_key, SelectInfoKey);
		GDEDataManager.ResetToDefault(_key, RoleKey);
		GDEDataManager.ResetToDefault(_key, NameAfter1Key);
		GDEDataManager.ResetToDefault(_key, NameAfter2Key);
		GDEDataManager.ResetToDefault(_key, UnlockStringKey);
		GDEDataManager.ResetToDefault(_key, FirstSkillKey);
		GDEDataManager.ResetToDefault(_key, CampSDKey);
		GDEDataManager.ResetToDefault(_key, Face_NoGlassKey);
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
		GDEDataManager.ResetToDefault(_key, OffKey);
		GDEDataManager.ResetToDefault(_key, Text_PharosLeaderKey);
		GDEDataManager.ResetToDefault(_key, StatView_AtkKey);
		GDEDataManager.ResetToDefault(_key, StatView_SupKey);
		GDEDataManager.ResetToDefault(_key, StatView_DefKey);
		GDEDataManager.ResetToDefault(_key, StatView_DotKey);
		GDEDataManager.ResetToDefault(_key, StatView_CCKey);
		GDEDataManager.ResetToDefault(_key, StatView_DebuffKey);
		GDEDataManager.ResetToDefault(_key, StatView_DifficultKey);
		GDEDataManager.ResetToDefault(_key, CollectionSprite_CoverKey);
		GDEDataManager.ResetToDefault(_key, StatView_HealKey);
		GDEDataManager.ResetToDefault(_key, PassiveUnlockLV1Key);
		GDEDataManager.ResetToDefault(_key, GenderKey);
		GDEDataManager.ResetToDefault(_key, CollectionSprite_SkillFaceKey);
		GDEDataManager.ResetToDefault(_key, GoodGiftKey);
		GDEDataManager.ResetToDefault(_key, CanFriendShipKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_GoodGiftTalksKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_NomalGiftTalkKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_FriendShipLVTalksKey);
		GDEDataManager.ResetToDefault(_key, FixedBasicSkillKey);
		GDEDataManager.ResetToDefault(_key, FriendShipSpriteKey);
		GDEDataManager.ResetToDefault(_key, CampSelectWordKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_LastStoryKey);
		GDEDataManager.ResetToDefault(_key, FaceSmallCharKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_TrueEndKey);
		GDEDataManager.ResetToDefault(_key, Text_MasterTargetKey);
		GDEDataManager.ResetToDefault(_key, Dialogue_FinalKey);
		GDEDataManager.ResetToDefault(_key, Text_WitchKey);
		GDEDataManager.ResetToDefault(_key, SkinDescKey);
		GDEDataManager.ResetToDefault(_key, Face_SmallButtonKey);
		GDEDataManager.ResetToDefault(_key, Face_BigButtonKey);
		GDEDataManager.ResetToDefault(_key, Face_SmallButton_NGKey);
		GDEDataManager.ResetToDefault(_key, Face_BigButton_NGKey);
		GDEDataManager.ResetToDefault(_key, Face_CharSelectKey);
		GDEDataManager.ResetToDefault(_key, Face_CharSelect_NGKey);
		Reset_Role();
		Reset_FirstSkill();
		Reset_FixedBasicSkill();
		Reset_Skills();
		Reset_GoodGift();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
