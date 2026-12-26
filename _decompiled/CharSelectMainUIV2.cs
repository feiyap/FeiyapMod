using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharSelectMainUIV2 : UI
{
	public List<CharSelectShow> ShowImages;

	public Transform FaceAlign;

	public Sprite DealIcon;

	public Sprite HealIcon;

	public Sprite TankIcon;

	public TextMeshProUGUI ShowText;

	public TextMeshProUGUI RecruitText;

	private bool RecruitUpdate;

	private string NowShowRole;

	private int AllNum;

	private int ShowNum;

	public ScrollRect sRect;

	public Transform Align;

	public CharSelectButtonV2 CharSelectButtonV2Prefab;

	public Transform TextAlign;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI Position;

	public Image PositionIcon;

	public Animator InfoAni;

	public List<SelectedAllyV2> Selected;

	public List<CharSelectButtonV2> CharButtons = new List<CharSelectButtonV2>();

	public List<GDECharacterData> CharDatas = new List<GDECharacterData>();

	private List<GameObject> BoxList = new List<GameObject>();

	public Image PassiveImage;

	public TextMeshProUGUI PassiveName;

	public PassivePreview Preview;

	public TextMeshProUGUI CharacterDesc;

	public Image DifficultyIcon;

	public Image ModeIcon;

	public Image ChallengeIcon;

	public InventoryManager SavedItemManager;

	public SimpleTooltip SpruleTooltip;

	public GameObject DifficultyObj;

	public GameObject ModeObj;

	public GameObject ModeIconObj;

	public GameObject ChallengeObj;

	public GameObject ChallengeIconObj;

	public GameObject SavedItemObj;

	public GameObject SavedItemIconObj;

	public GameObject OptionChangeTextFGObj;

	public Sprite Difficulty_Normal;

	public Sprite Difficulty_Expert;

	public TextMeshProUGUI DifficultyDesc;

	public Sprite Mode_Adventure;

	public Sprite Mode_Normal;

	public HorizontalLayoutGroup KeyAlign;

	public TextMeshProUGUI ESCKeyDesc;

	public GameObject ApplyBtn;

	public GameObject RecruitBtn;

	public GameObject RecruitCancelBtn;

	public GameObject SpRuleApplyBtn;

	public GameObject CharacterSkinBtn;

	public GameObject Info;

	public GameObject LockObj;

	public TextMeshProUGUI UnlockText;

	public GameObject StoryModeImageObj;

	public GameObject FriendShipLine;

	public GameObject FriendShipObj;

	public List<GameObject> FriendShipIcon = new List<GameObject>();

	public int AllCharNum = 20;

	public GameObject ReturnToArkWindowObj;

	public List<RectTransform> ReturnToArkWindowBtns;

	private PadLayout ReturnToArkLayout;

	public ArkCode MainArk;

	[HideInInspector]
	public CharShowType type = CharShowType.Deal;

	[HideInInspector]
	public int NowSelectNum = -1;

	private int SelectNum;

	public bool ApplyOn;

	public bool PassiveOn;

	public bool IsMain = true;

	public GameObject GameInfoObj;

	private GameObject IllustViewObj;

	public PadScrollView PSV;

	private GameObject _skillSelectWindow;

	private List<PadLayout> PrevLayouts = new List<PadLayout>();

	private Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();

	public List<EventTrigger> OptionList = new List<EventTrigger>();

	public List<RectTransform> Options = new List<RectTransform>();

	private bool padbefore = GamepadManager.IsPad;

	private bool prevModeState;

	private bool prevChallengeState;

	private bool prevSavedItemState;

	private int targetIndex;

	private int PadIndex = -1;

	private int PadIndex_Option = -1;

	private int ColumnCount;

	private int MinScroll;

	private int ScrollNum = 3;

	private int MaxScroll = 3;

	private List<RectTransform> ButtonTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (CharSelectButtonV2 charButton in CharButtons)
			{
				if ((bool)charButton && charButton.gameObject.activeSelf)
				{
					list.Add(charButton.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private bool IsSelectedNull
	{
		get
		{
			bool result = true;
			foreach (SelectedAllyV2 item in Selected)
			{
				if (item.gameObject.activeInHierarchy && item.CharacterNum != -1)
				{
					result = false;
					break;
				}
			}
			return result;
		}
	}

	private bool IsReturnToArkWindowOn => ReturnToArkWindowObj.activeInHierarchy;

	private bool NowLayoutIsOption
	{
		get
		{
			if (GamepadManager.IsPad)
			{
				return GamepadManager.Get() == Layouts["OptionLayout"];
			}
			return false;
		}
	}

	public void SetPassive(bool b)
	{
		PassiveOn = b;
	}

	public override void Start()
	{
		if (FieldSystem.instance != null)
		{
			UIManager.FieldUIOff();
		}
		base.Start();
		prevModeState = ModeIconObj.activeSelf;
		prevChallengeState = ChallengeIconObj.activeSelf;
		prevSavedItemState = SavedItemIconObj.activeSelf;
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
		{
			ESC();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Tab)))
		{
			OpenProfile();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.W)))
		{
			MoveUp();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.S)))
		{
			MoveDown();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.A)))
		{
			MoveLeft();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.D)))
		{
			MoveRight();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Space)))
		{
			AlignChange((int)type);
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.E)))
		{
			if (SpRuleApplyBtn.activeSelf)
			{
				SpecialApply();
			}
			else if (ApplyBtn.activeSelf)
			{
				Apply();
			}
			else
			{
				Input();
			}
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Q)))
		{
			OpenIllustView();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.LeftShift)))
		{
			if (PassiveOn)
			{
				ToolTipWindow.ToolTipDestroy();
				RemovePassive();
				return;
			}
			ShowPassive();
		}
		if (UnityEngine.Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.M)))
		{
			FriendShipGiftItemView();
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESC();
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
		{
			if (!IsMain)
			{
				return;
			}
			OpenProfile();
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
		{
			AlignMinus((int)type);
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
		{
			AlignPlus((int)type);
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			OpenIllustView();
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			FriendShipGiftItemView();
		}
		if (UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_MENU_KEY) && GamepadManager.Get() == Layouts["CharLayout"])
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

	private void Update()
	{
		ShowText.text = NowShowRole + " (" + ShowNum + "/" + AllNum + ")";
		if (padbefore != GamepadManager.IsPad)
		{
			KeyAlign.enabled = false;
			KeyAlign.enabled = true;
			padbefore = GamepadManager.IsPad;
		}
		GamepadManager.IsLayoutMode = GamepadManager.IsPad;
		if (ModeObj.activeSelf != prevModeState)
		{
			ModeIconObj.SetActive(ModeObj.activeSelf);
			prevModeState = ModeObj.activeSelf;
		}
		if (ChallengeObj.activeSelf != prevChallengeState)
		{
			ChallengeIconObj.SetActive(ChallengeObj.activeSelf);
			prevChallengeState = ChallengeObj.activeSelf;
		}
		if (SavedItemObj.activeSelf != prevSavedItemState)
		{
			SavedItemIconObj.SetActive(SavedItemObj.activeSelf);
			prevSavedItemState = SavedItemObj.activeSelf;
		}
		if (!SpRuleApplyBtn.activeSelf)
		{
			bool flag = false;
			foreach (SelectedAllyV2 item in Selected)
			{
				if (item.gameObject.activeSelf)
				{
					if (item.CharacterNum == -1)
					{
						flag = false;
						break;
					}
					flag = true;
				}
			}
			foreach (CharSelectButtonV2 charButton in CharButtons)
			{
				if (flag)
				{
					charButton.NonSelectOn();
					ApplyOn = true;
					continue;
				}
				if (charButton.Selected)
				{
					charButton.NonSelectOn();
				}
				else
				{
					charButton.NonSelectOff();
				}
				ApplyOn = false;
			}
			RecruitBtn.SetActive(!ApplyOn);
			ApplyBtn.SetActive(ApplyOn && !SpRuleApplyBtn.activeSelf);
			if (GamepadManager.IsPad && ApplyOn)
			{
				ApplyBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
			}
		}
		if (RecruitUpdate)
		{
			RecruitUpdate = false;
			int num = 0;
			foreach (SelectedAllyV2 item2 in Selected)
			{
				if (item2.gameObject.activeSelf && item2.CharacterNum != -1)
				{
					num++;
				}
			}
			string recruit = ScriptLocalization.UI_SelectParty.Recruit;
			RecruitText.text = string.Format(recruit, num, SelectNum);
			ESCKeyDesc.text = (IsSelectedNull ? ScriptLocalization.UI_Field.ReturnArk : ScriptLocalization.UI_SelectParty.RecruitCancel);
			LayoutRebuilder.ForceRebuildLayoutImmediate(KeyAlign.GetComponent<RectTransform>());
		}
		if (!IsMain || !base.GetThisActive || (ReturnToArkWindowObj != null && ReturnToArkWindowObj.activeInHierarchy) || !GamepadManager.IsPad)
		{
			return;
		}
		if (SpRuleApplyBtn.activeSelf)
		{
			if (!GamepadManager.Find(Layouts["ButtonLayout"]))
			{
				GamepadManager.Add(Layouts["ButtonLayout"]);
			}
		}
		else if (Layouts.Count > 0 && Layouts["CharLayout"] != null)
		{
			Layouts["CharLayout"].Targets = ButtonTrs;
			PSV.MainList = ButtonTrs.Cast<object>().ToList();
		}
	}

	private void InputAction()
	{
	}

	private void ReturnToArkWindowOn()
	{
		if (!(MainArk == null) && !(PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart) && SaveManager.NowData.storydata.MainStoryProgress != 0)
		{
			ReturnToArkWindowObj.SetActive(value: true);
			if (GamepadManager.IsPad)
			{
				targetIndex = GamepadManager.GetTargetIndex();
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(ReturnToArkLayout);
			}
		}
	}

	public void ReturnToArkWindowOff()
	{
		ReturnToArkWindowObj.SetActive(value: false);
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(targetIndex);
			GamepadManager.ChangeLayout(Layouts["CharLayout"], IndexChange: true);
			targetIndex = 0;
		}
	}

	public void ReturnToArk()
	{
		SelfDestroy();
		MainArk.ReturnDoor.TargetEvent.Invoke();
	}

	private void AlignChange()
	{
		AlignChange((int)type);
	}

	private void AlignChange(int index)
	{
		index++;
		int length = Enum.GetValues(typeof(CharShowType)).Length;
		if (index > length - 1)
		{
			index = 0;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
		}
		ShowMouseClick(index);
	}

	private void AlignPlus()
	{
		AlignPlus((int)type);
	}

	private void AlignMinus()
	{
		AlignMinus((int)type);
	}

	private void AlignPlus(int index)
	{
		if (!IsReturnToArkWindowOn)
		{
			index++;
			int length = Enum.GetValues(typeof(CharShowType)).Length;
			if (index > length - 1)
			{
				index = 0;
			}
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
			}
			ShowMouseClick(index);
		}
	}

	private void AlignMinus(int index)
	{
		if (!IsReturnToArkWindowOn)
		{
			index--;
			int length = Enum.GetValues(typeof(CharShowType)).Length;
			if (index < 0)
			{
				index = length - 1;
			}
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
			}
			ShowMouseClick(index);
		}
	}

	public void Init(int _SelectNum = 2, ArkCode Ark = null)
	{
		MainArk = Ark;
		if (MainArk == null || PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart || SaveManager.NowData.storydata.MainStoryProgress == 0)
		{
			RecruitCancelBtn.SetActive(value: false);
		}
		NowSelectNum = -1;
		ColumnCount = Align.GetComponent<GridLayoutGroup>().constraintCount;
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			ChallengeObj.GetComponent<CanvasGroup>().blocksRaycasts = false;
			ChallengeObj.GetComponent<CanvasGroup>().interactable = false;
			StoryModeImageObj.SetActive(value: true);
		}
		if (!string.IsNullOrEmpty(PlayData.SpalcialRule))
		{
			SpecialRule specialRule = null;
			Type type = Type.GetType(PlayData.SpalcialRule);
			if (type != null)
			{
				specialRule = (SpecialRule)Activator.CreateInstance(type);
			}
			else
			{
				Debug.LogError("특별규칙 이름 찾을 수 없음 : " + PlayData.SpalcialRule);
			}
			if (specialRule != null)
			{
				PlayData.TSavedata.SpRule = specialRule;
				AddressableLoadManager.LoadAsyncAction(new GDESpecialRuleData(PlayData.SpalcialRule).Icon_Path, AddressableLoadManager.ManageType.Stage, ChallengeIcon);
				ChallengeIcon.gameObject.SetActive(value: true);
				ModeObj.SetActive(value: false);
			}
		}
		else
		{
			ChallengeIcon.gameObject.SetActive(value: false);
			PlayData.TSavedata.SpRule = null;
			ModeObj.SetActive(value: true);
		}
		PickSetting pickSetting = new PickSetting();
		if (PlayData.TSavedata.SpRule != null)
		{
			pickSetting = PlayData.TSavedata.SpRule.PickSetting();
			PlayData.TSavedata.SpRule.PSetting = pickSetting;
			foreach (string item2 in pickSetting.BanCharacter)
			{
				PlayData.TSavedata.DonAliveChars.Add(item2);
			}
		}
		if (!string.IsNullOrEmpty(SaveManager.NowData.SaveedKey))
		{
			ItemBase item = ItemBase.GetItem(SaveManager.NowData.SaveedKey);
			if (item == null)
			{
				SavedItemObj.SetActive(value: false);
				SaveManager.NowData.SaveedKey = "";
			}
			else
			{
				SavedItemObj.SetActive(value: true);
				List<ItemBase> list = new List<ItemBase>();
				list.Add(item);
				SavedItemManager.CreateInven(list);
				EventTrigger component = SavedItemObj.GetComponent<EventTrigger>();
				EventTrigger.Entry entry = new EventTrigger.Entry();
				entry.eventID = EventTriggerType.PointerEnter;
				entry.callback.AddListener(delegate
				{
					SavedItemObj.GetComponentInChildren<ItemSlot>().OnPointerEnter();
				});
				component.triggers.Add(entry);
			}
		}
		else
		{
			SavedItemObj.SetActive(value: false);
		}
		SelectNum = _SelectNum;
		for (int num = 0; num < Selected.Count; num++)
		{
			Selected[num].Main = this;
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		CharDatas.Clear();
		foreach (string item3 in dataKeys)
		{
			SaveManager.NowData.statistics.GetCharData(item3);
		}
		foreach (string i in dataKeys)
		{
			GDECharacterData gDECharacterData = new GDECharacterData(i);
			if (!gDECharacterData.Off && pickSetting.BanCharacter.Find((string a) => a == i) == null && ((SaveManager.NowData.storydata.MainStoryProgress != 8 && (SaveManager.NowData.storydata.MainStoryProgress < 9 || PlayData.TSavedata.NowPlayMode != EPlayMode.StoryMode)) || !(i == GDEItemKeys.Character_Phoenix)))
			{
				CharDatas.Add(gDECharacterData);
			}
		}
		int num2 = 0;
		foreach (GDECharacterData charData in CharDatas)
		{
			CharSelectButtonV2 component2 = UnityEngine.Object.Instantiate(CharSelectButtonV2Prefab, Align).GetComponent<CharSelectButtonV2>();
			component2.Init(this, charData, num2);
			component2.GetComponent<ScrollEvent>().SR = sRect;
			num2++;
			if ((SaveManager.NowData.storydata.MainStoryProgress == 8 || (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)) && string.IsNullOrEmpty(PlayData.SpalcialRule) && charData.Key == GDEItemKeys.Character_Azar)
			{
				component2.AzarGlitch.SetActive(value: true);
				component2.FaceImage.gameObject.SetActive(value: false);
				component2.Icon.gameObject.SetActive(value: false);
				component2.ClearIcon.gameObject.SetActive(value: false);
				component2.FaceAlign.gameObject.SetActive(value: false);
			}
			CharButtons.Add(component2);
		}
		foreach (CharSelectShow showImage in ShowImages)
		{
			showImage.MouseExit();
		}
		ShowImages[0].MouseClick();
		for (int num3 = 0; num3 < Selected.Count; num3++)
		{
			if (num3 < _SelectNum)
			{
				Selected[num3].gameObject.SetActive(value: true);
			}
			else
			{
				Selected[num3].gameObject.SetActive(value: false);
			}
		}
		if (SelectNum == 2 && PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.PSetting.MaxParty == 1)
		{
			Selected[1].gameObject.SetActive(value: false);
			SelectNum--;
		}
		NowShowRole = ScriptLocalization.UI_SelectParty.ShowAll;
		AllNum = CharButtons.Count;
		ShowNum = CharButtons.Count;
		if (SaveManager.NowData.GameOptions.Difficulty == 0)
		{
			DifficultyIcon.sprite = Difficulty_Normal;
			DifficultyDesc.text = ScriptLocalization.UI.SelectParty_Difficulty_Nomal;
			DifficultyObj.GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_Tooltip.NormalIcon;
		}
		else
		{
			DifficultyIcon.sprite = Difficulty_Expert;
			DifficultyDesc.text = ScriptLocalization.UI.SelectParty_Difficulty_Origin;
			DifficultyObj.GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_Tooltip.ExpertIcon;
		}
		if (!string.IsNullOrEmpty(PlayData.SpalcialRule))
		{
			SaveManager.NowData.GameOptions.CasualMode = false;
		}
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			ModeIcon.sprite = Mode_Adventure;
		}
		else
		{
			ModeIcon.sprite = Mode_Normal;
		}
		if (PlayData.TSavedata.StageNum == 0)
		{
			UnlockWindow.ChallengeUnlock();
			ChallengeObj.SetActive(SaveManager.NowData.OpenChallenge);
			if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart)
			{
				ChildClear.Clear(Align);
				foreach (SelectedAllyV2 item4 in Selected)
				{
					item4.gameObject.SetActive(value: false);
				}
				ApplyOn = true;
				SpRuleApplyBtn.SetActive(value: true);
				KeyAlign.gameObject.SetActive(value: false);
				ShowText.gameObject.SetActive(value: false);
				RecruitText.gameObject.SetActive(value: false);
			}
		}
		else
		{
			DifficultyObj.SetActive(value: false);
			SpRuleApplyBtn.gameObject.SetActive(value: false);
			ChallengeObj.SetActive(value: false);
			RecruitCancelBtn.gameObject.SetActive(value: false);
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			SpruleTooltip.TooltipString = gDESpecialRuleData.Name + "\n" + gDESpecialRuleData.Desc;
		}
		RecruitUpdate = true;
		if (Layouts.Count != 0)
		{
			return;
		}
		if (GamepadManager.GetList().Count > 0)
		{
			PrevLayouts.AddRange(GamepadManager.GetList());
			GamepadManager.GetList().Clear();
		}
		PadLayout value = new PadLayout
		{
			ColumnNum = 4,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(CharSelectMainUIV2),
			TargetType = typeof(CharSelectButtonV2),
			CanChangeLayout = false,
			ChangeOnlyLTRT = true,
			ForceTargetFirst = true,
			UseBox = false
		};
		Layouts.Add("CharLayout", value);
		if (!string.IsNullOrEmpty(SaveManager.NowData.SaveedKey))
		{
			PadLayout padLayout = new PadLayout
			{
				ColumnNum = 1,
				Index = GamepadManager.LayoutMax,
				LayoutType = typeof(CharSelectMainUIV2),
				TargetType = typeof(Image),
				UseBox = false
			};
			padLayout.Targets.Add(SavedItemObj.GetComponent<RectTransform>());
			Layouts.Add("SavedItemLayout", padLayout);
		}
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(CharSelectMainUIV2),
			TargetType = typeof(Image),
			CanChangeLayout = false,
			ChangeOnlyLTRT = true,
			ForceTargetFirst = true,
			OnlyMoveVertical = true,
			UseBox = false
		};
		foreach (RectTransform option in Options)
		{
			if (option.gameObject.activeSelf)
			{
				padLayout2.Targets.Add(option);
			}
		}
		Layouts.Add("OptionLayout", padLayout2);
		GamepadManager.GetList().AddRange(Layouts.Values);
		PadLayout padLayout3 = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(CharSelectMainUIV2),
			TargetType = typeof(ButtonHighliteV2),
			UseBox = false
		};
		padLayout3.Targets.Add(ApplyBtn.GetComponent<RectTransform>());
		if (SpRuleApplyBtn.activeSelf)
		{
			padLayout3.Targets.Clear();
			padLayout3.Targets.Add(SpRuleApplyBtn.GetComponent<RectTransform>());
		}
		Layouts.Add("ButtonLayout", padLayout3);
		ReturnToArkLayout = new PadLayout
		{
			ColumnNum = 2,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(CharSelectMainUIV2),
			TargetType = typeof(ButtonHighliteV2),
			UseBox = false,
			CanChangeLayout = false,
			Targets = ReturnToArkWindowBtns
		};
		if (GamepadManager.IsPad)
		{
			if (SpRuleApplyBtn.activeSelf)
			{
				StartCoroutine(Co_DelayChangeLayout());
				return;
			}
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(0);
		}
	}

	private IEnumerator Co_DelayChangeLayout()
	{
		GamepadManager.ListClear();
		GamepadManager.Add(Layouts["OptionLayout"]);
		GamepadManager.Add(Layouts["ButtonLayout"]);
		yield return new WaitUntil(() => GamepadManager.Get() == Layouts["OptionLayout"]);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.IsLayoutMode = true;
		GamepadManager.ChangeLayout(Layouts["ButtonLayout"]);
		SpRuleApplyBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
	}

	private void SetBox()
	{
		foreach (GameObject box in BoxList)
		{
			box.SetActive(value: false);
		}
		int num = 0;
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			if (charButton.gameObject.activeSelf)
			{
				num++;
			}
		}
		for (int i = 0; i < AllCharNum - num; i++)
		{
			BoxList[i].SetActive(value: true);
		}
	}

	public void Input()
	{
		RecruitUpdate = true;
		for (int i = 0; i < Selected.Count; i++)
		{
			if (Selected[i].CharacterNum == NowSelectNum)
			{
				return;
			}
		}
		Select();
	}

	public void Input(int num)
	{
		RecruitUpdate = true;
		for (int i = 0; i < Selected.Count; i++)
		{
			if (Selected[i].CharacterNum == NowSelectNum)
			{
				return;
			}
		}
		Select();
	}

	public void Output(int num)
	{
		RecruitUpdate = true;
		int num2 = -1;
		foreach (SelectedAllyV2 item in Selected)
		{
			if (item.gameObject.activeSelf)
			{
				num2++;
			}
		}
		if (num2 == -1)
		{
			if (ReturnToArkWindowObj.activeInHierarchy)
			{
				ReturnToArkWindowOff();
			}
			else
			{
				ReturnToArkWindowOn();
			}
			return;
		}
		for (int num3 = num2; num3 >= 0; num3--)
		{
			if (Selected[num3].CharacterNum == num)
			{
				Selected[num3].Output();
				break;
			}
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.OnPointerExit();
		}
	}

	public void Output()
	{
		if (IsSelectedNull)
		{
			if (ReturnToArkWindowObj.activeInHierarchy)
			{
				ReturnToArkWindowOff();
			}
			else
			{
				ReturnToArkWindowOn();
			}
			return;
		}
		RecruitUpdate = true;
		int num = -1;
		foreach (SelectedAllyV2 item in Selected)
		{
			if (item.gameObject.activeSelf)
			{
				num++;
			}
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (Selected[num2].CharacterNum != -1)
			{
				Selected[num2].Output();
				break;
			}
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.OnPointerExit();
		}
	}

	private void Select()
	{
		if (CharDatas[NowSelectNum].Lock && !SaveManager.IsUnlock(CharDatas[NowSelectNum].Key, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			return;
		}
		if (CharDatas[NowSelectNum].Key == GDEItemKeys.Character_TW_Blue || CharDatas[NowSelectNum].Key == GDEItemKeys.Character_TW_Red)
		{
			bool flag = false;
			int num = SelectNum;
			foreach (SelectedAllyV2 item in Selected)
			{
				if (item.gameObject.activeSelf)
				{
					if (item.CharacterNum != -1)
					{
						num--;
					}
					if (num < 2)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				ChildClear.Clear(TextAlign);
				if (CharDatas[NowSelectNum].Key == GDEItemKeys.Character_TW_Blue)
				{
					BattleText.InstFieldText(TextAlign, ScriptLocalization.System_CharSelect.CantTWBlue);
				}
				if (CharDatas[NowSelectNum].Key == GDEItemKeys.Character_TW_Red)
				{
					BattleText.InstFieldText(TextAlign, ScriptLocalization.System_CharSelect.CantTWRed);
				}
				return;
			}
			for (int i = 0; i < CharDatas.Count; i++)
			{
				if (!(CharDatas[i].Key == GDEItemKeys.Character_TW_Red))
				{
					continue;
				}
				foreach (SelectedAllyV2 item2 in Selected)
				{
					if (item2.CharacterNum == -1)
					{
						item2.Input(i);
						break;
					}
				}
			}
			for (int j = 0; j < CharDatas.Count; j++)
			{
				if (!(CharDatas[j].Key == GDEItemKeys.Character_TW_Blue))
				{
					continue;
				}
				foreach (SelectedAllyV2 item3 in Selected)
				{
					if (item3.CharacterNum == -1)
					{
						item3.Input(j);
						break;
					}
				}
			}
			return;
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 7 && string.IsNullOrEmpty(PlayData.SpalcialRule))
		{
			ChildClear.Clear(TextAlign);
			if (NowSelectNum == 5)
			{
				BattleText.InstFieldText(TextAlign, ScriptLocalization.System_CharSelect.CantAzar);
				return;
			}
			if (NowSelectNum == 7)
			{
				BattleText.InstFieldText(TextAlign, ScriptLocalization.System_CharSelect.CantPhoenix);
				return;
			}
		}
		if ((SaveManager.NowData.storydata.MainStoryProgress == 8 && string.IsNullOrEmpty(PlayData.SpalcialRule) && NowSelectNum == 5) || (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && string.IsNullOrEmpty(PlayData.SpalcialRule) && NowSelectNum == 5))
		{
			return;
		}
		for (int k = 0; k < Selected.Count; k++)
		{
			if (Selected[k].CharacterNum == -1 && Selected[k].gameObject.activeSelf)
			{
				Selected[k].Input(NowSelectNum);
				break;
			}
		}
	}

	public void ShowInfo(int num, bool Lock)
	{
		if (NowSelectNum == num)
		{
			return;
		}
		NowSelectNum = num;
		PadIndex = num;
		ChildClear.Clear(FaceAlign);
		string text = "";
		text = ((!CharacterSkinData.SkinCheck(CharDatas[num].Key)) ? CharDatas[num].BattleChar_Path : CharacterSkinData.GetBattleChar(CharDatas[num]));
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
		Name.text = CharDatas[num].name;
		CharacterDesc.text = CharDatas[num].SelectInfo;
		Position.gameObject.SetActive(value: true);
		PositionIcon.gameObject.SetActive(value: true);
		if (CharDatas[num].Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			Position.text = ScriptLocalization.System_Character_Role.Deal;
			PositionIcon.sprite = DealIcon;
		}
		else if (CharDatas[num].Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			Position.text = ScriptLocalization.System_Character_Role.Tank;
			PositionIcon.sprite = TankIcon;
		}
		else if (CharDatas[num].Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			Position.text = ScriptLocalization.System_Character_Role.Sup;
			PositionIcon.sprite = HealIcon;
		}
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(CharDatas[num].Key);
		bool flag = false;
		bool flag2 = false;
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			if (charData.HopeExpertClear >= 1)
			{
				flag = true;
			}
			else if (charData.HopeNomalClear >= 1)
			{
				flag2 = true;
			}
		}
		else if (charData.ExpertClear >= 1)
		{
			flag = true;
		}
		else if (charData.NomalClear >= 1)
		{
			flag2 = true;
		}
		if (CharDatas[num].Key == GDEItemKeys.Character_Phoenix)
		{
			FriendShipObj.SetActive(value: true);
			FriendShipLine.SetActive(value: false);
		}
		else if (!Misc.IsOriginPlaybleChar(CharDatas[num].Key))
		{
			FriendShipObj.SetActive(value: true);
			FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue);
		}
		else
		{
			FriendShipObj.SetActive(CharDatas[num].CanFriendShip);
			FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue && CharDatas[num].CanFriendShip);
		}
		foreach (GameObject item in FriendShipIcon)
		{
			item.SetActive(value: false);
		}
		for (int i = 0; i < charData.FriendshipLV; i++)
		{
			FriendShipIcon[i].SetActive(value: true);
		}
		if (flag)
		{
			TextMeshProUGUI position = Position;
			position.text = position.text + " / " + Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Expert, "AAB8FF");
		}
		else if (!flag && flag2)
		{
			TextMeshProUGUI position2 = Position;
			position2.text = position2.text + " / " + Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Nomal, "FF9E6A");
		}
		PassiveName.text = CharDatas[num].PassiveName;
		if (!string.IsNullOrEmpty(CharDatas[num].PassiveIcon_Path))
		{
			AddressableLoadManager.LoadAsyncAction(CharDatas[num].PassiveIcon_Path, AddressableLoadManager.ManageType.Stage, PassiveImage);
		}
		BattleAlly battleAlly = PlayData.TempBattleChar(CharDatas[num]);
		Preview.Info = battleAlly.Info;
		InfoAni.Rebind();
		InfoAni.Play("InfoView");
		LockObj.SetActive(Lock);
		Info.SetActive(!Lock);
		Preview.gameObject.SetActive(!Lock);
		if (Lock)
		{
			string text2 = "<size=25><b>" + ScriptLocalization.UI_Collections_CharacterInfo.UnlockCondition + "</b></size>\n";
			text2 += CharDatas[num].UnlockString;
			if (CharDatas[num].Key == GDEItemKeys.Character_SilverStein)
			{
				text2 = text2.Replace("&a", SaveManager.NowData.unlockList.UnlockRecord.Count.ToString());
			}
			if (CharDatas[num].Key == GDEItemKeys.Character_Sizz)
			{
				text2 = text2.Replace("&a", SaveManager.NowData.WitchKill.ToString());
			}
			if (CharDatas[num].Key == GDEItemKeys.Character_Lian)
			{
				text2 = text2.Replace("&a", SaveManager.NowData.LianUnlockNum.ToString());
			}
			if (CharDatas[num].Key == GDEItemKeys.Character_Control)
			{
				text2 = text2.Replace("&a", SaveManager.NowData.JokerKill.ToString());
			}
			if (CharDatas[num].Key == GDEItemKeys.Character_Queen)
			{
				text2 = text2.Replace("&a", SaveManager.NowData.HuzUnlockGold.ToString());
			}
			UnlockText.text = text2;
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			if (!charButton.Selected)
			{
				charButton.Exit();
			}
		}
	}

	public void ShowMouseClick(int n)
	{
		if ((n == 0 && type == CharShowType.All) || (n == 1 && type == CharShowType.Deal) || (n == 2 && type == CharShowType.Heal) || (n == 3 && type == CharShowType.Tank))
		{
			return;
		}
		foreach (CharSelectShow showImage in ShowImages)
		{
			showImage.MouseExit();
		}
		ShowImages[n].MouseClick();
		type = (CharShowType)n;
		switch (n)
		{
		case 0:
			type = CharShowType.All;
			NowShowRole = ScriptLocalization.UI_SelectParty.ShowAll;
			break;
		case 1:
			type = CharShowType.Deal;
			NowShowRole = ScriptLocalization.System_Character_Role.Deal;
			break;
		case 2:
			type = CharShowType.Heal;
			NowShowRole = ScriptLocalization.System_Character_Role.Sup;
			break;
		case 3:
			type = CharShowType.Tank;
			NowShowRole = ScriptLocalization.System_Character_Role.Tank;
			break;
		}
		int num = 0;
		if (type != CharShowType.All)
		{
			foreach (CharSelectButtonV2 charButton in CharButtons)
			{
				if (type == charButton.type)
				{
					num++;
					charButton.gameObject.SetActive(value: true);
				}
				else
				{
					charButton.gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			foreach (CharSelectButtonV2 charButton2 in CharButtons)
			{
				num++;
				charButton2.gameObject.SetActive(value: true);
			}
		}
		ShowNum = num;
	}

	public void ShowMouseOver(int n)
	{
		if ((n != 0 || type != CharShowType.All) && (n != 1 || type != CharShowType.Deal) && (n != 2 || type != CharShowType.Heal) && (n != 3 || type != CharShowType.Tank))
		{
			ShowImages[n].MouseOver();
		}
	}

	public void ShowMouseExit(int n)
	{
		if ((n != 0 || type != CharShowType.All) && (n != 1 || type != CharShowType.Deal) && (n != 2 || type != CharShowType.Heal) && (n != 3 || type != CharShowType.Tank))
		{
			ShowImages[n].MouseExit();
		}
	}

	public void DifficultyChange()
	{
		if (SelectNum != 4)
		{
			PlayData.AP = 3;
			if (SaveManager.NowData.GameOptions.Difficulty == 0)
			{
				SaveManager.NowData.GameOptions.Difficulty = 2;
				DifficultyIcon.sprite = Difficulty_Expert;
				DifficultyObj.GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_Tooltip.ExpertIcon;
				DifficultyDesc.text = ScriptLocalization.UI.SelectParty_Difficulty_Origin;
				DifficultyObj.GetComponent<SimpleTooltip>().OnPointerEnter(null);
			}
			else
			{
				SaveManager.NowData.GameOptions.Difficulty = 0;
				DifficultyIcon.sprite = Difficulty_Normal;
				DifficultyObj.GetComponent<SimpleTooltip>().TooltipString = ScriptLocalization.UI_Tooltip.NormalIcon;
				DifficultyDesc.text = ScriptLocalization.UI.SelectParty_Difficulty_Nomal;
				DifficultyObj.GetComponent<SimpleTooltip>().OnPointerEnter(null);
			}
		}
	}

	public void ModeChange()
	{
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ModeSelectUI, AddressableLoadManager.ManageType.EachStage).GetComponent<UI_ModeSelect>().MainArk = MainArk;
	}

	public void ChallengeOpen()
	{
		if (!StoryModeImageObj.activeInHierarchy)
		{
			SelfDestroy();
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ChallengeUI, AddressableLoadManager.ManageType.EachStage).GetComponent<ChallengeUI>().MainArk = MainArk;
		}
	}

	public void Apply()
	{
		if (ApplyOn && !(_skillSelectWindow != null))
		{
			StartCoroutine(Co_Apply());
		}
	}

	private IEnumerator Co_Apply()
	{
		if (CharacterSkinData.SteamDLCCheck(2780000u) || CharacterSkinData.SteamDLCCheck(3193720u))
		{
			_skillSelectWindow = UIManager.InstantiateActiveAddressable("Assets/UI/CharacterSkinUI/SkinSkillSelectWindow.prefab", AddressableLoadManager.ManageType.Stage);
		}
		else
		{
			SaveManager.NowData._lucyBasicSkillKey = GDEItemKeys.Skill_S_Lucy_0;
		}
		yield return new WaitUntil(() => _skillSelectWindow == null);
		new PickSetting();
		if (PlayData.TSavedata.SpRule != null)
		{
			PickSetting pickSetting = PlayData.TSavedata.SpRule.PickSetting();
			PlayData.TSavedata.SpRule.PSetting = pickSetting;
			foreach (string item in pickSetting.BanCharacter)
			{
				PlayData.TSavedata.DonAliveChars.Add(item);
			}
		}
		PlayData.TSavedata.Party.Clear();
		PlayData.TSavedata.NowMaxMemberNum = 0;
		PlayData.TSavedata.LucyInfo = new Character();
		PlayData.TSavedata.LucyInfo.LucyInit();
		PlayData.TSavedata.DonAliveChars.Clear();
		PlayData.TSavedata.LucySkills.Clear();
		PlayData.TSavedata.LucySkills.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.LucySkillList_Legendary.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Identify);
		if (SaveManager.Difficalty != 2)
		{
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Midas);
			PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_CursedMask);
		}
		if (SelectNum == 4)
		{
			int num = -1;
			int num2 = -1;
			foreach (CharSelectButtonV2 charButton in CharButtons)
			{
				if (charButton.data.Key == GDEItemKeys.Character_TW_Red)
				{
					num = charButton.Index;
					break;
				}
			}
			for (int num3 = 1; num3 < SelectNum; num3++)
			{
				if (Selected[num3].CharacterNum == num)
				{
					num2 = num3;
					break;
				}
			}
			if (num2 != -1)
			{
				List<SelectedAllyV2> list = new List<SelectedAllyV2>();
				List<SelectedAllyV2> list2 = new List<SelectedAllyV2>();
				foreach (SelectedAllyV2 item2 in Selected)
				{
					list2.Add(item2);
				}
				list.Add(list2[num2]);
				list.Add(list2[num2 + 1]);
				list2.RemoveAt(num2 + 1);
				list2.RemoveAt(num2);
				list.Add(list2[0]);
				list.Add(list2[1]);
				Selected.Clear();
				Selected.AddRange(list);
				list.Clear();
				list2.Clear();
			}
		}
		for (int num4 = 0; num4 < SelectNum; num4++)
		{
			if (Selected[num4].CharacterNum != -1)
			{
				FieldSystem.PartyAdd(CharDatas[Selected[num4].CharacterNum]);
				PlayData.TSavedata.NowMaxMemberNum++;
			}
		}
		if (SelectNum >= 2)
		{
			PlayData.TSavedata.LastPickChar1 = PlayData.TSavedata.Party[0].KeyData;
			if (PlayData.TSavedata.SpRule == null || PlayData.TSavedata.SpRule.PSetting.MaxParty != 1)
			{
				PlayData.TSavedata.LastPickChar2 = PlayData.TSavedata.Party[1].KeyData;
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			PlayData.TSavedata.SpRule.GameSetting();
			PlayData.TSavedata.CantStoryAndAchievethisrun = true;
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			PlayData.TSavedata.SpRule.Name = "<size=28><b>" + gDESpecialRuleData.Name + "</b></size>";
			PlayData.TSavedata.SpRule.Desc = gDESpecialRuleData.Desc;
			PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
			PlayData.TSavedata.SpRule.Key = PlayData.SpalcialRule;
		}
		GamepadManager.IsLayoutMode = false;
		SelfDestroy();
	}

	public void SpecialApply()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		PickSetting pickSetting = new PickSetting();
		if (PlayData.TSavedata.SpRule != null)
		{
			pickSetting = PlayData.TSavedata.SpRule.PickSetting();
			PlayData.TSavedata.SpRule.PSetting = pickSetting;
			foreach (string item in pickSetting.BanCharacter)
			{
				PlayData.TSavedata.DonAliveChars.Add(item);
			}
			PlayData.TSavedata.SpRule.GameSetting();
			PlayData.TSavedata.CantStoryAndAchievethisrun = true;
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			PlayData.TSavedata.SpRule.Name = "<size=28><b>" + gDESpecialRuleData.Name + "</b></size>";
			PlayData.TSavedata.SpRule.Desc = gDESpecialRuleData.Desc;
			PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
			PlayData.TSavedata.SpRule.Key = PlayData.SpalcialRule;
		}
		PlayData.TSavedata.Party.Clear();
		PlayData.TSavedata.LucyInfo = new Character();
		PlayData.TSavedata.LucyInfo.LucyInit();
		PlayData.TSavedata.DonAliveChars.Clear();
		PlayData.TSavedata.LucySkills.Clear();
		PlayData.TSavedata.LucySkills.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.LucySkillList_Legendary.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Identify);
		if (SaveManager.Difficalty != 2)
		{
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Midas);
			PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_CursedMask);
		}
		SelfDestroy();
	}

	public void OpenProfile()
	{
		if (NowSelectNum != -1 && !IsReturnToArkWindowOn)
		{
			if (PassiveOn)
			{
				RemovePassive();
			}
			IsMain = false;
			GameObject obj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CollectionsUI, AddressableLoadManager.ManageType.Collection);
			obj.GetComponent<Collections>().IsOnce = true;
			obj.GetComponent<Collections>().cc.CharacterInfoOnName(CharDatas[NowSelectNum].Key);
			Collections component = obj.GetComponent<Collections>();
			component.DeleteAction = (Action)Delegate.Combine(component.DeleteAction, new Action(SelectUIOn));
			SelectUIOff();
		}
	}

	public void FriendShipGiftItemView()
	{
		if (!IsReturnToArkWindowOn)
		{
			IsMain = false;
			SelectGiftUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.GiftUI, AddressableLoadManager.ManageType.EachStage).GetComponent<SelectGiftUI>();
			component.DeleteAction = (Action)Delegate.Combine(component.DeleteAction, new Action(SelectUIOn));
			SelectUIOff();
		}
	}

	public void SelectUIOff()
	{
		GetComponent<CanvasGroup>().alpha = 0f;
		GetComponent<CanvasGroup>().blocksRaycasts = false;
		GetComponent<CanvasGroup>().interactable = false;
	}

	public void SelectUIOn()
	{
		GetComponent<CanvasGroup>().alpha = 1f;
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
		base.transform.SetParent(UIManager.inst.ActiveSlot.transform);
		StartCoroutine(Co_Delay());
	}

	private IEnumerator Co_Delay()
	{
		yield return null;
		IsMain = true;
	}

	public void OpenIllustView()
	{
		if (NowSelectNum != -1 && !IsReturnToArkWindowOn)
		{
			IllustViewObj = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_IllustViewUI, AddressableLoadManager.ManageType.EachStage);
			IllustViewObj.GetComponent<IllustView>().Init(CharDatas[NowSelectNum]);
			IllustViewObj.GetComponent<IllustView>().DeleteFunc = SelectUIOn;
			IsMain = false;
		}
	}

	public void OpenCharacterSkinUI()
	{
		CharacterSkinUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CharacterSkinUI, AddressableLoadManager.ManageType.EachStage).GetComponent<CharacterSkinUI>();
		component.MainArk = MainArk;
		if (MainArk == null)
		{
			component.DeleteFunc = delegate
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(4);
			};
		}
		SelfDestroy();
	}

	public void OpenLucySkinUI()
	{
		CharacterSkinUI component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_CharacterSkinUI, AddressableLoadManager.ManageType.EachStage).GetComponent<CharacterSkinUI>();
		component.MainArk = MainArk;
		if (MainArk == null)
		{
			component.DeleteFunc = delegate
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.EachStage).GetComponent<CharSelectMainUIV2>().Init(4);
			};
		}
		SelfDestroy();
	}

	private void ChangeScrollMinMax()
	{
		if (PadIndex == 0)
		{
			MinScroll = 0;
			MaxScroll = ScrollNum;
			sRect.verticalScrollbar.value = 1f;
		}
		else if (PadIndex == CharButtons.Count - 1)
		{
			MaxScroll = CharButtons.Count - 1;
			MinScroll = MaxScroll - ScrollNum;
			sRect.verticalScrollbar.value = 0f;
		}
		else if (PadIndex / 4 <= MinScroll)
		{
			MinScroll--;
			MaxScroll--;
			if (MinScroll < 0)
			{
				MinScroll = 0;
			}
			if (MaxScroll < ScrollNum)
			{
				MaxScroll = ScrollNum;
			}
			float y = sRect.content.localPosition.y;
			sRect.content.localPosition = new Vector2(0f, y - CharSelectButtonV2Prefab.GetComponent<RectTransform>().sizeDelta.y);
		}
		else if (PadIndex / 4 >= MaxScroll)
		{
			MinScroll++;
			MaxScroll++;
			if (MaxScroll >= CharButtons.Count - 1)
			{
				MaxScroll = CharButtons.Count - 1;
			}
			if (MinScroll >= MaxScroll - ScrollNum)
			{
				MinScroll = MaxScroll - ScrollNum;
			}
			float y2 = sRect.content.localPosition.y;
			sRect.content.localPosition = new Vector2(0f, y2 + CharSelectButtonV2Prefab.GetComponent<RectTransform>().sizeDelta.y);
		}
	}

	public void RemovePassive()
	{
		if (PassiveOn)
		{
			Preview.OnPointerExit(null);
			PassiveOn = false;
			Preview.enabled = true;
		}
	}

	private void ShowPassive()
	{
		if (NowSelectNum != -1)
		{
			Preview.OnPointerEnter(null);
			PassiveOn = true;
			Preview.enabled = false;
		}
	}

	private void MoveUp()
	{
		if (type != CharShowType.All)
		{
			return;
		}
		if (PadIndex < 0)
		{
			CharButtons[0].Click(null);
			PadIndex = 0;
			return;
		}
		PadIndex -= ColumnCount;
		if (PadIndex < 0)
		{
			PadIndex += ColumnCount;
			if (CharButtons[PadIndex].IsGlich)
			{
				PadIndex += ColumnCount;
			}
			return;
		}
		if (CharButtons[PadIndex].IsGlich)
		{
			MoveUp();
			return;
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.Exit();
		}
		ChangeScrollMinMax();
		CharButtons[PadIndex].Click(null);
	}

	private void MoveDown()
	{
		if (type != CharShowType.All)
		{
			return;
		}
		if (PadIndex < 0)
		{
			CharButtons[0].Click(null);
			PadIndex = 0;
			return;
		}
		PadIndex += ColumnCount;
		if (PadIndex > CharButtons.Count - 1)
		{
			PadIndex -= ColumnCount;
			if (CharButtons[PadIndex].IsGlich)
			{
				PadIndex -= ColumnCount;
			}
			return;
		}
		if (CharButtons[PadIndex].IsGlich)
		{
			MoveDown();
			return;
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.Exit();
		}
		ChangeScrollMinMax();
		CharButtons[PadIndex].Click(null);
	}

	private void MoveRight()
	{
		if (PadIndex < 0)
		{
			CharButtons[0].Click(null);
			PadIndex = 0;
			return;
		}
		PadIndex++;
		if (PadIndex > CharButtons.Count - 1)
		{
			PadIndex = CharButtons.Count - 1;
			return;
		}
		if (!CharButtons[PadIndex].gameObject.activeSelf)
		{
			MoveRight();
			return;
		}
		if (CharButtons[PadIndex].IsGlich)
		{
			MoveRight();
			return;
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.Exit();
		}
		CharButtons[PadIndex].Click(null);
	}

	private void MoveLeft()
	{
		if (PadIndex < 0)
		{
			CharButtons[0].Click(null);
			PadIndex = 0;
			return;
		}
		PadIndex--;
		if (PadIndex < 0)
		{
			PadIndex = 0;
			return;
		}
		if (!CharButtons[PadIndex].gameObject.activeSelf)
		{
			MoveLeft();
			return;
		}
		if (CharButtons[PadIndex].IsGlich)
		{
			MoveLeft();
			return;
		}
		foreach (CharSelectButtonV2 charButton in CharButtons)
		{
			charButton.Exit();
		}
		CharButtons[PadIndex].Click(null);
	}

	public override void SelfDestroy()
	{
		GamepadManager.GetList().Clear();
		if (PrevLayouts.Count > 0)
		{
			GamepadManager.GetList().AddRange(PrevLayouts);
		}
		GamepadManager.IsLayoutMode = false;
		GamepadManager.SetTargetIndex(0);
		if (FieldSystem.instance != null)
		{
			UIManager.FieldUIOn();
		}
		base.SelfDestroy();
	}

	public void ESC()
	{
		if (PassiveOn)
		{
			RemovePassive();
		}
		else
		{
			if (!IsMain)
			{
				return;
			}
			if (NowLayoutIsOption)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(Layouts["CharLayout"], IndexChange: true);
			}
			else if (IsSelectedNull)
			{
				if (ReturnToArkWindowObj.activeInHierarchy)
				{
					ReturnToArkWindowOff();
				}
				else
				{
					ReturnToArkWindowOn();
				}
			}
			else
			{
				if (SpRuleApplyBtn.activeSelf)
				{
					return;
				}
				bool flag = false;
				foreach (SelectedAllyV2 item in Selected)
				{
					if (item.gameObject.activeSelf && item.CharacterNum == PadIndex)
					{
						flag = true;
					}
				}
				if (flag)
				{
					Output(PadIndex);
				}
				else
				{
					Output();
				}
			}
		}
	}

	public void RandomSelect()
	{
		List<CharSelectButtonV2> list = CharButtons.Where((CharSelectButtonV2 c) => !c.Lock && !Selected.Any((SelectedAllyV2 v) => v != null && v.CharacterNum == c.Index)).ToList();
		if (list.Count != 0)
		{
			CharSelectButtonV2 charSelectButtonV = list.Random();
			PointerEventData eventData = new PointerEventData(EventSystem.current)
			{
				pointerId = -2
			};
			charSelectButtonV.Click(eventData);
		}
	}
}
