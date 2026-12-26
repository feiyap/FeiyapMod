using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharStatV4 : UI
{
	public Transform LucyAlign;

	public List<Sprite> LucySkin;

	public GameObject LucyPage;

	public GameObject CharacterPage;

	public GameObject CharacterFace;

	public RectTransform SelectBar;

	public List<RectTransform> Selects;

	public List<GameObject> SelectEffects;

	public List<TextMeshProUGUI> SelectText;

	public Sprite SoulStoneSprite;

	public Sprite SoulStoneDisabledSprite;

	private bool IsOver;

	public int NowSelectNum;

	private float Scroll;

	private bool AlignMouseOn;

	public Image BG;

	public Text LoopNum;

	[Header("프리팹")]
	public GameObject SkillBtn;

	public CharFace FacePrefab;

	public CharStatV4_ArkUpgrade ArkUpgradePrefab;

	[Header("방주 업그레이드")]
	public Transform ArkUpgradeAlign;

	[Header("루시 스킬")]
	public TextMeshProUGUI LucySkillTitle;

	public Transform LucySkillAlign;

	public ScrollRect LucySkillScroll;

	[Header("파티 강화")]
	public Button IncreaseManaBtn;

	public Image IncreaseManaSoulStoneImage;

	public TextMeshProUGUI IncreaseManaSoulStoneText;

	public TextMeshProUGUI IncreaseBtnDesc;

	public Button AddDrawSkillBtn;

	public Image AddDrawSkillSoulStoneImage;

	public TextMeshProUGUI AddDrawSkillSoulStoneText;

	public TextMeshProUGUI AddDrawSkillBtnDesc;

	public SimpleTooltip MPTooltip;

	[Header("파티 상태")]
	public Transform ManaAlign;

	public Sprite ManaSprite;

	public Sprite PlusManaSprite;

	public TextMeshProUGUI DrawNum;

	public TextMeshProUGUI SpeedNum;

	public TextMeshProUGUI GoalTitle;

	public TextMeshProUGUI GoalText;

	public Image BookImage;

	public Sprite ChallengeIcon;

	public Sprite BookIcon;

	public RectTransform GoalRt;

	public GameObject GoalIndexObj;

	public List<Image> GoalBoxList;

	public List<GameObject> GoalList;

	private int GoalIndex;

	public List<TextMeshProUGUI> GoalPadKeyList;

	[Header("파티 정보")]
	public CharFace LucyFace;

	public List<Transform> CharFaceAlignTr;

	public List<CharFace> CharInfos;

	public List<CharFace> FaceInfos = new List<CharFace>();

	[Header("캐릭터 정보")]
	public LocalizationParamsManager ParamSkillNum;

	public PassivePreview PPreview;

	public Image PassiveImage;

	public TextMeshProUGUI PassiveNameText;

	public CharEquipInven Equip;

	public GameObject PassiveKeyObj;

	public GameObject FriendShipLine;

	public GameObject FriendShipObj;

	public List<GameObject> FriendShipIcon = new List<GameObject>();

	public TextMeshProUGUI Hp;

	public Image HpBar;

	public TextMeshProUGUI Name;

	public Image RoleImage;

	public Sprite Role_ATK;

	public Sprite Role_DEF;

	public Sprite Role_SUP;

	public GameObject PassiveLockObj;

	public TextMeshProUGUI RoleText;

	private bool PassiveOn;

	private bool IsSkillMouseOn;

	private GameObject IllustViewObj;

	public int NowCharIndex;

	public TextMeshProUGUI BasicTitle;

	[Header("캐릭터 강화/능력치")]
	public TextMeshProUGUI LevelText;

	public TextMeshProUGUI LevelSoulNum;

	public Transform FixedSkillAlign;

	public Transform CharSkillAlign;

	public ScrollRect CharSkillScroll;

	public TextMeshProUGUI StatNum;

	public TextMeshProUGUI ResistTitle;

	public TextMeshProUGUI ResistText;

	public TextMeshProUGUI SuccessText;

	public bool LevelupOn;

	public Button LevelUpBtn;

	public Image LevelSoulStoneImage;

	public TextMeshProUGUI LevelUpBtnDesc;

	public SimpleTooltip LevelUpTooltip;

	public PadScrollView LucyPSV;

	public PadScrollView PSV;

	public PadScrollView ChangePSV;

	[HideInInspector]
	public bool IsInit;

	[Header("etc")]
	public GameObject ChangeWindow;

	public TextMeshProUGUI ChangeWindowDesc;

	public Transform ChangeWindowAlign;

	public Image ChangeSkillImage;

	public GameObject ChangeWindow_CharSkill;

	public SkillButton NowSelectButton;

	public Button BasicBtn;

	public TextMeshProUGUI BasicBtnText;

	public Button ForgetBtn;

	public TextMeshProUGUI ForgetBtnText;

	public Button CancelBtn;

	public RectTransform ChangeWindow_ForgetBtn;

	public RectTransform ChangeWindow_CancelBtn;

	public ScrollRect ChangeSkillScroll;

	public bool BasicBtnOn = true;

	public bool ForgetBtnOn = true;

	public int FaceNum;

	private int SkillTargetNum;

	private int BtnNum;

	private bool LayoutOn;

	public List<CharStatV4_ArkUpgrade> ArkUpgradeList = new List<CharStatV4_ArkUpgrade>();

	private Dictionary<string, PadLayout> LucyLayouts = new Dictionary<string, PadLayout>();

	public Dictionary<string, PadLayout> CharacterLayouts = new Dictionary<string, PadLayout>();

	private PadLayout ChangeLayout;

	private PadLayout ChangeWindow_CharSkillLayout;

	private List<PadLayout> BeforeLayouts = new List<PadLayout>();

	public Action DeleteFunc;

	private List<RectTransform> ChangeWindowSkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < ChangeWindowAlign.childCount; i++)
			{
				list.Add(ChangeWindowAlign.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> LucySkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < LucySkillAlign.childCount; i++)
			{
				list.Add(LucySkillAlign.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> CharacterSkills
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			list.Add(FixedSkillAlign.GetChild(0).GetComponent<SkillButtonMain>().Skillbutton.GetComponent<RectTransform>());
			for (int i = 0; i < CharSkillAlign.childCount; i++)
			{
				list.Add(CharSkillAlign.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> IncraseBtnRt
	{
		get
		{
			List<RectTransform> result = new List<RectTransform> { IncreaseManaBtn.GetComponent<RectTransform>() };
			if (IncreaseManaBtn.interactable)
			{
				LucyLayouts["IncreaseManaLayout"].UseBox = false;
				return result;
			}
			LucyLayouts["IncreaseManaLayout"].UseBox = true;
			return result;
		}
	}

	private List<RectTransform> AddDrawBtnRt
	{
		get
		{
			List<RectTransform> result = new List<RectTransform> { AddDrawSkillBtn.GetComponent<RectTransform>() };
			if (AddDrawSkillBtn.interactable)
			{
				LucyLayouts["AddDrawLayout"].UseBox = false;
				return result;
			}
			LucyLayouts["AddDrawLayout"].UseBox = true;
			return result;
		}
	}

	private List<RectTransform> CharacterLevelUpBtn
	{
		get
		{
			List<RectTransform> result = new List<RectTransform> { LevelUpBtn.GetComponent<RectTransform>() };
			if (LevelUpBtn.interactable)
			{
				CharacterLayouts["LevelupLayout"].UseBox = false;
				return result;
			}
			CharacterLayouts["LevelupLayout"].UseBox = true;
			return result;
		}
	}

	private List<RectTransform> EquipTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < Equip.Align.transform.childCount; i++)
			{
				list.Add(Equip.Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> BasicBtnTr
	{
		get
		{
			List<RectTransform> result = new List<RectTransform> { BasicBtn.GetComponent<RectTransform>() };
			if (BasicBtn.interactable)
			{
				CharacterLayouts["BasicBtnLayout"].UseBox = false;
				return result;
			}
			CharacterLayouts["BasicBtnLayout"].UseBox = true;
			return result;
		}
	}

	private List<RectTransform> ForgetBtnTr
	{
		get
		{
			List<RectTransform> result = new List<RectTransform> { ForgetBtn.GetComponent<RectTransform>() };
			if (ForgetBtn.interactable)
			{
				CharacterLayouts["ForgetBtnLayout"].UseBox = false;
				return result;
			}
			CharacterLayouts["ForgetBtnLayout"].UseBox = true;
			return result;
		}
	}

	private List<RectTransform> ChangeWindow_CharSkillTr => new List<RectTransform> { ChangeWindow_ForgetBtn, ChangeWindow_CancelBtn };

	private List<RectTransform> ArkUpgradeTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < ArkUpgradeList.Count; i++)
			{
				if (ArkUpgradeList[i].gameObject.activeInHierarchy)
				{
					list.Add(ArkUpgradeList[i].GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public static List<GDESkillData> AllAvailableLucyDrawSkill
	{
		get
		{
			List<GDESkillData> Myskills = new List<GDESkillData>();
			foreach (GDESkillData i in PlayData.ALLSKILLLIST)
			{
				if (!i.NoDrop && (!CharacterSkinData.SwimDLCSkillKeyList.Contains(i.KeyID) || CharacterSkinData.SteamDLCCheck(2780000u)))
				{
					if (i.User == "LucyDraw3" && PlayData.TSavedata.SoulUpgrade.SkillDraw >= 1 && SaveManager.IsUnlock(i))
					{
						Myskills.Add(i);
					}
					else if (i.User == "LucyDraw" && SaveManager.IsUnlock(i) && (i.LucyPartyDraw == "" || PlayData.TSavedata.Party.Find((Character a) => a.KeyData == i.LucyPartyDraw) != null))
					{
						Myskills.Add(i);
					}
				}
			}
			int i2;
			for (i2 = 0; i2 < Myskills.Count; i2++)
			{
				if (Myskills[i2].LucyPartyDraw != "" && PlayData.TSavedata.LucySkills.Find((string a) => a == Myskills[i2].KeyID) != null)
				{
					Myskills.RemoveAt(i2);
					i2--;
				}
			}
			return Myskills;
		}
	}

	public void AlignMouseSet(bool b)
	{
		AlignMouseOn = b;
	}

	public CharFace GetNowCharInfo()
	{
		if (NowSelectNum != 0)
		{
			return null;
		}
		return CharInfos[NowCharIndex];
	}

	public void SetPassive(bool b)
	{
		PassiveOn = b;
	}

	public void SetIsSkillMouseOn(bool b)
	{
		IsSkillMouseOn = b;
	}

	public void SetLevelupOn(bool b)
	{
		LevelupOn = b;
	}

	public void ChangeLayoutToSkill()
	{
		GamepadManager.SetTargetIndex(SkillTargetNum);
		GamepadManager.ChangeLayout(CharacterLayouts["CharacterSkillLayout"]);
	}

	private void PassiveOnOff()
	{
		if (!IsSkillMouseOn)
		{
			if (PassiveOn)
			{
				ToolTipWindow.ToolTipDestroy();
				RemovePassive();
			}
			else
			{
				ShowPassive();
			}
		}
	}

	public void RemovePassive()
	{
		if (NowSelectNum != 0 && (!(CharInfos[NowCharIndex].AllyCharacter != null) || CharInfos[NowCharIndex].AllyCharacter.Dummy || CharInfos[NowCharIndex].AllyCharacter.Info.GetData.PassiveUnlockLV1 || CharInfos[NowCharIndex].AllyCharacter.Info.LV != 1) && PassiveOn)
		{
			PPreview.OnPointerExit(null);
			PassiveOn = false;
			PPreview.enabled = true;
		}
	}

	public void ShowPassive()
	{
		if (NowSelectNum != 0 && (CharInfos[NowCharIndex].AllyCharacter.Info.GetData.PassiveUnlockLV1 || CharInfos[NowCharIndex].AllyCharacter.Info.LV != 1))
		{
			ToolTipWindow.ToolTipDestroy();
			PPreview.OnPointerEnter(null);
			PassiveOn = true;
			PPreview.enabled = false;
		}
	}

	public void OpenIllustView()
	{
		if (!GamepadManager.IsPad || GamepadManager.IsTargetNotItem())
		{
			IllustViewObj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_IllustViewUI, AddressableLoadManager.ManageType.EachStage);
			if (NowSelectNum == 0)
			{
				IllustViewObj.GetComponent<IllustView>().Init(CharacterSkinData.GetLucySkinData().FaceOriginChar_Path);
			}
			else
			{
				IllustViewObj.GetComponent<IllustView>().Init(CharInfos[NowCharIndex].AllyCharacter.Info.GetData);
			}
		}
	}

	private void OnEnable()
	{
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.MainUICanvasOff = true;
		}
		LayoutOn = true;
		RemovePassive();
		BG.color = ((BattleSystem.instance != null || UIManager.BeforeUI.Count > 0 || UIManager.NoneUICheckLIst.Count > 0) ? new Color(0f, 0f, 0f, 0.85f) : new Color(0f, 0f, 0f, 0.2f));
		LoopNum.text = (SaveManager.LoopNum + SaveManager.NowData.TryNum).ToString();
		FaceInfos.ForEach(delegate(CharFace v)
		{
			v.Exit();
		});
		DeleteFunc = null;
		if (GamepadManager.IsPad)
		{
			BeforeLayouts.Clear();
			BeforeLayouts.AddRange(GamepadManager.GetList());
			GamepadManager.GetList().Clear();
			if (PartyInventory.Ins.PassiveLayout != null)
			{
				GamepadManager.Add(PartyInventory.Ins.PassiveLayout);
			}
			GamepadManager.Add(PartyInventory.Ins.InvenLayout);
			GamepadManager.IsLayoutMode = true;
		}
	}

	private void OnDisable()
	{
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.MainUICanvasOff = false;
		}
		LayoutOn = false;
		GamepadManager.GetList().Clear();
		AlignMouseSet(b: false);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = false;
			GamepadManager.GetList().AddRange(BeforeLayouts);
			GamepadManager.RefreshList();
			if (BattleSystem.instance != null)
			{
				GamepadManager.IsLayoutMode = true;
			}
		}
		DeleteFunc?.Invoke();
	}

	public void Init()
	{
		if (!IsInit)
		{
			CharacterInitFirst();
			ArkUpgradeInitFirst();
			GoalInitFirst();
			IsInit = true;
			string faceOriginChar_Path = CharacterSkinData.GetLucySkinData().FaceOriginChar_Path;
			ChildClear.Clear(LucyAlign);
			AddressableLoadManager.Instantiate(faceOriginChar_Path, AddressableLoadManager.ManageType.None, LucyAlign);
		}
		NowSelectNum = -1;
		SelectMouseClick(0);
		if (SaveManager.NowData.TutorialFlags[10])
		{
			TutorialSystem.TutorialFlag(11);
		}
		ResistTitle.text = ScriptLocalization.UI_CharInfo.Resistances;
		BasicTitle.text = "<sprite name=Fix> " + ScriptLocalization.UI_Charinfo.FixedSkill;
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn);
			gameObject.transform.SetParent(LucySkillAlign);
			Misc.UIInit(gameObject);
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = LucySkillScroll;
			}
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
		LucyPSV.MainList = LucySkills.Cast<object>().ToList();
		for (int i = 0; i < 4; i++)
		{
			CharInfos[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < PlayData.Battleallys.Count; j++)
		{
			if (PlayData.Battleallys[j].Info.GetData.Role.Key != GDEItemKeys.CharRole_Role_TempAlly)
			{
				CharInfos[j].gameObject.SetActive(value: true);
				CharInfos[j].InputData(PlayData.Battleallys[j], this, j);
				CharInfos[j].UpdateEquip();
			}
		}
		FaceInfos.Clear();
		FaceInfos.Add(LucyFace);
		foreach (CharFace charInfo in CharInfos)
		{
			if (charInfo.gameObject.activeSelf)
			{
				FaceInfos.Add(charInfo);
			}
		}
		if (LucyLayouts.Count == 0)
		{
			PadLayout padLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(RectTransform),
				LayoutType = typeof(CharStatV4),
				OnlyMoveVertical = true,
				Size = new Vector2(428f, 222f)
			};
			padLayout.Targets.Add(GoalRt);
			LucyLayouts.Add("GoalLayout", padLayout);
			PadLayout value = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(SkillButton),
				LayoutType = typeof(CharStatV4),
				OnlyMoveVertical = true,
				Size = new Vector2(410f, 70f),
				Pos = new Vector3(-5.68f, 0f, 0f)
			};
			LucyLayouts.Add("LucySkillLayout", value);
			PadLayout value2 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false
			};
			LucyLayouts.Add("IncreaseManaLayout", value2);
			PadLayout value3 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false
			};
			LucyLayouts.Add("AddDrawLayout", value3);
			PadLayout value4 = new PadLayout
			{
				ColumnNum = 5,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(CharStatV4_ArkUpgrade),
				LayoutType = typeof(CharStatV4),
				Size = new Vector2(75f, 75f)
			};
			LucyLayouts.Add("ArkLayout", value4);
			PadLayout value5 = new PadLayout
			{
				ColumnNum = 3,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(CharStatV4),
				Size = new Vector2(100f, 100f)
			};
			CharacterLayouts.Add("EquipLayout", value5);
			PadLayout padLayout2 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false
			};
			padLayout2.Targets.Add(BasicBtn.GetComponent<RectTransform>());
			CharacterLayouts.Add("BasicBtnLayout", padLayout2);
			PadLayout padLayout3 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false
			};
			padLayout3.Targets.Add(ForgetBtn.GetComponent<RectTransform>());
			CharacterLayouts.Add("ForgetBtnLayout", padLayout3);
			PadLayout value6 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(SkillButton),
				LayoutType = typeof(CharStatV4),
				OnlyMoveVertical = true,
				Size = new Vector2(410f, 70f),
				Pos = new Vector3(-5.68f, 0f, 0f)
			};
			CharacterLayouts.Add("CharacterSkillLayout", value6);
			PadLayout value7 = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false
			};
			CharacterLayouts.Add("LevelupLayout", value7);
			ChangeLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(SkillButton),
				LayoutType = typeof(CharStatV4),
				Size = new Vector2(410f, 70f),
				Pos = new Vector3(-5.68f, 0f, 0f),
				CanChangeLayout = false
			};
			ChangeWindow_CharSkillLayout = new PadLayout
			{
				ColumnNum = 2,
				Index = GamepadManager.LayoutMax,
				TargetType = typeof(Button),
				LayoutType = typeof(CharStatV4),
				UseBox = false,
				CanChangeLayout = false
			};
		}
		FaceClick(0);
		foreach (CharFace faceInfo in FaceInfos)
		{
			faceInfo.OverLine.SetActive(value: false);
		}
		FaceInfos[0].OverLine.SetActive(value: true);
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Tab)) && UIManager.NowActiveUI == this)
		{
			UIManager.BackButton();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.LeftShift)))
		{
			if (IsSkillMouseOn)
			{
				return;
			}
			if (PassiveOn)
			{
				ToolTipWindow.ToolTipDestroy();
				RemovePassive();
				return;
			}
			ShowPassive();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			OpenIllustView();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.M)))
		{
			FriendShipGiftItemView();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.A)))
		{
			GoalIndexLeft();
		}
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.D)))
		{
			GoalIndexRight();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
		{
			FaceClickPrev();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
		{
			FaceClickNext();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY) && UIManager.NowActiveUI == this)
		{
			UIManager.BackButton();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && GamepadManager.IsTarget_NoItem_or_ItemIsNull())
		{
			OpenIllustView();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			if (GamepadManager.TypeExist(typeof(RewardInven), typeof(SelectSkillList)))
			{
				return;
			}
			FriendShipGiftItemView();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_MENU_KEY))
		{
			if (PassiveOn)
			{
				ToolTipWindow.ToolTipDestroy();
				RemovePassive();
				return;
			}
			ShowPassive();
		}
		if (GamepadManager.Get() == LucyLayouts["GoalLayout"] && GamepadManager.IsPad)
		{
			if (GoalPadKeyList[0].color.a != 1f)
			{
				GoalPadKeyList[0].color = new Color(1f, 1f, 1f, 1f);
				GoalPadKeyList[1].color = new Color(1f, 1f, 1f, 1f);
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
			{
				GoalIndexLeft();
			}
			if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				GoalIndexRight();
			}
		}
		else if (GoalPadKeyList[0].color.a != 0.5f)
		{
			GoalPadKeyList[0].color = new Color(1f, 1f, 1f, 0.5f);
			GoalPadKeyList[1].color = new Color(1f, 1f, 1f, 0.5f);
		}
	}

	private void CharacterInitFirst()
	{
		for (int i = 0; i < 4; i++)
		{
			CharInfos.Add(UnityEngine.Object.Instantiate(FacePrefab, CharFaceAlignTr[i]));
			CharInfos[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
			CharInfos[i].gameObject.SetActive(value: false);
		}
	}

	private void ArkUpgradeInitFirst()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.ArkUpgrade, out dataKeys);
		List<GDEArkUpgradeData> list = new List<GDEArkUpgradeData>();
		foreach (string item2 in dataKeys)
		{
			if (!(item2 == "Vending2"))
			{
				GDEArkUpgradeData item = new GDEArkUpgradeData(item2);
				list.Add(item);
			}
		}
		foreach (GDEArkUpgradeData item3 in list)
		{
			if (SaveManager.IsUnlock(item3.Key))
			{
				CharStatV4_ArkUpgrade charStatV4_ArkUpgrade = UnityEngine.Object.Instantiate(ArkUpgradePrefab, ArkUpgradeAlign);
				charStatV4_ArkUpgrade.Init(item3);
				ArkUpgradeList.Add(charStatV4_ArkUpgrade);
			}
		}
	}

	public void DrawUpgrade()
	{
		if (AddDrawSkillBtn.interactable)
		{
			MasterAudio.PlaySound("SE_ClickButton");
			PlayData.Soul -= PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw];
			PlayData.TSavedata.SoulUpgrade.SkillDraw++;
			List<Skill> skills = ReturnLucyDrawCard();
			SkillButton.SkillClickDel skillClickDel = LucySkillAdd;
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, skills, skillClickDel);
		}
	}

	public void MPUpgrade()
	{
		if (!IncreaseManaBtn.interactable || PlayData.TSavedata.SoulUpgrade.AP >= 5)
		{
			return;
		}
		MasterAudio.PlaySound("SE_ClickButton");
		PlayData.Soul -= PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP];
		PlayData.TSavedata.SoulUpgrade.AP++;
		MasterAudio.PlaySound("SE_MpRe");
		for (int i = 0; i < ManaAlign.transform.childCount; i++)
		{
			ManaAlign.transform.GetChild(i).GetComponent<Image>().sprite = ManaSprite;
		}
		for (int j = 0; j < PlayData.AP; j++)
		{
			ManaAlign.transform.GetChild(j).gameObject.SetActive(value: true);
		}
		List<IP_ManaUp> list = new List<IP_ManaUp>();
		if (PlayData.TSavedata.SpRule != null)
		{
			list.Add(PlayData.TSavedata.SpRule as IP_ManaUp);
		}
		foreach (IP_ManaUp item in list)
		{
			item?.ManaUp();
		}
	}

	public void ManaAlignShow()
	{
		IsOver = true;
		ManaAlign.transform.GetChild(PlayData.AP).GetComponent<Image>().sprite = PlusManaSprite;
		ManaAlign.transform.GetChild(PlayData.AP).gameObject.SetActive(value: true);
	}

	public void ManaAlignHide()
	{
		IsOver = false;
		for (int i = PlayData.AP; i < ManaAlign.transform.childCount; i++)
		{
			ManaAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			ManaAlign.transform.GetChild(i).GetComponent<Image>().sprite = ManaSprite;
		}
	}

	public static List<Skill> ReturnLucyDrawCard(int returnNum = 3)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		list2.AddRange(AllAvailableLucyDrawSkill);
		for (int i = 0; i < returnNum; i++)
		{
			GDESkillData gDESkillData = list2.Random(RandomClassKey.LucyDraw);
			list2.Remove(gDESkillData);
			if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(gDESkillData.Key);
			}
			list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		}
		return list;
	}

	private void LucySkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn);
			gameObject.transform.SetParent(LucySkillAlign);
			Misc.UIInit(gameObject);
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = LucySkillScroll;
			}
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.ChangeLayout(LucyLayouts["AddDrawLayout"]);
		}
	}

	private void Update()
	{
		UIEnableSetting();
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			BookImage.sprite = BookIcon;
		}
		else
		{
			BookImage.sprite = ChallengeIcon;
		}
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key != GDEItemKeys.SpecialRule_Story_AzarSolo && !string.IsNullOrEmpty(PlayData.TSavedata.SpRule.Key))
		{
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			GoalTitle.text = gDESpecialRuleData.Name;
		}
		else if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode || SaveManager.NowData.storydata.IsQuestOn)
		{
			GoalTitle.text = ScriptLocalization.System_Goal.Goal;
		}
		else if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			GoalTitle.text = ScriptLocalization.System_Mode.Free;
		}
		GoalText.text = Goal.GoalText;
		GoalBoxList[0].gameObject.SetActive(PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && !BookImage.gameObject.activeInHierarchy);
		GoalBoxList[1].gameObject.SetActive(SaveManager.NowData.storydata.IsMonkQuestPlaying);
		GoalBoxList[2].gameObject.SetActive(SaveManager.NowData.storydata.IsCasinoQuestPlaying);
		GoalBoxList[3].gameObject.SetActive(SaveManager.NowData.storydata.IsJohanQuestPlaying);
		if (!PlayData.TSavedata.CasinoDLCTicketGet)
		{
			GoalList[2].GetComponent<TextMeshProUGUI>().text = ScriptLocalization.System_Goal.CasinoQuest;
		}
		else
		{
			GoalList[2].GetComponent<TextMeshProUGUI>().text = ScriptLocalization.System_Goal.CasinoQuest_2;
		}
		if (!PlayData.TSavedata.TheInquisition)
		{
			GoalList[3].GetComponent<TextMeshProUGUI>().text = ScriptLocalization.System_Goal.JohanQuest;
		}
		else
		{
			GoalList[3].GetComponent<TextMeshProUGUI>().text = ScriptLocalization.System_Goal.JohanQuest_2;
		}
		int skillMinNum = PlayData.TSavedata.SkillMinNum;
		if (CharInfos[NowCharIndex].AllyCharacter != null)
		{
			if (CharInfos[NowCharIndex].AllyCharacter.Info.SkillDatas.Count <= skillMinNum)
			{
				ForgetBtnOn = false;
				ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = string.Format(ScriptLocalization.UI_CharInfo.CantSkillChange, skillMinNum + 1);
			}
			else if (BattleSystem.instance != null)
			{
				ForgetBtnOn = false;
			}
			else
			{
				ForgetBtnOn = true;
				ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = "";
			}
			if (!Misc.NullCheck(CharInfos[NowCharIndex].AllyCharacter.Info.GetData.FixedBasicSkill))
			{
				BasicBtnOn = false;
			}
			else if (BattleSystem.instance != null)
			{
				BasicBtnOn = false;
			}
			else
			{
				BasicBtnOn = true;
			}
		}
		if (ChangeWindow.activeInHierarchy && GamepadManager.IsPad)
		{
			if (ChangeWindow_CharSkill.activeInHierarchy)
			{
				if (GamepadManager.Get() != ChangeWindow_CharSkillLayout)
				{
					GamepadManager.ChangeLayout(ChangeWindow_CharSkillLayout);
				}
			}
			else if (GamepadManager.Get() != ChangeLayout)
			{
				GamepadManager.ChangeLayout(ChangeLayout);
			}
		}
		if (NowSelectNum == 0)
		{
			LucyLayouts["LucySkillLayout"].Targets = LucySkills;
			LucyLayouts["IncreaseManaLayout"].Targets = IncraseBtnRt;
			LucyLayouts["AddDrawLayout"].Targets = AddDrawBtnRt;
			LucyLayouts["ArkLayout"].Targets = ArkUpgradeTrs;
		}
		else if (NowSelectNum == 1)
		{
			CharacterLayouts["EquipLayout"].Targets = EquipTrs;
			CharacterLayouts["BasicBtnLayout"].Targets = BasicBtnTr;
			CharacterLayouts["ForgetBtnLayout"].Targets = ForgetBtnTr;
			CharacterLayouts["CharacterSkillLayout"].Targets = CharacterSkills;
			CharacterLayouts["LevelupLayout"].Targets = CharacterLevelUpBtn;
			ChangeWindow_CharSkillLayout.Targets = ChangeWindow_CharSkillTr;
			if (ChangeWindowSkills.Count > 0 && ChangeWindow.activeInHierarchy)
			{
				ChangeLayout.Targets = ChangeWindowSkills;
			}
		}
		if (GamepadManager.IsPad)
		{
			IsSkillMouseOn = false;
			if (NowSelectNum == 0)
			{
				PSV.enabled = false;
				if (GamepadManager.Get() == LucyLayouts["LucySkillLayout"])
				{
					LucyPSV.enabled = true;
				}
				else
				{
					LucyPSV.enabled = false;
				}
			}
			if (NowSelectNum == 1)
			{
				LucyPSV.enabled = false;
				if (GamepadManager.Get() == CharacterLayouts["CharacterSkillLayout"])
				{
					PSV.enabled = true;
				}
				else
				{
					PSV.enabled = false;
				}
			}
		}
		InputKey();
	}

	private void InputKey()
	{
		if (!ChangeWindow.activeSelf && base.GetThisActive && !AlignMouseOn)
		{
			Scroll = Input.GetAxis("Mouse ScrollWheel");
			if (Scroll < 0f)
			{
				FaceClickNext();
			}
			else if (Scroll > 0f)
			{
				FaceClickPrev();
			}
		}
	}

	private void UIEnableSetting()
	{
		_ = PlayData.AP;
		float num = PlayData.PartySpeed;
		float num2 = PlayData.GetDraw;
		SpeedNum.text = num.ToString();
		DrawNum.text = num2.ToString();
		if (CharInfos[NowCharIndex].AllyCharacter != null && !CharInfos[NowCharIndex].AllyCharacter.Dummy && !CharInfos[NowCharIndex].AllyCharacter.Info.GetData.PassiveUnlockLV1 && CharInfos[NowCharIndex].AllyCharacter.Info.LV == 1)
		{
			PassiveLockObj.SetActive(value: true);
			PassiveKeyObj.SetActive(value: false);
			PPreview.enabled = false;
		}
		else
		{
			PassiveLockObj.SetActive(value: false);
			PassiveKeyObj.SetActive(value: true);
		}
		if (PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP] <= PlayData.Soul && BattleSystem.instance == null && PlayData.TSavedata.SoulUpgrade.AP < 5)
		{
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.PartyManaUnlock)
			{
				IncreaseManaBtn.interactable = true;
			}
			else if (PlayData.TSavedata.SoulUpgrade.AP == 1)
			{
				int num3 = 0;
				foreach (Character item in PlayData.TSavedata.Party)
				{
					if (item.LV != 1)
					{
						num3++;
					}
				}
				if (num3 <= 2)
				{
					IncreaseManaBtn.interactable = false;
					MPTooltip.enabled = true;
					MPTooltip.TooltipString = ScriptLocalization.UI.MPUpLv_1;
				}
				else
				{
					IncreaseManaBtn.interactable = true;
					MPTooltip.enabled = false;
				}
			}
			else if (PlayData.TSavedata.SoulUpgrade.AP == 2)
			{
				if (PlayData.TSavedata.Party.Count <= 3 || PlayData.TSavedata.Party.Find((Character a) => a.LV <= 2) != null)
				{
					IncreaseManaBtn.interactable = false;
					MPTooltip.enabled = true;
					MPTooltip.TooltipString = ScriptLocalization.UI.MPUpLv_2;
				}
				else
				{
					IncreaseManaBtn.interactable = true;
					MPTooltip.enabled = false;
				}
			}
			else
			{
				IncreaseManaBtn.interactable = true;
				MPTooltip.enabled = false;
			}
		}
		else
		{
			IncreaseManaBtn.interactable = false;
		}
		if (PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw] <= PlayData.Soul && BattleSystem.instance == null && PlayData.TSavedata.SoulUpgrade.SkillDraw < 8)
		{
			AddDrawSkillBtn.interactable = true;
		}
		else
		{
			AddDrawSkillBtn.interactable = false;
		}
		if (!IsOver)
		{
			for (int num4 = 0; num4 < ManaAlign.transform.childCount; num4++)
			{
				if (num4 < PlayData.AP)
				{
					ManaAlign.transform.GetChild(num4).gameObject.SetActive(value: true);
				}
				else
				{
					ManaAlign.transform.GetChild(num4).gameObject.SetActive(value: false);
				}
			}
		}
		LucySkillTitle.text = ScriptLocalization.System_Item.LucySkill + " (" + LucySkillAlign.childCount + ") ";
		IncreaseManaSoulStoneImage.sprite = (IncreaseManaBtn.interactable ? SoulStoneSprite : SoulStoneDisabledSprite);
		AddDrawSkillSoulStoneImage.sprite = (AddDrawSkillBtn.interactable ? SoulStoneSprite : SoulStoneDisabledSprite);
		LevelSoulStoneImage.sprite = (LevelUpBtn.interactable ? SoulStoneSprite : SoulStoneDisabledSprite);
		IncreaseManaSoulStoneText.color = (IncreaseManaBtn.interactable ? Color.white : Misc.HexColor("5c5c5c"));
		AddDrawSkillSoulStoneText.color = (AddDrawSkillBtn.interactable ? Color.white : Misc.HexColor("5c5c5c"));
		LevelSoulNum.color = (LevelUpBtn.interactable ? Color.white : Misc.HexColor("5c5c5c"));
		IncreaseBtnDesc.color = (IncreaseManaBtn.interactable ? Color.white : Misc.HexColor("8e8e8e"));
		AddDrawSkillBtnDesc.color = (AddDrawSkillBtn.interactable ? Color.white : Misc.HexColor("8e8e8e"));
		LevelUpBtnDesc.color = (LevelUpBtn.interactable ? Color.white : Misc.HexColor("8e8e8e"));
		LevelUpTooltip.enabled = !LevelUpBtn.interactable;
		IncreaseManaSoulStoneText.text = PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP].ToString();
		AddDrawSkillSoulStoneText.text = PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw].ToString();
		BasicBtn.interactable = BasicBtnOn;
		ForgetBtn.interactable = ForgetBtnOn;
		BasicBtnText.color = (BasicBtn.interactable ? Color.white : Misc.HexColor("5c5c5c"));
		BasicBtnText.text = ScriptLocalization.UI_Charinfo.FixedSkill + " " + ScriptLocalization.UI_CharInfo.BasicSkillChange;
		ForgetBtnText.color = (ForgetBtn.interactable ? Color.white : Misc.HexColor("5c5c5c"));
		BookImage.gameObject.SetActive((PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode && !SaveManager.NowData.storydata.IsQuestOn) || (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key != GDEItemKeys.SpecialRule_Story_AzarSolo));
		for (int num5 = 0; num5 < PlayData.TSavedata.Party.Count; num5++)
		{
			Character character = PlayData.TSavedata.Party[num5];
			CharInfos[num5].SetLevelUpAlarm(character.UpgradeStoneNum <= PlayData.Soul && BattleSystem.instance == null && character.LV < Character.MAXLV);
		}
		LucyFace.SetLevelUpAlarm(AddDrawSkillBtn.interactable || IncreaseManaBtn.interactable);
	}

	public void ChangeLayoutToBtn()
	{
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(CharacterLayouts["LevelupLayout"], IndexChange: true);
		}
	}

	public void FriendShipGiftItemView()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.GiftUI, AddressableLoadManager.ManageType.EachStage);
	}

	public void OpenPage(int num)
	{
		NowSelectNum = num;
		if (num == 0)
		{
			LucyPage.SetActive(value: true);
			CharacterPage.SetActive(value: false);
			CharacterFace.SetActive(value: false);
			string faceOriginChar_Path = CharacterSkinData.GetLucySkinData().FaceOriginChar_Path;
			ChildClear.Clear(LucyAlign);
			AddressableLoadManager.Instantiate(faceOriginChar_Path, AddressableLoadManager.ManageType.None, LucyAlign);
			if (PlayData.TSavedata.SpRule == null || !(PlayData.TSavedata.SpRule is SR_Solo))
			{
				foreach (CharFace charInfo in CharInfos)
				{
					charInfo.Equip.ItemUpdateFromInven();
					charInfo.Equip.GetComponent<CanvasGroup>().alpha = 1f;
				}
			}
			if (LayoutOn)
			{
				GamepadManager.GetList().Clear();
				if (PartyInventory.Ins.PassiveLayout != null)
				{
					GamepadManager.Add(PartyInventory.Ins.PassiveLayout);
				}
				GamepadManager.Add(PartyInventory.Ins.InvenLayout);
				foreach (PadLayout value in LucyLayouts.Values)
				{
					value.Index = GamepadManager.LayoutMax;
					GamepadManager.Add(value);
				}
				GamepadManager.SetTargetIndex(0);
				if (GamepadManager.IsPad)
				{
					UIManager.inst.StartCoroutine(Co_ChangeLayout(LucyLayouts["IncreaseManaLayout"], IndexChange: true));
				}
			}
		}
		else
		{
			LucyPage.SetActive(value: false);
			CharacterPage.SetActive(value: true);
			CharacterFace.SetActive(value: true);
			CharInfos[0].Init();
			foreach (CharFace charInfo2 in CharInfos)
			{
				charInfo2.UpdateEquip();
			}
			if (LayoutOn)
			{
				GamepadManager.GetList().Clear();
				if (PartyInventory.Ins.PassiveLayout != null)
				{
					GamepadManager.Add(PartyInventory.Ins.PassiveLayout);
				}
				GamepadManager.Add(PartyInventory.Ins.InvenLayout);
				foreach (PadLayout value2 in CharacterLayouts.Values)
				{
					GamepadManager.Add(value2);
				}
			}
		}
		float x = Selects[num].GetComponent<RectTransform>().anchoredPosition.x;
		SelectBar.DOAnchorPosX(x, 0.15f);
	}

	public void UpdateCharEquip()
	{
		foreach (CharFace charInfo in CharInfos)
		{
			charInfo.UpdateEquip();
		}
	}

	public IEnumerator Co_ChangeLayout(PadLayout p, bool IndexChange = false)
	{
		yield return null;
		GamepadManager.ChangeLayout(p, IndexChange);
	}

	public void SelectMouseOver(int num)
	{
		SelectEffects[num].SetActive(value: true);
		SelectText[num].color = Color.white;
	}

	public void SelectMouseExit(int num)
	{
		if (num != NowSelectNum)
		{
			SelectEffects[num].SetActive(value: false);
			SelectText[num].color = Misc.HexColor("8b8b8b");
		}
	}

	public void SelectMouseClick(int num)
	{
		if (num == NowSelectNum)
		{
			return;
		}
		foreach (GameObject selectEffect in SelectEffects)
		{
			selectEffect.SetActive(value: false);
		}
		foreach (TextMeshProUGUI item in SelectText)
		{
			item.color = Misc.HexColor("8b8b8b");
		}
		SelectEffects[num].SetActive(value: true);
		SelectText[num].color = Color.white;
		OpenPage(num);
	}

	private void FaceClick(int i)
	{
		FaceNum = i;
		FaceInfos[i].Click();
	}

	public void FaceClickNext()
	{
		FaceNum++;
		if (FaceNum > FaceInfos.Count - 1)
		{
			FaceNum = 0;
		}
		FaceInfos[FaceNum].Click();
	}

	public void FaceClickPrev()
	{
		FaceNum--;
		if (FaceNum < 0)
		{
			FaceNum = FaceInfos.Count - 1;
		}
		FaceInfos[FaceNum].Click();
	}

	public void SkillUPdate()
	{
		UIManager.inst.StartCoroutine(_SkillUPdate());
	}

	private IEnumerator _SkillUPdate()
	{
		yield return new WaitForFixedUpdate();
		if (!base.GetThisActive)
		{
			yield break;
		}
		CharInfos[NowCharIndex].Init();
		ParamSkillNum.SetParameterValue("SkillNum", PlayData.Battleallys[NowCharIndex].Skills.Count.ToString());
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn);
			gameObject.transform.SetParent(LucySkillAlign);
			Misc.UIInit(gameObject);
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = LucySkillScroll;
			}
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
	}

	public void ToBasicSkill(SkillButton Mybutton)
	{
		CharInfoSkillData charInfoSkillData = new CharInfoSkillData();
		foreach (CharInfoSkillData skillData in Mybutton.CharData.Info.SkillDatas)
		{
			if (skillData == Mybutton.Myskill.CharinfoSkilldata)
			{
				charInfoSkillData = skillData;
				Mybutton.CharData.Info.SkillDatas.Remove(skillData);
				break;
			}
		}
		Mybutton.MainAni.Play("SkillButton_Waste");
		CharInfoSkillData basicSkill = CharInfos[NowCharIndex].AllyCharacter.Info.BasicSkill;
		if (basicSkill != null)
		{
			CharInfos[NowCharIndex].AllyCharacter.Info.SkillDatas.Add(basicSkill.DeepClone());
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn, FixedSkillAlign);
			gameObject.transform.SetParent(CharSkillAlign.transform);
			Misc.UIInit(gameObject);
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = LucySkillScroll;
			}
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(basicSkill.CreateSkill(CharInfos[NowCharIndex].AllyCharacter, PlayData.TempBattleTeam));
		}
		CharInfos[NowCharIndex].AllyCharacter.Info.BasicSkill = charInfoSkillData.DeepClone();
		CharInfos[NowCharIndex].AllyCharacter.BasicSkill = charInfoSkillData.CreateSkill(CharInfos[NowCharIndex].AllyCharacter, PlayData.TempBattleTeam);
		CharInfos[NowCharIndex].Init();
		ParamSkillNum.SetParameterValue("SkillNum", CharInfos[NowCharIndex].AllyCharacter.Skills.Count.ToString());
		ChildClear.Clear(ChangeWindowAlign);
		GamepadManager.Remove(ChangeLayout);
		GamepadManager.SetTargetIndex(0);
		UIManager.inst.StartCoroutine(Co_ChangeLayout(CharacterLayouts["BasicBtnLayout"], IndexChange: true));
		ChangeWindow.SetActive(value: false);
		ChangePSV.enabled = false;
	}

	public void ForgetSkill(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && Mybutton.Myskill.MySkill.KeyID != "S_SacrificeSkill")
		{
			NowSelectButton = Mybutton;
			string text = CharacterSkinData.GetIllustChangePath(Mybutton.Myskill.Master.Info.KeyData, Mybutton.Myskill.MySkill.KeyID, 0);
			if (text.IsEmpty())
			{
				text = Mybutton.Myskill.MySkill.Image_0_Path;
			}
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, ChangeSkillImage);
			ChangeWindow_CharSkill.SetActive(value: true);
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.IsLayoutMode = true;
				GamepadManager.ChangeLayout(ChangeWindow_CharSkillLayout);
			}
			return;
		}
		for (int i = 0; i < Mybutton.CharData.Info.SkillDatas.Count; i++)
		{
			if (Mybutton.Myskill.CharinfoSkilldata != null && Mybutton.CharData.Info.SkillDatas[i] == Mybutton.Myskill.CharinfoSkilldata)
			{
				Mybutton.CharData.Info.SkillDatas.RemoveAt(i);
				break;
			}
		}
		Mybutton.MainAni.Play("SkillButton_Waste");
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)))
		{
			foreach (CharInfoSkillData item in (PlayData.TSavedata.SpRule as SR_AllRandom).SaveSkill)
			{
				if (Mybutton.Myskill.CharinfoSkilldata != null && item == Mybutton.Myskill.CharinfoSkilldata)
				{
					(PlayData.TSavedata.SpRule as SR_AllRandom).SkillRemove(item);
					break;
				}
			}
		}
		CharInfos[NowCharIndex].Init();
		ParamSkillNum.SetParameterValue("SkillNum", CharInfos[NowCharIndex].AllyCharacter.Skills.Count.ToString());
		ChildClear.Clear(ChangeWindowAlign);
		GamepadManager.Remove(ChangeLayout);
		GamepadManager.SetTargetIndex(0);
		UIManager.inst.StartCoroutine(Co_ChangeLayout(CharacterLayouts["ForgetBtnLayout"], IndexChange: true));
		ChangeWindow.SetActive(value: false);
		ChangePSV.enabled = false;
	}

	public void ForgetSkill()
	{
		for (int i = 0; i < NowSelectButton.CharData.Info.SkillDatas.Count; i++)
		{
			if (NowSelectButton.Myskill.CharinfoSkilldata != null && NowSelectButton.CharData.Info.SkillDatas[i] == NowSelectButton.Myskill.CharinfoSkilldata)
			{
				NowSelectButton.CharData.Info.SkillDatas.RemoveAt(i);
				break;
			}
		}
		NowSelectButton.MainAni.Play("SkillButton_Waste");
		CharInfos[NowCharIndex].Init();
		ParamSkillNum.SetParameterValue("SkillNum", CharInfos[NowCharIndex].AllyCharacter.Skills.Count.ToString());
		ChildClear.Clear(ChangeWindowAlign);
		GamepadManager.Remove(ChangeLayout);
		GamepadManager.Remove(ChangeWindow_CharSkillLayout);
		UIManager.inst.StartCoroutine(Co_ChangeLayout(CharacterLayouts["ForgetBtnLayout"], IndexChange: true));
		ChangeWindow_CharSkill.SetActive(value: false);
		ChangeWindow.SetActive(value: false);
		ChangePSV.enabled = false;
	}

	public void SkillSelectAct(SkillButton Mybutton)
	{
		if (!(BattleSystem.instance != null))
		{
			string text = CharacterSkinData.GetIllustChangePath(Mybutton.Myskill.Master.Info.KeyData, Mybutton.Myskill.MySkill.KeyID, 0);
			if (text.IsEmpty())
			{
				text = Mybutton.Myskill.MySkill.Image_0_Path;
			}
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, ChangeSkillImage);
			int skillMinNum = PlayData.TSavedata.SkillMinNum;
			if (Mybutton.CharData.Info.SkillDatas.Count <= skillMinNum)
			{
				ForgetBtnOn = false;
				ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = string.Format(ScriptLocalization.UI_CharInfo.CantSkillChange, skillMinNum + 1);
			}
			else if (Mybutton.Myskill.CharinfoSkilldata.SKillExtended != null)
			{
				ForgetBtnOn = false;
				ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_CharInfo.CantSkillChange2;
			}
			else
			{
				ForgetBtnOn = true;
				ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = "";
			}
			SkillTargetNum = GamepadManager.GetTargetIndex();
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(ChangeLayout, IndexChange: true);
		}
	}

	public void BasicSkillChangeBtn()
	{
		if (!BasicBtn.interactable)
		{
			return;
		}
		ChangeWindowDesc.text = "<sprite name=Fix> " + ScriptLocalization.UI_CharInfo.SelectBasicSkill;
		ChangeWindow.SetActive(value: true);
		List<GameObject> list = new List<GameObject>();
		List<Skill> list2 = new List<Skill>();
		foreach (Skill skill in CharInfos[NowCharIndex].AllyCharacter.Skills)
		{
			if (skill.CharinfoSkilldata.SKillExtended == null && !skill.MySkill.NoBasicSkill)
			{
				list2.Add(skill);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		foreach (Skill item in list2)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn, ChangeWindowAlign);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(item);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.ClickDelegate = ToBasicSkill;
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = ChangeSkillScroll;
			}
			list.Add(gameObject);
		}
		ChangePSV.enabled = true;
		ChangePSV.MainList = list.Cast<object>().ToList();
		BtnNum = 0;
		ChangeLayout.Targets = ChangeWindowSkills;
		GamepadManager.Add(ChangeLayout);
		GamepadManager.SetTargetIndex(0);
		UIManager.inst.StartCoroutine(Co_ChangeLayout(ChangeLayout, IndexChange: true));
	}

	public void ForgetSkillChangeBtn()
	{
		if (!ForgetBtnOn)
		{
			return;
		}
		ChangeWindowDesc.text = "<sprite name=Forget> " + ScriptLocalization.UI_CharInfo.SelectForgetSkill;
		ChangeWindow.SetActive(value: true);
		List<GameObject> list = new List<GameObject>();
		List<Skill> list2 = new List<Skill>();
		foreach (Skill skill in CharInfos[NowCharIndex].AllyCharacter.Skills)
		{
			if (skill.CharinfoSkilldata.SKillExtended == null)
			{
				list2.Add(skill);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		foreach (Skill item in list2)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(SkillBtn, ChangeWindowAlign);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(item);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.ClickDelegate = ForgetSkill;
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = ChangeSkillScroll;
			}
			list.Add(gameObject);
		}
		ChangePSV.enabled = true;
		ChangePSV.MainList = list.Cast<object>().ToList();
		BtnNum = 1;
		ChangeLayout.Targets = ChangeWindowSkills;
		GamepadManager.Add(ChangeLayout);
		GamepadManager.SetTargetIndex(0);
		UIManager.inst.StartCoroutine(Co_ChangeLayout(ChangeLayout, IndexChange: true));
	}

	public override void Delete()
	{
		ToolTipWindow.ToolTipDestroy();
		if (PassiveOn)
		{
			RemovePassive();
		}
		else if (ChangeWindow.activeSelf)
		{
			if (!ChangeWindow_CharSkill.activeInHierarchy)
			{
				ChangeWindow.SetActive(value: false);
				ChildClear.Clear(ChangeWindowAlign);
				GamepadManager.Remove(ChangeLayout);
				GamepadManager.SetTargetIndex(0);
				if (BtnNum == 0)
				{
					GamepadManager.ChangeLayout(CharacterLayouts["BasicBtnLayout"], IndexChange: true);
				}
				else if (BtnNum == 1)
				{
					GamepadManager.ChangeLayout(CharacterLayouts["ForgetBtnLayout"], IndexChange: true);
				}
			}
		}
		else
		{
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = false;
			}
			if (FieldSystem.instance != null)
			{
				FieldSystem.instance.MainUICanvasOff = false;
			}
			UIManager.inst.StartCoroutine(Co_DelayClose());
		}
	}

	public override void SelfDestroy()
	{
		Delete();
	}

	private IEnumerator Co_DelayClose()
	{
		yield return null;
		UIManager.CharstatClose();
	}

	private void GoalInitFirst()
	{
		int num = 0;
		if (!PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
			{
				num++;
			}
			if (num == 0)
			{
				GoalIndexRight();
			}
			if (SaveManager.NowData.storydata.IsMonkQuestPlaying)
			{
				num++;
			}
			if (SaveManager.NowData.storydata.IsCasinoQuestPlaying)
			{
				num++;
			}
			if (SaveManager.NowData.storydata.IsJohanQuestPlaying)
			{
				num++;
			}
		}
		if (num == 0 || num == 1)
		{
			GoalIndexObj.SetActive(value: false);
			GoalText.gameObject.SetActive(value: false);
		}
		else
		{
			GoalIndexObj.SetActive(value: true);
		}
		if (PlayData.SpRuleCheck(typeof(Story_AzarSolo)))
		{
			GoalIndexObj.SetActive(value: false);
		}
	}

	private void GoalIndexAct()
	{
		for (int i = 0; i < GoalList.Count; i++)
		{
			GoalBoxList[i].color = Misc.HexColor("505050FF");
			GoalList[i].SetActive(value: false);
		}
		GoalBoxList[GoalIndex].color = Misc.HexColor("AFBEFFFF");
		GoalList[GoalIndex].SetActive(value: true);
	}

	public void GoalIndexLeft()
	{
		if ((PlayData.TSavedata.NowPlayMode != EPlayMode.FreeMode || SaveManager.NowData.storydata.IsQuestOn) && !PlayData.TSavedata.CantStoryAndAchievethisrun && !PlayData.SpRuleCheck(typeof(Story_AzarSolo)))
		{
			GoalIndex--;
			if (GoalIndex < 0)
			{
				GoalIndex = GoalList.Count - 1;
			}
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode && GoalIndex == 0)
			{
				GoalIndexLeft();
			}
			else if (!SaveManager.NowData.storydata.IsMonkQuestPlaying && GoalIndex == 1)
			{
				GoalIndexLeft();
			}
			else if (!SaveManager.NowData.storydata.IsCasinoQuestPlaying && GoalIndex == 2)
			{
				GoalIndexLeft();
			}
			else if (!SaveManager.NowData.storydata.IsJohanQuestPlaying && GoalIndex == 3)
			{
				GoalIndexLeft();
			}
			else
			{
				GoalIndexAct();
			}
		}
	}

	public void GoalIndexRight()
	{
		if ((PlayData.TSavedata.NowPlayMode != EPlayMode.FreeMode || SaveManager.NowData.storydata.IsQuestOn) && !PlayData.TSavedata.CantStoryAndAchievethisrun && !PlayData.SpRuleCheck(typeof(Story_AzarSolo)))
		{
			GoalIndex++;
			if (GoalIndex > GoalList.Count - 1)
			{
				GoalIndex = 0;
			}
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode && GoalIndex == 0)
			{
				GoalIndexRight();
			}
			else if (!SaveManager.NowData.storydata.IsMonkQuestPlaying && GoalIndex == 1)
			{
				GoalIndexRight();
			}
			else if (!SaveManager.NowData.storydata.IsCasinoQuestPlaying && GoalIndex == 2)
			{
				GoalIndexRight();
			}
			else if (!SaveManager.NowData.storydata.IsJohanQuestPlaying && GoalIndex == 3)
			{
				GoalIndexRight();
			}
			else
			{
				GoalIndexAct();
			}
		}
	}
}
