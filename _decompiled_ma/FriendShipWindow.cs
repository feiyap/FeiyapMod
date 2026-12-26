using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendShipWindow : ReplayBase
{
	public Transform Align;

	public StoryReplayV2 MainWindow;

	public GameObject FriendShipPrefabObj;

	public GameObject LineObj;

	public List<FriendShipReplayPrefab> ObjectList = new List<FriendShipReplayPrefab>();

	public int FixIndex = -1;

	public GameObject ViewWindow;

	public GameObject NonFocusText;

	public int NowSelectIndex = -1;

	public int NowFocus = -1;

	public Image MainImage;

	public TextMeshProUGUI MainTitle;

	public TextMeshProUGUI MainDesc;

	private FriendShipReplayPrefab _NowRecord;

	public GameObject FixBG;

	public Sprite Icon_NowOpen;

	public Sprite Icon_CanOpen;

	public Sprite Icon_Lock;

	public Sprite BG_Over;

	public Sprite BG_Click;

	private int TargetIndex;

	public bool IsRecordOn;

	public Image TitleToggleImage;

	public Sprite NonToggleSprite;

	public Sprite ToggleSprite;

	public Sprite DialogueBG;

	public Sprite DialogueBG_Archive;

	public Sprite DialogueBG_Last;

	private bool _IsOnPlaybtn;

	public RectTransform PlayBtn;

	public Sprite BaseSprite;

	public PadScrollView PSV;

	private Dialogue NowDialogue;

	public ScrollRect PrefabScrollRect;

	public ScrollRect SR;

	public Scrollbar PrefabScroll;

	private int Index;

	public int MaxCount = 9;

	public int MinScroll;

	public int MaxScroll = 10;

	private List<RectTransform> ListTr
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (FriendShipReplayPrefab @object in ObjectList)
			{
				if (!@object.Lock && !@object.IsOnlyTitle)
				{
					list.Add(@object.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public int PadIndex
	{
		get
		{
			int result = 0;
			for (int i = 0; i < ObjectList.Count; i++)
			{
				if (_NowRecord != null && ObjectList[i] == _NowRecord)
				{
					result = i;
				}
			}
			return result;
		}
	}

	public void IsOnPlayBtn(bool b)
	{
		_IsOnPlaybtn = b;
	}

	private void Start()
	{
		NowDialogue = SaveManager.savemanager.MainDialogue;
		Init();
	}

	private void Init()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		for (int i = 0; i < dataKeys.Count; i++)
		{
			GDECharacterData gDECharacterData = new GDECharacterData(dataKeys[i]);
			if (!gDECharacterData.CanFriendShip || dataKeys[i] == GDEItemKeys.Character_Phoenix || dataKeys[i] == GDEItemKeys.Character_TW_Blue || !Misc.IsOriginPlaybleChar(dataKeys[i]))
			{
				continue;
			}
			int friendshipLV = SaveManager.NowData.statistics.GetCharData(dataKeys[i]).FriendshipLV;
			FriendShipReplayPrefab component = Object.Instantiate(FriendShipPrefabObj, Align).GetComponent<FriendShipReplayPrefab>();
			component.IsOnlyTitle = true;
			component.OnlyTitleObj.Title.text = gDECharacterData.name;
			if (dataKeys[i] == GDEItemKeys.Character_TW_Red)
			{
				TextMeshProUGUI title = component.OnlyTitleObj.Title;
				title.text = title.text + "&" + new GDECharacterData(GDEItemKeys.Character_TW_Blue).name;
			}
			component.Main = this;
			component.SE.SR = SR;
			component.Index = Index;
			Index++;
			ObjectList.Add(component);
			for (int j = 0; j < gDECharacterData.Dialogue_FriendShipLVTalks.Count; j++)
			{
				FriendShipReplayPrefab component2 = Object.Instantiate(FriendShipPrefabObj, Align).GetComponent<FriendShipReplayPrefab>();
				component2.Main = this;
				component2.SE.SR = SR;
				component2.DialoguePath = gDECharacterData.Dialogue_FriendShipLVTalks[j];
				component2.CharKey = dataKeys[i];
				component2.MainImage = AddressableLoadManager.LoadAsyncCompletion<Sprite>(gDECharacterData.FriendShipSprite_Path, AddressableLoadManager.ManageType.None);
				component2.Title.text = ScriptLocalization.UI_StoryReplay_FriendShip.Title + " " + (j + 1);
				component2.Level = j + 1;
				component2.Index = Index;
				Index++;
				if (j >= friendshipLV && !SaveManager.savemanager._DebugMode)
				{
					component2.Lock = true;
				}
				ObjectList.Add(component2);
			}
			CreateDialogues(gDECharacterData);
		}
		PrefabExit(0);
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = 0,
			TargetType = typeof(FriendShipReplayPrefab),
			LayoutType = typeof(FriendShipWindow),
			UseBox = false,
			CanChangeLayout = false,
			DontDestroy = true,
			Size = new Vector2(830f, 80f)
		};
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 1,
			Index = 1,
			TargetType = typeof(Button),
			LayoutType = typeof(FriendShipWindow),
			UseBox = false,
			CanChangeLayout = false,
			DontDestroy = true
		};
		padLayout2.Targets.Add(PlayBtn);
		Layouts.Add("RecordLayout", padLayout);
		Layouts.Add("ButtonLayout", padLayout2);
		GamepadManager.Add(padLayout2);
		GamepadManager.Add(padLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(padLayout, IndexChange: true);
		}
	}

	private void CreateDialogues(GDECharacterData c)
	{
		if (c.Dialogue_TrueEnd.Count != 0)
		{
			for (int i = 0; i < c.Dialogue_TrueEnd.Count; i++)
			{
				FriendShipReplayPrefab component = Object.Instantiate(FriendShipPrefabObj, Align).GetComponent<FriendShipReplayPrefab>();
				component.Main = this;
				component.SE.SR = SR;
				component.DialoguePath = c.Dialogue_TrueEnd[i];
				component.CharKey = c.Key;
				component.MainImage = AddressableLoadManager.LoadAsyncCompletion<Sprite>(c.FriendShipSprite_Path, AddressableLoadManager.ManageType.None);
				Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(c.Key);
				if (i == 0)
				{
					component.Title.text = ScriptLocalization.UI_StoryReplay_FriendShip.Title + " " + ScriptLocalization.UI_Field_StageName.Archive;
					component.IsArchive = true;
					component.Lock = !charData.IsCrimsonDialogue && !SaveManager.savemanager._DebugMode;
				}
				if (i == 1)
				{
					component.Title.text = ScriptLocalization.UI_StoryReplay_FriendShip.Title + " 4";
					component.Level = 4;
					component.Lock = charData.FriendshipLV != 4 && !SaveManager.savemanager._DebugMode;
				}
				component.Index = Index;
				Index++;
				ObjectList.Add(component);
			}
		}
		if (!c.Dialogue_Final.IsEmpty())
		{
			FriendShipReplayPrefab component2 = Object.Instantiate(FriendShipPrefabObj, Align).GetComponent<FriendShipReplayPrefab>();
			component2.Main = this;
			component2.SE.SR = SR;
			component2.DialoguePath = c.Dialogue_Final;
			component2.CharKey = c.Key;
			component2.MainImage = AddressableLoadManager.LoadAsyncCompletion<Sprite>(c.FriendShipSprite_Path, AddressableLoadManager.ManageType.None);
			Statistics_Character charData2 = SaveManager.NowData.statistics.GetCharData(c.Key);
			component2.Title.text = ScriptLocalization.UI_StoryReplay_FriendShip.LastTitle;
			component2.IsFinal = true;
			component2.Lock = (charData2.FriendshipLV != 4 || !SaveManager.NowData.storydata.IsEnterTrueEndPoint) && !SaveManager.savemanager._DebugMode;
			component2.Index = Index;
			Index++;
			ObjectList.Add(component2);
		}
	}

	private void Update()
	{
		if (!IsRecordOn)
		{
			if (FixIndex == -1)
			{
				FixBG.SetActive(value: false);
				TitleToggleImage.sprite = NonToggleSprite;
			}
			else
			{
				FixBG.SetActive(value: true);
				TitleToggleImage.sprite = ToggleSprite;
			}
			if (Input.GetMouseButtonUp(1) || Input.GetKeyDown(KeyCode.Escape))
			{
				if (_IsOnPlaybtn)
				{
					return;
				}
				if (FixIndex != -1)
				{
					FixIndex = -1;
					MasterAudio.PlaySound("ArkSystemTap");
					PrefabExit(0);
				}
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
			{
				_IsOnPlaybtn = false;
				if (FixIndex != -1)
				{
					FixIndex = -1;
					GamepadManager.SetTargetIndex(TargetIndex);
					GamepadManager.ChangeLayout(Layouts["RecordLayout"]);
					MasterAudio.PlaySound("ArkSystemTap");
					PrefabOver(TargetIndex);
				}
			}
		}
		if (GamepadManager.IsLayoutMode && GamepadManager.Get() == Layouts["RecordLayout"])
		{
			Layouts["RecordLayout"].Targets = ListTr;
			ChangeScrollMinMax();
		}
	}

	public void PrefabOver(int index)
	{
		if (ObjectList[index].Lock)
		{
			if (GamepadManager.IsPad)
			{
				Layouts["RecordLayout"].UseBox = true;
			}
			return;
		}
		if (ObjectList[index].IsOnlyTitle)
		{
			if (GamepadManager.IsPad)
			{
				Layouts["RecordLayout"].UseBox = false;
			}
			return;
		}
		Layouts["RecordLayout"].UseBox = false;
		if (FixIndex != index && FixIndex != -1)
		{
			return;
		}
		ViewWindow.SetActive(value: true);
		NonFocusText.SetActive(value: false);
		OpenRecord(ObjectList[index]);
		NowFocus = index;
		if (NowSelectIndex == index)
		{
			return;
		}
		foreach (FriendShipReplayPrefab @object in ObjectList)
		{
			if (@object.Index != NowSelectIndex && !@object.Lock)
			{
				@object.BG.color = new Color(1f, 1f, 1f, 0f);
			}
		}
		ObjectList[index].BG.color = new Color(1f, 1f, 1f, 1f);
		ObjectList[index].BG.sprite = BG_Over;
	}

	public void PrefabClick(int index)
	{
		if (ObjectList[index].Lock)
		{
			return;
		}
		MasterAudio.PlaySound("ArkSystemTap");
		if (NowSelectIndex == index)
		{
			if (FixIndex == -1)
			{
				FixIndex = index;
			}
			return;
		}
		FixIndex = index;
		PrefabOver(index);
		NowSelectIndex = index;
		NowFocus = index;
		TargetIndex = GamepadManager.GetTargetIndex();
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts["ButtonLayout"]);
		foreach (FriendShipReplayPrefab @object in ObjectList)
		{
			if (@object.Index != NowSelectIndex && !@object.Lock)
			{
				@object.BG.color = new Color(1f, 1f, 1f, 0f);
				@object.Icon.sprite = Icon_CanOpen;
			}
		}
		ObjectList[index].BG.color = new Color(1f, 1f, 1f, 1f);
		ObjectList[index].BG.sprite = BG_Click;
		ObjectList[index].Icon.sprite = Icon_NowOpen;
		OpenRecord(ObjectList[index]);
	}

	public void PrefabExit(int index)
	{
		NowFocus = -1;
		if (FixIndex == -1)
		{
			ViewWindow.SetActive(value: false);
			NonFocusText.SetActive(value: true);
			NowSelectIndex = -1;
			foreach (FriendShipReplayPrefab @object in ObjectList)
			{
				if (!@object.Lock)
				{
					@object.BG.color = new Color(1f, 1f, 1f, 0f);
					@object.Icon.sprite = Icon_CanOpen;
				}
			}
		}
		if (ObjectList[index].Lock || NowSelectIndex == index)
		{
			return;
		}
		foreach (FriendShipReplayPrefab object2 in ObjectList)
		{
			if (object2.Index != NowSelectIndex && !object2.Lock)
			{
				object2.BG.color = new Color(1f, 1f, 1f, 0f);
				object2.Icon.sprite = Icon_CanOpen;
			}
		}
	}

	private void OpenRecord(FriendShipReplayPrefab NowRecord)
	{
		if (!NowRecord.Lock)
		{
			MainTitle.text = NowRecord.Title.text;
			string text = new GDECharacterData(NowRecord.CharKey).name;
			if (NowRecord.CharKey == GDEItemKeys.Character_TW_Red)
			{
				text = text + "&" + new GDECharacterData(GDEItemKeys.Character_TW_Blue).name;
			}
			if (NowRecord.IsArchive)
			{
				string desc_Archive = ScriptLocalization.UI_StoryReplay_FriendShip.Desc_Archive;
				MainDesc.text = string.Format(desc_Archive, text);
			}
			else if (NowRecord.Level == 4)
			{
				string desc_Last = ScriptLocalization.UI_StoryReplay_FriendShip.Desc_Last;
				MainDesc.text = string.Format(desc_Last, text);
			}
			else if (NowRecord.IsFinal)
			{
				string lastDesc = ScriptLocalization.UI_StoryReplay_FriendShip.LastDesc;
				MainDesc.text = string.Format(lastDesc, text);
			}
			else
			{
				string desc = ScriptLocalization.UI_StoryReplay_FriendShip.Desc;
				MainDesc.text = string.Format(desc, text, NowRecord.Level);
			}
			if (NowRecord.MainImage != null)
			{
				MainImage.sprite = NowRecord.MainImage;
			}
			else
			{
				MainImage.sprite = BaseSprite;
			}
			MainImage.SetNativeSize();
			if (!string.IsNullOrEmpty(NowRecord.DialoguePath))
			{
				NowDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(NowRecord.DialoguePath, AddressableLoadManager.ManageType.StoryRecord);
			}
			_NowRecord = NowRecord;
		}
	}

	public void VoiceStart()
	{
		if (NowSelectIndex != -1)
		{
			MasterAudio.PlaySound("ArkSystemClick");
			IsRecordOn = true;
			if (GamepadManager.IsPad)
			{
				GamepadManager.LayoutStop = true;
			}
			UIManager.inst.StartCoroutine(RecordStart(NowDialogue));
		}
	}

	public IEnumerator RecordStart(Dialogue dial)
	{
		MasterAudio.StopBus("Ambi");
		MasterAudio.FadeBusToVolume("Ambi", 1f, 1f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSecondsRealtime(1f);
		MainWindow.gameObject.SetActive(value: false);
		dial.DialogueEnd.RemoveAllListeners();
		dial.DialogueEnd.AddListener(delegate
		{
			DialogueEndDel();
		});
		DE_CutScene dE_CutScene = new DE_CutScene();
		if (_NowRecord.IsArchive)
		{
			dE_CutScene.CutSceneSprite = DialogueBG_Archive;
		}
		else if (_NowRecord.Level == 4)
		{
			dE_CutScene.CutSceneSprite = DialogueBG_Last;
		}
		else if (_NowRecord.IsFinal)
		{
			dE_CutScene.CutSceneSprite = DialogueBG_Last;
		}
		else
		{
			dE_CutScene.CutSceneSprite = DialogueBG;
		}
		dE_CutScene.FadeSpeed = 99f;
		UIManager.inst.StartCoroutine(dE_CutScene.EventOn());
		dial.Activate();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: true);
		UIManager.inst.TextDialogue.NoSkip = false;
		VoiceR.VoiceRStarted = true;
		VoiceR.NowStoryDial = dial;
		MasterAudio.PlaySound("chronoArk_normal");
	}

	public void DialogueEndDel()
	{
		VoiceR.VoiceRStarted = false;
		UIManager.inst.StartCoroutine(_DialogueEndDel());
	}

	public IEnumerator _DialogueEndDel()
	{
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		MasterAudio.StopBus("StoryBGM");
		MasterAudio.StopBus("StoryBGM");
		MasterAudio.StopBus("BGM");
		MasterAudio.StopBus("BGM");
		MasterAudio.StopBus("SE");
		MasterAudio.StopBus("Ambi");
		MasterAudio.StopBus("StoryAmbi");
		MasterAudio.StopBus("DREAMSE");
		MasterAudio.StopBus("SideStoryBGM");
		MasterAudio.StopBus("SideStoryBGM");
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: false);
		IsRecordOn = false;
		UIManager.inst.UIcameraAni.SetBool("VoiceGlitchOn", value: false);
		if (UIManager.inst.TextDialogue._currentDialogue != null)
		{
			UIManager.inst.TextDialogue._currentDialogue.DialogueEnd.RemoveAllListeners();
			UIManager.inst.TextDialogue.Deactivate();
		}
		UIManager.inst.Start();
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
			_IsOnPlaybtn = false;
			GamepadManager.IsLayoutMode = true;
		}
		AddressableLoadManager.UnloadAllAddressableData();
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.3f);
		MainWindow.gameObject.SetActive(value: true);
		UIManager.inst.UIcameraAni.Play("UI_ArkSystem");
		MainWindow.gameObject.SetActive(value: true);
		MasterAudio.PlaySound("ArkSystemAmbiLoop");
		yield return new WaitForSeconds(1f);
		MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
	}

	private void ChangeScrollMinMax()
	{
		if (PadIndex == 0)
		{
			MinScroll = 0;
			MaxScroll = MaxCount;
			PrefabScroll.value = 1f;
		}
		else if (PadIndex == ObjectList.Count - 1)
		{
			MaxScroll = ObjectList.Count - 1;
			MinScroll = MaxScroll - MaxCount;
			PrefabScroll.value = 0f;
		}
		else if (PadIndex <= MinScroll)
		{
			MinScroll--;
			MaxScroll--;
			if (MinScroll < 0)
			{
				MinScroll = 0;
			}
			if (MaxScroll < MaxCount)
			{
				MaxScroll = MaxCount;
			}
			float y = PrefabScrollRect.content.localPosition.y;
			PrefabScrollRect.content.localPosition = new Vector2(0f, y - FriendShipPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
		}
		else if (PadIndex >= MaxScroll)
		{
			MinScroll++;
			MaxScroll++;
			if (MaxScroll >= ObjectList.Count - 1)
			{
				MaxScroll = ObjectList.Count - 1;
			}
			if (MinScroll >= MaxScroll - MaxCount)
			{
				MinScroll = MaxScroll - MaxCount;
			}
			float y2 = PrefabScrollRect.content.localPosition.y;
			PrefabScrollRect.content.localPosition = new Vector2(0f, y2 + FriendShipPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
		}
	}
}
