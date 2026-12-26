using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSkinUI : UI
{
	public GameObject WindowObj;

	public TextMeshProUGUI TMP_SkinName;

	public TextMeshProUGUI TMP_SkinDesc;

	public GameObject _changeTitleObj;

	public TextMeshProUGUI TMP_SkinChangeDesc;

	public Transform _skinAlign;

	public SkinPrefab _skinPrefabObj;

	public CharacterSkin_CharButton _charPrefabObj;

	public Transform _charAlign;

	public ScrollRect _charSR;

	public Animator _myAni;

	public SkinPrefab _nowSelectSkin;

	private int _nowSelectIndex;

	public int _nowSelectCharIndex = -1;

	private GDECharacterData _nowSelectData;

	public Transform _faceAlign;

	public GameObject _dotAlign;

	public GameObject _dotObj;

	public List<Image> _dotImages;

	[HideInInspector]
	public Action DeleteFunc;

	[HideInInspector]
	public ArkCode MainArk;

	public ScrollRect SR;

	public GameObject _buttonEffectObj;

	public Button _applyBtn;

	public TextMeshProUGUI _applyBtnDesc;

	public TextMeshProUGUI TMP_BuyDesc;

	public GameObject _craditBuyWindow;

	public Button _craditBuyBtn;

	public Button _craditCancelBtn;

	public TextMeshProUGUI TMP_CraditBuyTitle;

	public TextMeshProUGUI TMP_CraditNum;

	public GameObject _defaultObj;

	public GameObject _DLCIconObj;

	public GameObject _DLCBGObj;

	private List<string> _skinKeys = new List<string>();

	private List<GDECharacter_SkinData> _skinDataList = new List<GDECharacter_SkinData>();

	private List<SkinPrefab> _skinList = new List<SkinPrefab>();

	[HideInInspector]
	public List<CharacterSkin_CharButton> _charList = new List<CharacterSkin_CharButton>();

	private GameObject _illustViewObj;

	public Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();

	private int PadIndex;

	private int _nowSelectSkinIndex;

	private PadLayout CraditWindowLayout;

	private bool _isMain = true;

	private List<RectTransform> CharButtonRTList
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (CharacterSkin_CharButton @char in _charList)
			{
				list.Add(@char.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> SkinRTList
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (SkinPrefab skin in _skinList)
			{
				list.Add(skin.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> CraditWindowRTList => new List<RectTransform>
	{
		_craditBuyBtn.GetComponent<RectTransform>(),
		_craditCancelBtn.GetComponent<RectTransform>()
	};

	private bool _isUnlock
	{
		get
		{
			if (_nowSelectSkin == null)
			{
				return false;
			}
			return CheckSkinUnlock(_nowSelectSkin);
		}
	}

	private bool _isLucy
	{
		get
		{
			if (_nowSelectSkin == null)
			{
				return false;
			}
			return _nowSelectSkin.IsLucy;
		}
	}

	public void MoveScrollRect(int index)
	{
		SR.content.DOAnchorPosX(-208 - index * 155, 0.1f);
	}

	private void ChangeDLCImage(string skinKey)
	{
		string path = "";
		string path2 = "";
		if (!(skinKey == "Swim"))
		{
			if (skinKey == "Casino")
			{
				path = "Assets/UI/CharacterSkinUI/Image/CasinoDLC_Skinicon.png";
				path2 = "Assets/UI/CharacterSkinUI/Image/CasinoDLCBackground.png";
			}
		}
		else
		{
			path = "Assets/UI/CharacterSkinUI/Image/SwimDLCIcon.png";
			path2 = "Assets/UI/CharacterSkinUI/Image/SwimDLCBackground.png";
		}
		AddressableLoadManager.LoadAsyncAction(path, AddressableLoadManager.ManageType.Stage, _DLCIconObj.GetComponent<Image>());
		AddressableLoadManager.LoadAsyncAction(path2, AddressableLoadManager.ManageType.Stage, _DLCBGObj.GetComponent<Image>());
		_DLCIconObj.SetActive(value: true);
	}

	public override void Start()
	{
		base.Start();
		if (FieldSystem.instance != null)
		{
			UIManager.FieldUIOff();
		}
		Init();
		StartCoroutine(PadLayoutSetting());
	}

	private void Init()
	{
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character_Skin, out _skinKeys);
		_skinKeys.ForEach(delegate(string v)
		{
			_skinDataList.Add(new GDECharacter_SkinData(v));
		});
		List<GDECharacterData> list = new List<GDECharacterData>();
		_skinDataList = _skinDataList.OrderBy((GDECharacter_SkinData v) => v.SkinType.Order).ToList();
		foreach (GDECharacter_SkinData i in _skinDataList)
		{
			if (list.Find((GDECharacterData c) => c.Key == i.Character.Key) == null && !Misc.NullCheck(i.Character))
			{
				list.Add(i.Character);
			}
		}
		ChildClear.Clear(_charAlign);
		_charList.Clear();
		CharacterSkin_CharButton component = UnityEngine.Object.Instantiate(_charPrefabObj, _charAlign).GetComponent<CharacterSkin_CharButton>();
		ChildClear.Clear(component.FaceAlign);
		AddressableLoadManager.Instantiate("CharImagePrefebs/FaceSmall/FaceSmall_Lucy", AddressableLoadManager.ManageType.EachStage, component.FaceAlign);
		component._index = 0;
		component.SE.SR = _charSR;
		component.Main = this;
		_charList.Add(component);
		int num = 1;
		foreach (GDECharacterData item in list)
		{
			CharacterSkin_CharButton component2 = UnityEngine.Object.Instantiate(_charPrefabObj, _charAlign).GetComponent<CharacterSkin_CharButton>();
			component2.data = item;
			ChildClear.Clear(component2.FaceAlign);
			string path = (item.FaceSmallChar_Path.IsEmpty() ? item.FaceOriginChar_Path : item.FaceSmallChar_Path);
			if (item.FaceSmallChar_Path.IsEmpty())
			{
				component2.FaceAlign.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
			}
			AddressableLoadManager.Instantiate(path, AddressableLoadManager.ManageType.EachStage, component2.FaceAlign);
			component2._index = num;
			num++;
			component2.SE.SR = _charSR;
			component2.Main = this;
			_charList.Add(component2);
		}
		_nowSelectCharIndex = -1;
		if (!GamepadManager.IsPad)
		{
			_charList[0].Click();
		}
	}

	public void LucyInit(bool first = false)
	{
		_nowSelectSkin = null;
		ChildClear.Clear(_skinAlign);
		ChildClear.Clear(_dotAlign.transform);
		_skinList.Clear();
		_skinDataList.Clear();
		_skinKeys.ForEach(delegate(string v)
		{
			_skinDataList.Add(new GDECharacter_SkinData(v));
		});
		_skinDataList = _skinDataList.Where((GDECharacter_SkinData v) => Misc.NullCheck(v.Character)).ToList();
		_dotImages.Clear();
		SkinPrefab skinPrefab = null;
		for (int num = 0; num < _skinDataList.Count; num++)
		{
			if (Misc.NullCheck(_skinDataList[num].Character))
			{
				SkinPrefab skinPrefab2 = UnityEngine.Object.Instantiate(_skinPrefabObj, _skinAlign);
				skinPrefab2.Main = this;
				skinPrefab2.SE.SR = SR;
				skinPrefab2._index = num;
				skinPrefab2.IsLucy = true;
				skinPrefab2._lucySkinKey = _skinDataList[num].LucySkinKey;
				skinPrefab2.Init(_skinDataList[num]);
				_skinList.Add(skinPrefab2);
				GameObject gameObject = UnityEngine.Object.Instantiate(_dotObj, _dotAlign.transform);
				_dotImages.Add(gameObject.GetComponent<Image>());
				gameObject.SetActive(value: true);
				if (SaveManager.NowData.LucySkin == skinPrefab2._lucySkinKey)
				{
					skinPrefab = skinPrefab2;
					_nowSelectSkinIndex = num;
				}
			}
		}
		skinPrefab?.Click();
		_dotAlign.SetActive(value: true);
	}

	public void Init(GDECharacterData cData)
	{
		_nowSelectSkin = null;
		_nowSelectData = cData;
		_skinDataList.Clear();
		_skinList.Clear();
		_skinKeys.ForEach(delegate(string v)
		{
			_skinDataList.Add(new GDECharacter_SkinData(v));
		});
		_skinDataList = _skinDataList.Where((GDECharacter_SkinData v) => v.Character.Key == cData.Key).ToList();
		ChildClear.Clear(_skinAlign);
		SkinPrefab skinPrefab = UnityEngine.Object.Instantiate(_skinPrefabObj, _skinAlign);
		skinPrefab.Main = this;
		skinPrefab.Init(cData);
		skinPrefab.SE.SR = SR;
		skinPrefab._index = 0;
		_skinList.Add(skinPrefab);
		if (_skinDataList.Count > 0)
		{
			foreach (GDECharacter_SkinData skinData in _skinDataList)
			{
				SkinPrefab skinPrefab2 = UnityEngine.Object.Instantiate(_skinPrefabObj, _skinAlign);
				skinPrefab2.Main = this;
				skinPrefab2.Init(skinData);
				skinPrefab2.SE.SR = SR;
				skinPrefab2._index = _skinList.Count;
				_skinList.Add(skinPrefab2);
			}
		}
		if (_skinList.Any((SkinPrefab v) => v._skinData != null && v._isEquip))
		{
			for (int num = 0; num < _skinList.Count; num++)
			{
				if (_skinList[num]._skinData != null && _skinList[num]._isEquip)
				{
					_skinList[num].Click();
					_nowSelectSkinIndex = num;
					break;
				}
			}
		}
		else
		{
			skinPrefab.Click();
		}
		_dotAlign.SetActive(value: false);
	}

	public void ChangeToSkin()
	{
		if (SkinRTList.Count > 0)
		{
			Layouts["SkinLayout"].Targets = SkinRTList;
		}
		if (GamepadManager.IsPad)
		{
			PadIndex = GamepadManager.GetTargetIndex();
			GamepadManager.SetTargetIndex(_nowSelectSkinIndex);
			GamepadManager.ChangeLayout(Layouts["SkinLayout"]);
		}
	}

	private IEnumerator PadLayoutSetting()
	{
		int index = 0;
		PadLayout value = new PadLayout
		{
			ColumnNum = 4,
			Index = index++,
			LayoutType = typeof(CharacterSkinUI),
			TargetType = typeof(CharacterSkin_CharButton),
			UseBox = false,
			CanChangeLayout = false
		};
		Layouts.Add("CharLayout", value);
		PadLayout value2 = new PadLayout
		{
			ColumnNum = 99,
			Index = index++,
			LayoutType = typeof(CharacterSkinUI),
			TargetType = typeof(SkinPrefab),
			UseBox = false,
			CanChangeLayout = false,
			OnlyMoveHorizontal = true
		};
		Layouts.Add("SkinLayout", value2);
		CraditWindowLayout = new PadLayout
		{
			ColumnNum = 2,
			Index = index,
			LayoutType = typeof(CharacterSkinUI),
			TargetType = typeof(ButtonHighliteV2),
			UseBox = false,
			CanChangeLayout = false
		};
		CraditWindowLayout.Targets = CraditWindowRTList;
		GamepadManager.ListClear();
		GamepadManager.GetList().AddRange(Layouts.Values);
		if (GamepadManager.IsPad)
		{
			yield return null;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(Layouts["CharLayout"]);
			LucyInit(first: true);
		}
	}

	private IEnumerator Co_Delay()
	{
		yield return null;
		yield return null;
		SR.horizontalScrollbar.value = 0f;
	}

	public void ShowInfo(SkinPrefab s)
	{
		_nowSelectSkin = s;
		_nowSelectIndex = s._index;
		string text = "";
		TMP_SkinName.color = Color.white;
		_faceAlign.GetComponent<CanvasGroup>().alpha = 1f;
		_faceAlign.GetComponent<RectTransform>().anchoredPosition = new Vector2(-59f, 247.7f);
		LockUISet(_isUnlock);
		if (s._skinData == null)
		{
			text = s._charData.BattleChar_Path;
			if (text.IsEmpty())
			{
				text = s._charData.FaceOriginChar_Path;
			}
			TMP_SkinName.text = s._charData.name;
			TMP_SkinDesc.text = s._charData.SkinDesc;
			TMP_SkinChangeDesc.text = "";
			_myAni.enabled = false;
			_DLCBGObj.SetActive(value: false);
		}
		else
		{
			text = s._skinData.BattleChar_Path;
			if (text.IsEmpty())
			{
				text = s._charData.FaceOriginChar_Path;
			}
			TMP_SkinName.text = s._skinData.SkinName;
			TMP_SkinDesc.text = s._skinData.SkinDesc;
			if (CharacterSkinData._swimSuitSkinKeys.Contains(s._skinData.Key))
			{
				TMP_SkinName.color = Misc.HexColor("FF7D28");
			}
			if (CharacterSkinData._casinoSkinKeys.Contains(s._skinData.Key))
			{
				TMP_SkinName.color = Misc.HexColor("D73F3E");
			}
			TMP_SkinChangeDesc.text = "";
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (s._skinData.VFXChangeSkill.Count > 0)
			{
				for (int i = 0; i < s._skinData.VFXChangeSkill.Count; i++)
				{
					if (s._skinData.VFXChangeSkill[i].SkillImage_Path.Count == 0)
					{
						if (!s._skinData.VFXChangeSkill[i].IsPlusSkill)
						{
							list.Add(s._skinData.VFXChangeSkill[i].MySkill.Name);
						}
					}
					else
					{
						list2.Add(s._skinData.VFXChangeSkill[i].MySkill.Name);
					}
				}
			}
			string text2 = "";
			string text3 = "";
			for (int j = 0; j < list.Count; j++)
			{
				text2 += list[j];
				if (j != list.Count - 1)
				{
					text2 += ", ";
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				text3 += list2[k];
				if (k != list2.Count - 1)
				{
					text3 += ", ";
				}
			}
			if (!text2.IsEmpty())
			{
				if (!TMP_SkinChangeDesc.text.IsEmpty())
				{
					TMP_SkinChangeDesc.text += "\n";
				}
				TextMeshProUGUI tMP_SkinChangeDesc = TMP_SkinChangeDesc;
				tMP_SkinChangeDesc.text = tMP_SkinChangeDesc.text + "- " + string.Format(ScriptLocalization.UI_CharacterSkinUI.ChangeDesc2, text2);
			}
			if (!text3.IsEmpty())
			{
				if (!TMP_SkinChangeDesc.text.IsEmpty())
				{
					TMP_SkinChangeDesc.text += "\n";
				}
				TextMeshProUGUI tMP_SkinChangeDesc2 = TMP_SkinChangeDesc;
				tMP_SkinChangeDesc2.text = tMP_SkinChangeDesc2.text + "- " + string.Format(ScriptLocalization.UI_CharacterSkinUI.ChangeDesc3, text3);
			}
			if (CharacterSkinData._allSkinKeys.Contains(s._skinData.Key))
			{
				_myAni.enabled = true;
				if (s._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Swim || s._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Casino)
				{
					_myAni.Rebind();
					_myAni.Play("SwimSkin");
				}
				if (!TMP_SkinChangeDesc.text.IsEmpty())
				{
					TMP_SkinChangeDesc.text += "\n";
				}
				if (CharacterSkinData.EquipForCharacterDic.ContainsKey(s._charData.Key))
				{
					TextMeshProUGUI tMP_SkinChangeDesc3 = TMP_SkinChangeDesc;
					tMP_SkinChangeDesc3.text = tMP_SkinChangeDesc3.text + "- " + string.Format(ScriptLocalization.UI_CharacterSkinUI.ChangeDesc6, new GDEItem_EquipData(CharacterSkinData.EquipForCharacterDic[s._charData.Key]).name);
				}
			}
			else
			{
				_myAni.enabled = false;
				_DLCBGObj.SetActive(value: false);
			}
		}
		ChildClear.Clear(_faceAlign);
		_changeTitleObj.SetActive(!TMP_SkinChangeDesc.text.IsEmpty());
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, _faceAlign);
	}

	public void ShowLucy(SkinPrefab s)
	{
		_nowSelectSkin = s;
		_nowSelectIndex = s._index;
		_faceAlign.GetComponent<CanvasGroup>().alpha = 1f;
		_faceAlign.GetComponent<RectTransform>().anchoredPosition = new Vector2(-59f, 247.7f);
		LockUISet(_isUnlock);
		ChildClear.Clear(_faceAlign);
		AddressableLoadManager.Instantiate(_nowSelectSkin._skinData.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, _faceAlign);
		string text = "";
		TMP_SkinName.color = Color.white;
		switch (s._skinData.LucySkinKey)
		{
		case "skin_1":
			text = "";
			break;
		case "Swim_Skin":
			text = text + "\n- " + string.Format(ScriptLocalization.UI_CharacterSkinUI.ChangeDesc6, new GDEItem_EquipData(CharacterSkinData.EquipForCharacterDic["Lucy_Swim"]).name);
			text = text + "\n- " + ScriptLocalization.UI_CharacterSkinUI.ChangeDesc7;
			TMP_SkinName.color = Misc.HexColor("FF7D28");
			break;
		case "Casino_Skin":
			text = text + "\n- " + string.Format(ScriptLocalization.UI_CharacterSkinUI.ChangeDesc6, new GDEItem_EquipData(CharacterSkinData.EquipForCharacterDic["Lucy_Casino_0"]).name + ", " + new GDEItem_EquipData(CharacterSkinData.EquipForCharacterDic["Lucy_Casino_1"]).name);
			text = text + "\n- " + ScriptLocalization.UI_CharacterSkinUI.ChangeDesc8;
			TMP_SkinName.color = Misc.HexColor("D73F3E");
			break;
		}
		if (s._skinData.LucySkinKey == "Swim_Skin" || s._skinData.LucySkinKey == "Casino_Skin")
		{
			_myAni.enabled = true;
			_myAni.Rebind();
			_myAni.Play("SwimSkin");
		}
		else
		{
			_myAni.enabled = false;
			_DLCBGObj.SetActive(value: false);
		}
		TMP_SkinName.text = _nowSelectSkin._skinData.SkinName;
		TMP_SkinDesc.text = _nowSelectSkin._skinData.SkinDesc;
		TMP_SkinChangeDesc.text = text;
		_changeTitleObj.SetActive(!TMP_SkinChangeDesc.text.IsEmpty());
	}

	private void LockUISet(bool isUnlock)
	{
		TMP_BuyDesc.gameObject.SetActive(!isUnlock);
		_applyBtnDesc.text = (isUnlock ? ScriptLocalization.UI.Apply : ScriptLocalization.UI_CharacterSkinUI.Buy);
		_applyBtn.interactable = true;
		_defaultObj.SetActive(value: false);
		_DLCIconObj.SetActive(value: false);
		if (!(_nowSelectSkin != null))
		{
			return;
		}
		if (_nowSelectSkin._skinData != null)
		{
			if (Misc.NullCheck(_nowSelectSkin._skinData.Character))
			{
				TMP_BuyDesc.text = _nowSelectSkin._skinData.UnlockString;
				if (_nowSelectSkin._skinData.LucySkinKey == "skin_1")
				{
					_defaultObj.SetActive(value: true);
				}
				else if (_nowSelectSkin._skinData.LucySkinKey == "skin_5")
				{
					if (!isUnlock)
					{
						_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.Lock;
						_applyBtn.interactable = false;
					}
				}
				else if (_nowSelectSkin._skinData.LucySkinKey == "Swim_Skin")
				{
					if (!isUnlock)
					{
						_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.MoveToStore;
						TMP_BuyDesc.text = ScriptLocalization.UI_CharacterSkinUI.Unlock_SwimDLC;
					}
					ChangeDLCImage("Swim");
				}
				else if (_nowSelectSkin._skinData.LucySkinKey == "Casino_Skin")
				{
					if (!isUnlock)
					{
						_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.MoveToStore;
						TMP_BuyDesc.text = ScriptLocalization.UI_CharacterSkinUI.Unlock_CasinoDLC;
					}
					ChangeDLCImage("Casino");
				}
			}
			else if (CharacterSkinData._swimSuitSkinKeys.Contains(_nowSelectSkin._skinData.Key))
			{
				bool num = CharacterSkinData.SteamDLCCheck(2780000u);
				ChangeDLCImage("Swim");
				if (!num)
				{
					TMP_BuyDesc.text = ScriptLocalization.UI_CharacterSkinUI.Unlock_SwimDLC;
					_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.MoveToStore;
				}
			}
			else if (CharacterSkinData._casinoSkinKeys.Contains(_nowSelectSkin._skinData.Key))
			{
				bool num2 = CharacterSkinData.SteamDLCCheck(3193720u);
				ChangeDLCImage("Casino");
				if (!num2)
				{
					TMP_BuyDesc.text = ScriptLocalization.UI_CharacterSkinUI.Unlock_CasinoDLC;
					_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.MoveToStore;
				}
			}
			else
			{
				TMP_BuyDesc.text = _nowSelectSkin._skinData.UnlockString;
			}
		}
		else
		{
			_defaultObj.SetActive(value: true);
		}
		if (_nowSelectSkin._equipObj.activeInHierarchy)
		{
			_applyBtnDesc.text = ScriptLocalization.UI_CharacterSkinUI.Equiped;
		}
	}

	public bool CheckSkinUnlock(SkinPrefab s)
	{
		if (s._skinData == null && !_isLucy)
		{
			return true;
		}
		if (s.IsLucy)
		{
			string lucySkinKey = s._lucySkinKey;
			bool flag = false;
			return lucySkinKey switch
			{
				"skin_5" => SaveManager.NowData.statistics.NormalEndingClear, 
				"skin_3" => SaveManager.IsUnlock(lucySkinKey), 
				"Swim_Skin" => CharacterSkinData.SteamDLCCheck(2780000u), 
				"Casino_Skin" => CharacterSkinData.SteamDLCCheck(3193720u), 
				_ => true, 
			};
		}
		if (ModManager.IsModAddedGDE(s._skinData.Key) || ModManager.IsModAddedGDE(s._charData.Key))
		{
			return true;
		}
		uint dlcKey = 0u;
		if (s._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Swim)
		{
			dlcKey = 2780000u;
		}
		if (s._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Casino)
		{
			dlcKey = 3193720u;
		}
		return CharacterSkinData.SteamDLCCheck(dlcKey);
	}

	public void OpenIllustView()
	{
		if (_nowSelectSkin == null)
		{
			return;
		}
		_isMain = false;
		if (_isLucy)
		{
			_illustViewObj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_IllustViewUI, AddressableLoadManager.ManageType.EachStage);
			_illustViewObj.GetComponent<IllustView>().Init(_nowSelectSkin._lucyFacePath);
			_illustViewObj.GetComponent<IllustView>().DeleteFunc = delegate
			{
				_isMain = true;
				GamepadManager.LayoutStop = false;
			};
			return;
		}
		string facePath = ((_nowSelectSkin._skinData == null) ? _nowSelectSkin._charData.FaceOriginChar_Path : _nowSelectSkin._skinData.FaceOriginChar_Path);
		_illustViewObj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_IllustViewUI, AddressableLoadManager.ManageType.EachStage);
		_illustViewObj.GetComponent<IllustView>().Init(facePath);
		_illustViewObj.GetComponent<IllustView>().DeleteFunc = delegate
		{
			_isMain = true;
			GamepadManager.LayoutStop = false;
		};
	}

	private void Update()
	{
		WindowObj.SetActive(_nowSelectCharIndex != -1);
		if (_isMain)
		{
			LockUISet(_isUnlock);
			if (_isLucy)
			{
				for (int i = 0; i < _dotImages.Count; i++)
				{
					if (_nowSelectSkin != null)
					{
						if (i == _nowSelectSkin._index)
						{
							_dotImages[i].color = Misc.HexColor("BDCBFF");
						}
						else
						{
							_dotImages[i].color = Misc.HexColor("4F4F4F");
						}
					}
				}
			}
			_ = GamepadManager.IsPad;
		}
		if (_craditBuyWindow.activeInHierarchy)
		{
			TMP_CraditNum.text = ScriptLocalization.UI_CharacterSkinUI.NowCradit + " : <sprite=0> " + SaveManager.NowData.TimeMoney;
			CraditWindowLayout.Targets = CraditWindowRTList;
			if (GamepadManager.IsPad && GamepadManager.Get() != CraditWindowLayout)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(CraditWindowLayout);
			}
		}
		else if (GamepadManager.IsPad && Layouts.Count > 0)
		{
			if (Layouts["CharLayout"] != null)
			{
				Layouts["CharLayout"].Targets = CharButtonRTList;
			}
			if (!Layouts.Values.Contains(GamepadManager.Get()))
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.IsLayoutMode = true;
				GamepadManager.ChangeLayout(Layouts["CharLayout"]);
			}
		}
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			OpenIllustView();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Escape)))
		{
			ESC();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.E)))
		{
			Apply();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			OpenIllustView();
			GamepadManager.LayoutStop = true;
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESC();
		}
	}

	public void Apply()
	{
		if (_nowSelectSkin == null)
		{
			return;
		}
		if (_isUnlock)
		{
			if (_isLucy)
			{
				CharacterSkinData.ChangeSkin(_nowSelectSkin._lucySkinKey);
			}
			else
			{
				CharacterSkinData.ChangeSkin(_nowSelectSkin._charData, _nowSelectSkin._skinData);
				string skinKey = "";
				if (_nowSelectSkin._skinData == null)
				{
					skinKey = "Normal";
				}
				else
				{
					switch (_nowSelectSkin._skinData.SkinType.Key)
					{
					case "Normal":
						skinKey = "Normal";
						break;
					case "Swim":
						skinKey = "Swim_Skin";
						break;
					case "Casino":
						skinKey = "casino_skin";
						break;
					}
				}
				MainArk.SkinSpineList.Where((SkinSpineChange v) => v.CharKey == _nowSelectSkin._charData.Key).ToList().FirstOrDefault()?.ChangeSkin(skinKey);
			}
		}
		else if (_nowSelectSkin._lucySkinKey == "skin_3")
		{
			_craditBuyWindow.SetActive(value: true);
			TMP_CraditBuyTitle.text = "200" + ScriptLocalization.UI_CharacterSkinUI.BuyFromCradit;
		}
		else if (!(_nowSelectSkin._lucySkinKey == "skin_5"))
		{
			string url = "";
			if (_nowSelectSkin._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Swim)
			{
				url = ((!SteamManager.Initialized) ? "https://store.onstove.com/ko/games/3520" : "https://store.steampowered.com/app/2780000/Chrono_Ark__Summer_Twilight/");
			}
			else if (_nowSelectSkin._skinData.SkinType.Key == GDEItemKeys.Character_SkinType_Casino)
			{
				url = ((!SteamManager.Initialized) ? "https://store.onstove.com/ko/games/4432" : "https://store.steampowered.com/app/3193720");
			}
			Application.OpenURL(url);
		}
		_skinList.ForEach(delegate(SkinPrefab v)
		{
			v.ChangeEquipIcon();
		});
	}

	public void BuyCatSkin()
	{
		if (SaveManager.NowData.TimeMoney < 200 || SaveManager.IsUnlock("skin_3"))
		{
			ToolTipWindow.NewToolTip(_craditBuyBtn.transform, ScriptLocalization.UI_CharacterSkinUI.NeedMoreCradit);
			return;
		}
		SaveManager.NowData.TimeMoney -= 200;
		SaveManager.NowData.unlockList.UnlockItems.Add("skin_3");
		base.SelfDestroy();
		CharacterSkinUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CharacterSkinUI, AddressableLoadManager.ManageType.EachStage).GetComponent<CharacterSkinUI>();
		component.LucyInit();
		component.MainArk = MainArk;
	}

	public void ESC()
	{
		if (_craditBuyWindow != null && _craditBuyWindow.activeInHierarchy)
		{
			_craditBuyWindow.SetActive(value: false);
			if (GamepadManager.IsPad && GamepadManager.Get() != Layouts["SkinLayout"])
			{
				GamepadManager.SetTargetIndex(1);
				GamepadManager.ChangeLayout(Layouts["SkinLayout"]);
			}
		}
		else if (GamepadManager.IsPad && GamepadManager.Get() == Layouts["SkinLayout"])
		{
			GamepadManager.SetTargetIndex(PadIndex);
			GamepadManager.ChangeLayout(Layouts["CharLayout"]);
		}
		else
		{
			GamepadManager.ListClear();
			base.SelfDestroy();
			if (MainArk != null)
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(2, MainArk);
			}
			else
			{
				DeleteFunc?.Invoke();
			}
		}
	}

	public void MoveNext()
	{
		_nowSelectIndex++;
		if (_nowSelectIndex >= _skinList.Count)
		{
			_nowSelectIndex = _skinList.Count - 1;
			return;
		}
		if (_isLucy)
		{
			ShowLucy(_skinList[_nowSelectIndex]);
		}
		else
		{
			ShowInfo(_skinList[_nowSelectIndex]);
		}
		ScrollPosSet();
	}

	public void MovePrev()
	{
		_nowSelectIndex--;
		if (_nowSelectIndex < 0)
		{
			_nowSelectIndex = 0;
			return;
		}
		if (_isLucy)
		{
			ShowLucy(_skinList[_nowSelectIndex]);
		}
		else
		{
			ShowInfo(_skinList[_nowSelectIndex]);
		}
		ScrollPosSet();
	}

	private void ScrollPosSet()
	{
		float value = _skinList[_nowSelectIndex].GetComponent<RectTransform>().anchoredPosition.x / SR.content.rect.width;
		SR.horizontalScrollbar.value = value;
	}
}
