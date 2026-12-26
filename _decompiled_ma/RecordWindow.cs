using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecordWindow : ReplayBase
{
	public enum EPadState
	{
		Prefab,
		Record,
		Playing
	}

	private struct DataStruct
	{
		public string Title;

		public string Desc;

		public string Year;
	}

	private struct DataStruct_Post
	{
		public string RecordTitle;

		public string RecordDesc;

		public string Title;

		public string Desc;

		public string Year;

		public string Writer;

		public List<string> CommentWriter;

		public List<string> CommentDesc;
	}

	private class RecordComparer : IComparer<GameObject>
	{
		public int Compare(GameObject x, GameObject y)
		{
			if (x.GetComponent<RecordPrefab>().TimelinePos < y.GetComponent<RecordPrefab>().TimelinePos)
			{
				return -1;
			}
			if (x.GetComponent<RecordPrefab>().TimelinePos > y.GetComponent<RecordPrefab>().TimelinePos)
			{
				return 1;
			}
			if (x.GetComponent<RecordPrefab>().TimelinePos == y.GetComponent<RecordPrefab>().TimelinePos)
			{
				if (x.GetComponent<RecordPrefab>().TimelinePercent < y.GetComponent<RecordPrefab>().TimelinePercent)
				{
					return -1;
				}
				if (x.GetComponent<RecordPrefab>().TimelinePercent > y.GetComponent<RecordPrefab>().TimelinePercent)
				{
					return 1;
				}
			}
			return 0;
		}
	}

	public GameObject RecordPrefabObj;

	public Image RecordImage;

	public TextMeshProUGUI RecordTitle;

	public TextMeshProUGUI RecordDesc;

	public TextMeshProUGUI RecordYear;

	public Transform RecordAlign;

	public GameObject RecordCurrentTimeline;

	public Image TitleToggleImage;

	public Sprite NonToggleSprite;

	public Sprite ToggleSprite;

	public Sprite Community_Thumbnail;

	public GameObject FixBG;

	public Sprite Icon_NowOpen;

	public Sprite Icon_CanOpen;

	public Sprite Icon_Lock;

	public Sprite BG_Over;

	public Sprite BG_Click;

	public GameObject TimelineTr;

	public int NowSelectIndex = -1;

	public int NowFocus = -1;

	public TMP_Dropdown AlignDropdown;

	public int NowSelectDrop;

	private float TimelineStartPos;

	private float TimelinsEndPos;

	private Record_Character NowShowCharacter;

	public Dialogue NowDialogue;

	public List<GameObject> RecordList = new List<GameObject>();

	[HideInInspector]
	public bool isExpend;

	private bool isExpend2;

	private Sprite BaseSprite;

	public GameObject ViewWindow;

	public GameObject NonFocusText;

	public int FixIndex = -1;

	private RecordPrefab _NowRecord;

	[HideInInspector]
	public bool _IsOnPlaybtn;

	public bool _IsRecordImageOn;

	public bool IsRecordOn;

	public StoryReplayV2 MainWindow;

	public ScrollRect PrefabScrollRect;

	public Scrollbar PrefabScroll;

	public ScrollRect DescScrollRect;

	public RectTransform PlayBtn;

	private int TargetIndex;

	private PadLayout DropDownLayout;

	public PadScrollView DropDownPSV;

	private EPadState PadState;

	public int MaxCount = 9;

	public int MinScroll;

	public int MaxScroll = 10;

	private List<RectTransform> RecordTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (GameObject record in RecordList)
			{
				if (!record.GetComponent<RecordPrefab>().Lock && !record.GetComponent<RecordPrefab>().OnlyTitle && record.gameObject.activeInHierarchy)
				{
					list.Add(record.GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	private List<GameObject> PadList
	{
		get
		{
			new List<GameObject>();
			return RecordList.Where((GameObject v) => v.activeInHierarchy).ToList();
		}
	}

	public int PadIndex
	{
		get
		{
			int result = 0;
			for (int i = 0; i < PadList.Count; i++)
			{
				if (_NowRecord != null && PadList[i] == _NowRecord.gameObject)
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

	private void Update()
	{
		if (!IsRecordOn)
		{
			if (AlignDropdown.IsExpanded)
			{
				if (!isExpend2)
				{
					DropClick();
				}
				isExpend2 = true;
			}
			else
			{
				isExpend2 = false;
			}
			if (!_IsRecordImageOn)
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
						RecordExit(0);
					}
				}
				if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
				{
					if (isExpend)
					{
						DropDownOff();
					}
					else
					{
						DropDownOn();
					}
				}
				if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
				{
					if (isExpend)
					{
						AlignDropdown.OnCancel(null);
						return;
					}
					_IsOnPlaybtn = false;
					if (FixIndex != -1)
					{
						FixIndex = -1;
						GamepadManager.SetTargetIndex(TargetIndex);
						GamepadManager.ChangeLayout(Layouts["RecordLayout"]);
						MasterAudio.PlaySound("ArkSystemTap");
						RecordOver(TargetIndex);
					}
				}
			}
		}
		if (GamepadManager.IsLayoutMode && GamepadManager.Get() == Layouts["RecordLayout"])
		{
			Layouts["RecordLayout"].Targets = RecordTrs;
			ChangeScrollMinMax();
		}
	}

	private void DropDownOn()
	{
		AlignDropdown.OnPointerClick(null);
		isExpend = true;
		if (DropDownLayout == null)
		{
			return;
		}
		List<AlignItem> list = Object.FindObjectsOfType<AlignItem>().ToList();
		list.Reverse();
		List<RectTransform> list2 = new List<RectTransform>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].gameObject.activeSelf)
			{
				list[i].Index = i;
				list2.Add(list[i].GetComponent<RectTransform>());
			}
		}
		DropDownLayout.Targets = list2;
		DropDownPSV = GameObject.Find("Dropdown List").GetComponent<PadScrollView>();
		DropDownPSV.MainList = list2.Cast<object>().ToList();
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(DropDownLayout, IndexChange: true);
		GamepadManager.inst.MoveAfterAct(0, SizeChange: false);
	}

	public void DropDownOff()
	{
		AlignDropdown.OnCancel(null);
		isExpend = false;
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts["RecordLayout"], IndexChange: true);
		GamepadManager.inst.MoveAfterAct(0, SizeChange: false);
	}

	private void LoseFocus()
	{
	}

	public void Init()
	{
		AddressableLoadManager.UnloadAllAddressableData();
		ChildClear.Clear(RecordAlign);
		RecordList.Clear();
		TimelineTr.SetActive(SaveManager.NowData.RecordTimelineOn);
		RecordYear.gameObject.SetActive(SaveManager.NowData.RecordTimelineOn);
		BaseSprite = RecordImage.sprite;
		RecordInfo[] array = Resources.LoadAll<RecordInfo>("Records");
		CommunityInfo[] array2 = Resources.LoadAll<CommunityInfo>("CommunityPosts");
		string text = "";
		string text2 = "";
		for (int i = 0; i < array.Length; i++)
		{
			DataStruct dataStruct = new DataStruct
			{
				Title = array[i].Title,
				Desc = array[i].Desc,
				Year = array[i].Year
			};
			RecordPrefab component = Object.Instantiate(RecordPrefabObj, RecordAlign).GetComponent<RecordPrefab>();
			component.Main = this;
			component.Index = i;
			component.SE.SR = PrefabScrollRect;
			component.Title.text = array[i].Title;
			component.Desc = array[i].Desc;
			component.Year = array[i].Year;
			component.TimelinePos = array[i].TimelinePos;
			component.TimelinePercent = array[i].TimelinePercent;
			component.MainImage = array[i].MainImage;
			component.MyDialogue = array[i].RecordDialogue_add;
			component.ObjectName = array[i].name;
			component.UseRecordEffect = array[i].RecordEffect;
			if (SaveManager.NowSaveSlot.SaveLanguage != 0)
			{
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Record", array[i].name + "_Title"), ref dataStruct.Title);
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Record", array[i].name + "_Desc"), ref dataStruct.Desc);
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Record", array[i].name + "_Year"), ref dataStruct.Year);
				if (dataStruct.Title != null)
				{
					component.Title.text = dataStruct.Title;
				}
				if (dataStruct.Title != null)
				{
					component.Desc = dataStruct.Desc;
				}
				if (dataStruct.Title != null)
				{
					component.Year = dataStruct.Year;
				}
			}
			for (int j = 0; j < array[i].Characters.Length; j++)
			{
				component.Characters.Add(array[i].Characters[j]);
			}
			if (SaveManager.NowData.unlockList.NewCheckKey.Contains(component.GetComponent<RecordPrefab>().ObjectName))
			{
				component.NewAlarm.SetActive(value: false);
			}
			else
			{
				component.NewAlarm.SetActive(value: true);
			}
			if (!SaveManager.savemanager._DebugMode)
			{
				if (SaveManager.NowData.unlockList.UnlockRecord.Contains(component.GetComponent<RecordPrefab>().ObjectName))
				{
					component.UnlockObj.gameObject.SetActive(value: true);
					component.LockObj.gameObject.SetActive(value: false);
				}
				else
				{
					component.UnlockObj.gameObject.SetActive(value: false);
					component.LockObj.gameObject.SetActive(value: true);
					component.Lock = true;
					if (array[i].name == "AfterWorld")
					{
						component.LockTitle.text = ScriptLocalization.UI_StoryReplay_Record.AfterWorld_Lock;
					}
				}
			}
			RecordList.Add(component.gameObject);
		}
		DataStruct_Post dataStruct_Post = new DataStruct_Post
		{
			RecordTitle = array2[0].RecordTitle,
			RecordDesc = array2[0].RecordDesc,
			Title = array2[0].Title,
			Desc = array2[0].Desc,
			Year = array2[0].Year,
			Writer = array2[0].Writer
		};
		RecordPrefab component2 = Object.Instantiate(RecordPrefabObj, RecordAlign).GetComponent<RecordPrefab>();
		component2.Main = this;
		component2.Index = 0;
		component2.SE.SR = PrefabScrollRect;
		LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", array2[0].name + "_RecordTitle"), ref dataStruct_Post.RecordTitle);
		LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", array2[0].name + "_RecordDesc"), ref dataStruct_Post.RecordDesc);
		LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", array2[0].name + "_Year"), ref dataStruct_Post.Year);
		component2.Title.text = dataStruct_Post.RecordTitle;
		component2.Desc = dataStruct_Post.RecordDesc;
		component2.Year = dataStruct_Post.Year;
		component2.TimelinePos = array2[0].TimelinePos;
		component2.TimelinePercent = array2[0].TimelinePercent;
		component2.MainImage = Community_Thumbnail;
		component2.ObjectName = ScriptRecordLocalization.CommunityKeys.CommunityPost_Key;
		component2.Community = true;
		for (int k = 0; k < array2[0].Characters.Length; k++)
		{
			component2.Characters.Add(array2[0].Characters[k]);
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(component2.GetComponent<RecordPrefab>().ObjectName))
		{
			component2.NewAlarm.SetActive(value: false);
		}
		else
		{
			component2.NewAlarm.SetActive(value: true);
		}
		if (!SaveManager.savemanager._DebugMode)
		{
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains(component2.GetComponent<RecordPrefab>().ObjectName))
			{
				component2.UnlockObj.gameObject.SetActive(value: true);
				component2.LockObj.gameObject.SetActive(value: false);
			}
			else
			{
				component2.UnlockObj.gameObject.SetActive(value: false);
				component2.LockObj.gameObject.SetActive(value: true);
				component2.Lock = true;
			}
		}
		RecordList.Add(component2.gameObject);
		RecordList.Sort(new RecordComparer());
		List<GameObject> list = new List<GameObject>();
		if (SaveManager.NowData.RecordTimelineOn)
		{
			for (int l = 0; l < RecordList.Count; l++)
			{
				if (RecordList[l].GetComponent<RecordPrefab>().TimelinePos.ToString() != text)
				{
					text = RecordList[l].GetComponent<RecordPrefab>().TimelinePos.ToString();
					RecordPrefab component3 = Object.Instantiate(RecordPrefabObj, RecordAlign).GetComponent<RecordPrefab>();
					component3.OnlyTitle = true;
					component3.Main = this;
					component3.SE.SR = PrefabScrollRect;
					switch (RecordList[l].GetComponent<RecordPrefab>().TimelinePos)
					{
					case Record_TimelinePos.REALITY:
						text2 = ScriptLocalization.UI_StoryReplay.Record_1;
						component3.TimelinePos = Record_TimelinePos.REALITY;
						component3.TimelinePercent = -1;
						break;
					case Record_TimelinePos.LOOP_FIRST:
						text2 = ScriptLocalization.UI_StoryReplay.Record_2;
						component3.TimelinePos = Record_TimelinePos.LOOP_FIRST;
						component3.TimelinePercent = -1;
						break;
					case Record_TimelinePos.LOOP_SECOND:
						text2 = ScriptLocalization.UI_StoryReplay.Record_3;
						component3.TimelinePos = Record_TimelinePos.LOOP_SECOND;
						component3.TimelinePercent = -1;
						break;
					case Record_TimelinePos.FROZEN:
						text2 = ScriptLocalization.UI_StoryReplay.Record_4;
						component3.TimelinePos = Record_TimelinePos.FROZEN;
						component3.TimelinePercent = -1;
						break;
					case Record_TimelinePos.ROGUELIKE:
						text2 = ScriptLocalization.UI_StoryReplay.Record_5;
						component3.TimelinePos = Record_TimelinePos.ROGUELIKE;
						component3.TimelinePercent = -1;
						break;
					case Record_TimelinePos.AFTERWORLD:
						text2 = "???";
						component3.TimelinePos = Record_TimelinePos.AFTERWORLD;
						component3.TimelinePercent = -1;
						break;
					}
					component3.OnlyTitleDesc.text = text2;
					list.Add(component3.gameObject);
				}
			}
		}
		if (list.Count > 0)
		{
			RecordList.AddRange(list);
		}
		RecordList.Sort(new RecordComparer());
		GameObject gameObject = new GameObject();
		for (int m = 0; m < RecordList.Count; m++)
		{
			RecordList[m].transform.SetParent(gameObject.transform);
		}
		for (int n = 0; n < RecordList.Count; n++)
		{
			RecordList[n].transform.SetParent(RecordAlign);
			RecordList[n].GetComponent<RecordPrefab>().Index = n;
		}
		Object.Destroy(gameObject);
		RecordExit(1);
		FixIndex = -1;
		AlignDropdown.options.Clear();
		List<string> dataKeys = new List<string>();
		List<GDECharacterData> list2 = new List<GDECharacterData>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		foreach (string item2 in dataKeys)
		{
			if (!(item2 == "LucyC"))
			{
				GDECharacterData item = new GDECharacterData(item2);
				list2.Add(item);
			}
		}
		List<TMP_Dropdown.OptionData> list3 = new List<TMP_Dropdown.OptionData>();
		list3.Add(new TMP_Dropdown.OptionData());
		list3.Add(new TMP_Dropdown.OptionData());
		list3.Add(new TMP_Dropdown.OptionData());
		list3.Add(new TMP_Dropdown.OptionData());
		list3[0].text = ScriptLocalization.UI_StoryReplay.ShowAll;
		list3[1].text = ScriptLocalization.StoryNames.Lucy;
		list3[2].text = ScriptLocalization.StoryNames.Chiyo;
		list3[3].text = ScriptLocalization.StoryNames.Clyne;
		foreach (TMP_Dropdown.OptionData item3 in list3)
		{
			AlignDropdown.options.Add(item3);
		}
		for (int num = 0; num < list2.Count; num++)
		{
			if (!(list2[num].Key == GDEItemKeys.Character_Trisha) && !(list2[num].Key == GDEItemKeys.Character_Priest) && !(list2[num].Key == GDEItemKeys.Character_Queen) && !(list2[num].Key == GDEItemKeys.Character_TW_Blue) && !(list2[num].Key == GDEItemKeys.Character_TW_Red) && !(list2[num].Key == GDEItemKeys.Character_Mement) && !(list2[num].Key == GDEItemKeys.Character_Momori) && !(list2[num].Key == GDEItemKeys.Character_AllyDoll))
			{
				TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
				optionData.text = list2[num].name;
				AlignDropdown.options.Add(optionData);
			}
		}
		list3.Add(new TMP_Dropdown.OptionData());
		list3[4].text = "etc.";
		AlignDropdown.options.Add(list3[4]);
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = 0,
			TargetType = typeof(RecordPrefab),
			LayoutType = typeof(RecordWindow),
			UseBox = false,
			CanChangeLayout = false,
			DontDestroy = true
		};
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 1,
			Index = 1,
			TargetType = typeof(Button),
			LayoutType = typeof(RecordWindow),
			UseBox = false,
			CanChangeLayout = false,
			DontDestroy = true
		};
		padLayout2.Targets.Add(PlayBtn);
		if (!Layouts.ContainsKey("RecordLayout"))
		{
			Layouts.Add("RecordLayout", padLayout);
			GamepadManager.Add(padLayout2);
		}
		if (!Layouts.ContainsKey("ButtonLayout"))
		{
			Layouts.Add("ButtonLayout", padLayout2);
			GamepadManager.Add(padLayout);
		}
		DropDownLayout = new PadLayout
		{
			Index = GamepadManager.LayoutMax,
			ColumnNum = 1,
			OnlyMoveVertical = true,
			TargetType = typeof(TMP_Dropdown),
			LayoutType = typeof(RecordWindow),
			CanChangeLayout = false,
			UseBox = false,
			DontDestroy = true
		};
		if (!Layouts.ContainsKey("DropDownLayout"))
		{
			Layouts.Add("DropDownLayout", DropDownLayout);
			GamepadManager.Add(DropDownLayout);
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(Layouts["RecordLayout"]);
		}
	}

	private void DropClick()
	{
		AlignItem[] array = Object.FindObjectsOfType<AlignItem>();
		MasterAudio.PlaySound("ArkSystemTap");
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Index = Mathf.Abs(i - array.Length);
			array[i].Main = this;
		}
	}

	public void ItemClick(int index = -1)
	{
		MasterAudio.PlaySound("ArkSystemTap");
		int num = 0;
		num = AlignDropdown.value;
		if (GamepadManager.IsPad)
		{
			num = index - 1;
			if (num < 0)
			{
				num = 0;
			}
		}
		else
		{
			num = AlignDropdown.value;
		}
		switch (num)
		{
		case 0:
			NowShowCharacter = Record_Character.ALL;
			break;
		case 1:
			NowShowCharacter = Record_Character.LUCY;
			break;
		case 2:
			NowShowCharacter = Record_Character.CHIYO;
			break;
		case 3:
			NowShowCharacter = Record_Character.CLYNE;
			break;
		case 4:
			NowShowCharacter = Record_Character.HEIN;
			break;
		case 5:
			NowShowCharacter = Record_Character.JOEY;
			break;
		case 6:
			NowShowCharacter = Record_Character.SIZZ;
			break;
		case 7:
			NowShowCharacter = Record_Character.MISSCHAIN;
			break;
		case 8:
			NowShowCharacter = Record_Character.AZAR;
			break;
		case 9:
			NowShowCharacter = Record_Character.LIAN;
			break;
		case 10:
			NowShowCharacter = Record_Character.PHOENIX;
			break;
		case 11:
			NowShowCharacter = Record_Character.IRONHEART;
			break;
		case 12:
			NowShowCharacter = Record_Character.CHARON;
			break;
		case 13:
			NowShowCharacter = Record_Character.SILVERSTEIN;
			break;
		case 14:
			NowShowCharacter = Record_Character.NARHAN;
			break;
		case 15:
			NowShowCharacter = Record_Character.ILYA;
			break;
		case 16:
			NowShowCharacter = Record_Character.LERYN;
			break;
		case 17:
			NowShowCharacter = Record_Character.ETC;
			break;
		}
		foreach (GameObject record in RecordList)
		{
			if (NowShowCharacter == Record_Character.ALL)
			{
				record.SetActive(value: true);
			}
			else if (record.GetComponent<RecordPrefab>().Characters.Contains(NowShowCharacter))
			{
				record.SetActive(value: true);
			}
			else if (record.GetComponent<RecordPrefab>().OnlyTitle)
			{
				record.SetActive(value: true);
			}
			else
			{
				record.SetActive(value: false);
			}
		}
	}

	private void ShowRecordByValue(int value)
	{
		foreach (GameObject record in RecordList)
		{
			record.gameObject.SetActive(value: false);
		}
	}

	public void RecordOver(int index)
	{
		if (RecordList[index].GetComponent<RecordPrefab>().Lock)
		{
			if (GamepadManager.IsPad)
			{
				Layouts["RecordLayout"].UseBox = true;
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
		OpenRecord(RecordList[index].GetComponent<RecordPrefab>(), PlayRecord: false);
		NowFocus = index;
		if (NowSelectIndex == index)
		{
			return;
		}
		foreach (GameObject record in RecordList)
		{
			if (record.GetComponent<RecordPrefab>().Index != NowSelectIndex && !record.GetComponent<RecordPrefab>().Lock)
			{
				record.GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 0f);
			}
		}
		RecordList[index].GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 1f);
		RecordList[index].GetComponent<RecordPrefab>().BG.sprite = BG_Over;
	}

	public void RecordClick(int index)
	{
		if (RecordList[index].GetComponent<RecordPrefab>().Lock)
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
		RecordOver(index);
		NowSelectIndex = index;
		NowFocus = index;
		TargetIndex = GamepadManager.GetTargetIndex();
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts["ButtonLayout"]);
		foreach (GameObject record in RecordList)
		{
			if (record.GetComponent<RecordPrefab>().Index != NowSelectIndex && !record.GetComponent<RecordPrefab>().Lock)
			{
				record.GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 0f);
				record.GetComponent<RecordPrefab>().Icon.sprite = Icon_CanOpen;
			}
		}
		RecordList[index].GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 1f);
		RecordList[index].GetComponent<RecordPrefab>().BG.sprite = BG_Click;
		RecordList[index].GetComponent<RecordPrefab>().Icon.sprite = Icon_NowOpen;
		OpenRecord(RecordList[index].GetComponent<RecordPrefab>(), PlayRecord: true);
	}

	public void RecordExit(int index)
	{
		NowFocus = -1;
		if (FixIndex == -1)
		{
			ViewWindow.SetActive(value: false);
			NonFocusText.SetActive(value: true);
			NowSelectIndex = -1;
			foreach (GameObject record in RecordList)
			{
				if (!record.GetComponent<RecordPrefab>().Lock)
				{
					record.GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 0f);
					record.GetComponent<RecordPrefab>().Icon.sprite = Icon_CanOpen;
				}
			}
		}
		if (RecordList[index].GetComponent<RecordPrefab>().Lock || NowSelectIndex == index)
		{
			return;
		}
		foreach (GameObject record2 in RecordList)
		{
			if (record2.GetComponent<RecordPrefab>().Index != NowSelectIndex && !record2.GetComponent<RecordPrefab>().Lock)
			{
				record2.GetComponent<RecordPrefab>().BG.color = new Color(1f, 1f, 1f, 0f);
				record2.GetComponent<RecordPrefab>().Icon.sprite = Icon_CanOpen;
			}
		}
	}

	private void OpenRecord(RecordPrefab NowRecord, bool PlayRecord)
	{
		if (!NowRecord.Lock)
		{
			RecordTitle.text = NowRecord.Title.text;
			RecordDesc.text = NowRecord.Desc;
			switch (NowRecord.TimelinePos)
			{
			case Record_TimelinePos.REALITY:
				RecordYear.text = NowRecord.Year;
				break;
			case Record_TimelinePos.LOOP_FIRST:
				RecordYear.text = "A.A. " + NowRecord.Year;
				break;
			case Record_TimelinePos.LOOP_SECOND:
				RecordYear.text = "A.A. " + NowRecord.Year;
				break;
			case Record_TimelinePos.FROZEN:
				RecordYear.text = "???";
				break;
			case Record_TimelinePos.ROGUELIKE:
				RecordYear.text = "???";
				break;
			case Record_TimelinePos.AFTERWORLD:
				RecordYear.text = "???";
				break;
			}
			if (NowRecord.MainImage != null)
			{
				RecordImage.sprite = NowRecord.MainImage;
			}
			else
			{
				RecordImage.sprite = BaseSprite;
			}
			SetTimelinePos(NowRecord.TimelinePos, NowRecord.TimelinePercent);
			if (NowRecord.MyDialogue.AssetGUID.IsEmpty())
			{
				NowDialogue.tree = null;
			}
			else if (PlayRecord)
			{
				NowDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(NowRecord.MyDialogue, AddressableLoadManager.ManageType.StoryRecord);
			}
			if (SaveManager.NowData.unlockList.NewCheckKey.Contains(NowRecord.ObjectName))
			{
				NowRecord.NewAlarm.SetActive(value: false);
			}
			_NowRecord = NowRecord;
		}
	}

	public void VoiceStart()
	{
		if (NowSelectIndex == -1)
		{
			return;
		}
		TimelineTr.SetActive(value: false);
		MasterAudio.PlaySound("ArkSystemClick");
		IsRecordOn = true;
		PadState = EPadState.Playing;
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
		}
		if (NowDialogue.tree == null && _NowRecord != null && !_NowRecord.MyDialogue.AssetGUID.IsEmpty())
		{
			NowDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(_NowRecord.MyDialogue, AddressableLoadManager.ManageType.StoryRecord);
		}
		if (NowDialogue.tree == null)
		{
			if (_NowRecord.Community)
			{
				UIManager.InstantiateActive(AddressableLoadManager.LoadAsyncCompletion<GameObject>("StoryReplayV2/Record_Community.prefab", AddressableLoadManager.ManageType.StoryRecord)).GetComponent<Record_Community>().RW = this;
			}
			else
			{
				UIManager.inst.JournalImageOut(RecordImage.sprite, this);
				_IsRecordImageOn = true;
			}
		}
		else
		{
			UIManager.inst.StartCoroutine(RecordStart(NowDialogue));
		}
		if (!SaveManager.NowData.unlockList.NewCheckKey.Contains(_NowRecord.ObjectName))
		{
			SaveManager.NowData.unlockList.NewCheckKey.Add(_NowRecord.ObjectName);
			_NowRecord.NewAlarm.SetActive(value: false);
		}
	}

	public IEnumerator RecordStart(Dialogue dial)
	{
		MasterAudio.StopBus("Ambi");
		MasterAudio.FadeBusToVolume("Ambi", 1f, 1f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSecondsRealtime(1f);
		MainWindow.gameObject.SetActive(value: false);
		dial.DialogueEnd.RemoveAllListeners();
		dial.DialogueEnd.AddListener(delegate
		{
			DialogueEndDel(_NowRecord.UseRecordEffect);
		});
		dial.Activate();
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: true);
		if (_NowRecord.UseRecordEffect)
		{
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
			UIManager.inst.UIcameraAni.Play("UI_VoiceRecordStart");
		}
		else
		{
			UIManager.inst.UIcameraAni.Play("UIDefult");
			yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		}
		UIManager.inst.TextDialogue.NoSkip = false;
		VoiceR.VoiceRStarted = true;
		VoiceR.NowStoryDial = dial;
	}

	public void DialogueEndDel(bool RecordEffect)
	{
		VoiceR.VoiceRStarted = false;
		UIManager.inst.StartCoroutine(_DialogueEndDel(RecordEffect));
	}

	public IEnumerator _DialogueEndDel(bool RecordEffect)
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
		PadState = EPadState.Record;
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
		if (RecordEffect)
		{
			UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
			yield return new WaitForSecondsRealtime(0.3f);
			MainWindow.gameObject.SetActive(value: true);
			TimelineTr.SetActive(SaveManager.NowData.RecordTimelineOn);
			yield return new WaitForSecondsRealtime(0.7f);
			UIManager.inst.UIcameraAni.Play("UI_ArkSystem");
			MasterAudio.PlaySound("ArkSystemAmbiLoop");
			yield return new WaitForSeconds(1f);
			MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
		}
		else
		{
			UIManager.inst.UIcameraAni.Play("UI_ArkSystem");
			MainWindow.gameObject.SetActive(value: true);
			TimelineTr.SetActive(SaveManager.NowData.RecordTimelineOn);
			MasterAudio.PlaySound("ArkSystemAmbiLoop");
			yield return new WaitForSeconds(1f);
			MasterAudio.FadeBusToVolume("Ambi", 1f, 0.5f);
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(ScriptRecordLocalization.RecordKeys.SecretReunion_Key))
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.HiddenHelper_Key);
			GetRecord(ScriptRecordLocalization.RecordKeys.HiddenHelper_Key).UnlockObj.SetActive(value: true);
			GetRecord(ScriptRecordLocalization.RecordKeys.HiddenHelper_Key).LockObj.SetActive(value: false);
			GetRecord(ScriptRecordLocalization.RecordKeys.HiddenHelper_Key).Lock = false;
		}
		if (SaveManager.NowData.unlockList.NewCheckKey.Contains(ScriptRecordLocalization.RecordKeys.HiddenHelper_Key))
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.PotionDevelopmentDiary_Key);
			GetRecord(ScriptRecordLocalization.RecordKeys.PotionDevelopmentDiary_Key).UnlockObj.SetActive(value: true);
			GetRecord(ScriptRecordLocalization.RecordKeys.PotionDevelopmentDiary_Key).LockObj.SetActive(value: false);
			GetRecord(ScriptRecordLocalization.RecordKeys.PotionDevelopmentDiary_Key).Lock = false;
		}
	}

	private void SetTimelinePos(Record_TimelinePos Pos, int Percent)
	{
		float num = 0f;
		float num2 = 0f;
		switch (Pos)
		{
		case Record_TimelinePos.REALITY:
			num = -932f;
			num2 = -725f;
			break;
		case Record_TimelinePos.LOOP_FIRST:
			num = -715f;
			num2 = 170f;
			break;
		case Record_TimelinePos.LOOP_SECOND:
			num = 180f;
			num2 = 578f;
			break;
		case Record_TimelinePos.FROZEN:
			num = 588f;
			num2 = 755f;
			break;
		case Record_TimelinePos.ROGUELIKE:
			num = 765f;
			num2 = 933f;
			break;
		case Record_TimelinePos.AFTERWORLD:
			num = 1000f;
			num2 = 1001f;
			break;
		}
		float endValue = (num2 - num) / 100f * (float)Percent + num;
		RecordCurrentTimeline.GetComponent<RectTransform>().DOAnchorPosX(endValue, 0.25f);
	}

	public void SetPrefabScrollValue(float value)
	{
		PrefabScrollRect.verticalScrollbar.value += value;
	}

	public void SetDescScrollValue(float value)
	{
		DescScrollRect.verticalScrollbar.value += value;
	}

	private RecordPrefab GetRecord(string name)
	{
		RecordPrefab result = null;
		foreach (GameObject record in RecordList)
		{
			if (record.GetComponent<RecordPrefab>().ObjectName == name)
			{
				result = record.GetComponent<RecordPrefab>();
			}
		}
		return result;
	}

	private void ChangeScrollMinMax()
	{
		if (PadIndex == 0)
		{
			MinScroll = 0;
			MaxScroll = MaxCount;
			PrefabScroll.value = 1f;
		}
		else if (PadIndex == PadList.Count - 1)
		{
			MaxScroll = PadList.Count - 1;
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
			PrefabScrollRect.content.localPosition = new Vector2(0f, y - RecordPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
		}
		else if (PadIndex >= MaxScroll)
		{
			MinScroll++;
			MaxScroll++;
			if (MaxScroll >= PadList.Count - 1)
			{
				MaxScroll = PadList.Count - 1;
			}
			if (MinScroll >= MaxScroll - MaxCount)
			{
				MinScroll = MaxScroll - MaxCount;
			}
			float y2 = PrefabScrollRect.content.localPosition.y;
			PrefabScrollRect.content.localPosition = new Vector2(0f, y2 + RecordPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
		}
	}
}
