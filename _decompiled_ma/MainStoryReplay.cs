using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainStoryReplay : ReplayBase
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
	}

	public class IndexComparer : IComparer<MainStoryReplayInfo>
	{
		public int Compare(MainStoryReplayInfo x, MainStoryReplayInfo y)
		{
			if (x.StoryPartType < y.StoryPartType)
			{
				return -1;
			}
			if (x.StoryPartType > y.StoryPartType)
			{
				return 1;
			}
			if (x.Index < y.Index)
			{
				return -1;
			}
			if (x.Index > y.Index)
			{
				return 1;
			}
			return 0;
		}
	}

	public class MainStoryComparer : IComparer<MainStoryReplayPrefab>
	{
		public int Compare(MainStoryReplayPrefab x, MainStoryReplayPrefab y)
		{
			if (x.StoryPartType < y.StoryPartType)
			{
				return -1;
			}
			if (x.StoryPartType > y.StoryPartType)
			{
				return 1;
			}
			if (!x.OnlyTitle && y.OnlyTitle)
			{
				return 1;
			}
			if (x.OnlyTitle && !y.OnlyTitle)
			{
				return -1;
			}
			if (x.Index < y.Index)
			{
				return -1;
			}
			if (x.Index > y.Index)
			{
				return 1;
			}
			return 0;
		}
	}

	public GameObject MainStoryPrefabObj;

	public Image MainImage;

	public TextMeshProUGUI MainTitle;

	public TextMeshProUGUI MainDesc;

	public TextMeshProUGUI MainYear;

	public Transform Align;

	public Image TitleToggleImage;

	public Sprite NonToggleSprite;

	public Sprite ToggleSprite;

	public GameObject FixBG;

	public Sprite Icon_NowOpen;

	public Sprite Icon_CanOpen;

	public Sprite Icon_Lock;

	public Sprite BG_Over;

	public Sprite BG_Click;

	public int NowSelectIndex = -1;

	public int NowFocus = -1;

	public List<MainStoryReplayPrefab> ObjectList = new List<MainStoryReplayPrefab>();

	public Sprite BaseSprite;

	public GameObject ViewWindow;

	public GameObject NonFocusText;

	public int FixIndex = -1;

	private MainStoryReplayPrefab _NowRecord;

	private bool _IsOnPlaybtn;

	public bool IsRecordOn;

	public StoryReplayV2 MainWindow;

	public ScrollRect PrefabScrollRect;

	public ScrollRect DescScrollRect;

	private int TargetIndex;

	private EPadState PadState;

	public Button PlayBtn;

	public GameObject LoopMapObj;

	private List<Action> ActionList = new List<Action>();

	public bool IsStart;

	public int MaxCount = 10;

	private int MinScroll;

	private int MaxScroll = 10;

	private List<RectTransform> RecordTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (MainStoryReplayPrefab @object in ObjectList)
			{
				if (!@object.Lock && @object.gameObject.activeInHierarchy && !@object.OnlyTitle)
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
				if (ObjectList[i] == _NowRecord)
				{
					result = i;
				}
			}
			return result;
		}
	}

	public void StartLucy4Map()
	{
		UIManager.inst.UIcameraAni.Play("UIDefult");
		FieldSystem.instance.Player.SetActive(value: true);
	}

	public void IsOnPlayBtn(bool b)
	{
		_IsOnPlaybtn = b;
	}

	private void Start()
	{
		Init();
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
					GamepadManager.ChangeLayout(Layouts["ReplayLayout"]);
					MasterAudio.PlaySound("ArkSystemTap");
					PrefabOver(TargetIndex);
				}
			}
		}
		if (GamepadManager.IsLayoutMode && GamepadManager.Get() == Layouts["ReplayLayout"])
		{
			Layouts["ReplayLayout"].Targets = RecordTrs;
			ChangeScrollMinMax();
		}
	}

	public void Init()
	{
		PlayData.TSavedata.IsReplay = false;
		FieldSystem.instance.Playercontrol.Spinedata.skeletonDataAsset = FieldSystem.instance.LucySpineData;
		FieldSystem.instance.Playercontrol.Spinedata.initialSkinName = SaveManager.NowData.LucySkin;
		FieldSystem.instance.Playercontrol.Spinedata.Initialize(overwrite: true);
		ActionList.Add(IntroStart);
		ActionList.Add(FirstDieStory);
		ActionList.Add(SecondDieStory);
		ActionList.Add(DreamStart);
		ActionList.Add(LucyStory1);
		ActionList.Add(FirstKingClear);
		ActionList.Add(AzarPhoenixDialogue);
		ActionList.Add(SecondKingClear);
		ActionList.Add(AzarCrimsonArchive);
		ActionList.Add(EP5_KingDown);
		ActionList.Add(EP5_AzarBattleAfter);
		ActionList.Add(EP5_PhoenixAwakeLucy);
		ActionList.Add(EP6_BeforeAzarMeet);
		ActionList.Add(EP6_AzarBattleBefore);
		ActionList.Add(EP6_AzarBattleAfter);
		ActionList.Add(EP6_MasterDialogue);
		ActionList.Add(EP6_LastBattleAfter1);
		ActionList.Add(EP6_LastBattleAfter2);
		ActionList.Add(NormalEnding);
		ActionList.Add(TrueEnding_1);
		ActionList.Add(TrueEnding_2);
		ActionList.Add(SwimDLCStory);
		ActionList.Add(CasinoDLCStory);
		ActionList.Add(JohanStory);
		MainStoryReplayInfo[] array = Resources.LoadAll<MainStoryReplayInfo>("MainStoryReplay");
		List<MainStoryReplayInfo> list = new List<MainStoryReplayInfo>();
		MainStoryReplayInfo[] array2 = array;
		foreach (MainStoryReplayInfo item in array2)
		{
			list.Add(item);
		}
		list.Sort(new IndexComparer());
		MainStoryReplayPrefab component = UnityEngine.Object.Instantiate(MainStoryPrefabObj, Align).GetComponent<MainStoryReplayPrefab>();
		component.Index = 0;
		component.OnlyTitleDesc.text = ScriptLocalization.System.SwimDLC;
		component.Main = this;
		component.SE.SR = PrefabScrollRect;
		component.OnlyTitle = true;
		component.StoryPartType = EStoryPartType.SwimDLC;
		ObjectList.Add(component);
		MainStoryReplayPrefab component2 = UnityEngine.Object.Instantiate(MainStoryPrefabObj, Align).GetComponent<MainStoryReplayPrefab>();
		component2.Index = 0;
		component2.OnlyTitleDesc.text = ScriptLocalization.System.CasinoDLC;
		component2.Main = this;
		component2.SE.SR = PrefabScrollRect;
		component2.OnlyTitle = true;
		component2.StoryPartType = EStoryPartType.CasinoDLC;
		ObjectList.Add(component2);
		MainStoryReplayPrefab component3 = UnityEngine.Object.Instantiate(MainStoryPrefabObj, Align).GetComponent<MainStoryReplayPrefab>();
		component3.Index = 0;
		component3.OnlyTitleDesc.text = ScriptLocalization.System.JohanStory;
		component3.Main = this;
		component3.SE.SR = PrefabScrollRect;
		component3.OnlyTitle = true;
		component3.StoryPartType = EStoryPartType.JohanStory;
		ObjectList.Add(component3);
		MainStoryReplayPrefab component4 = UnityEngine.Object.Instantiate(MainStoryPrefabObj, Align).GetComponent<MainStoryReplayPrefab>();
		component4.Index = 0;
		component4.OnlyTitleDesc.text = ScriptLocalization.UI_StoryReplay_MainStory.Title;
		component4.Main = this;
		component4.SE.SR = PrefabScrollRect;
		component4.OnlyTitle = true;
		component4.StoryPartType = EStoryPartType.MainStory;
		ObjectList.Add(component4);
		for (int j = 0; j < list.Count; j++)
		{
			DataStruct dataStruct = new DataStruct
			{
				Title = list[j].Title,
				Desc = list[j].Desc
			};
			LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Replay", list[j].name + "_Title"), ref dataStruct.Title);
			LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Replay", list[j].name + "_Desc"), ref dataStruct.Desc);
			MainStoryReplayPrefab component5 = UnityEngine.Object.Instantiate(MainStoryPrefabObj, Align).GetComponent<MainStoryReplayPrefab>();
			component5.Index = j;
			component5.Title.text = dataStruct.Title;
			component5.Desc = dataStruct.Desc;
			component5.Main = this;
			component5.SE.SR = PrefabScrollRect;
			component5.MainImage = AddressableLoadManager.LoadAsyncCompletion<Sprite>(list[j].MainImage, AddressableLoadManager.ManageType.Stage);
			component5.StoryPartType = list[j].StoryPartType;
			component5.MyEvent = SetButtonInteractable;
			component5.MyEvent = (Action)Delegate.Combine(component5.MyEvent, ActionList[j]);
			if (!SaveManager.savemanager._DebugMode)
			{
				switch (j)
				{
				case 0:
					if (!SaveManager.NowData.IntrolEnd)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 1:
					if (!SaveManager.NowData.TutorialEnd)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 2:
					if (!SaveManager.NowData.ViewLoop)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 3:
					if (!SaveManager.NowData.ViewDream1)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 4:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 2)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 5:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 3)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 6:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 4)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 7:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 5)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 8:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 6)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 9:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 7)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 10:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 7)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 11:
					if (!SaveManager.NowData.storydata.LucyWakeUp && SaveManager.NowData.storydata.MainStoryProgress <= 7)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 12:
					if (!SaveManager.NowData.storydata.MasterMapIn || SaveManager.NowData.storydata.MainStoryProgress <= 7)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 13:
					if (!SaveManager.NowData.storydata.MasterMapIn || SaveManager.NowData.storydata.MainStoryProgress <= 7)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 14:
					if (!SaveManager.NowData.storydata.WinAzarBattle && SaveManager.NowData.storydata.MainStoryProgress <= 8)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 15:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 8)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 16:
					if (SaveManager.NowData.storydata.MainStoryProgress <= 8)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 17:
					if (!SaveManager.NowData.storydata.WinMasterBattle || SaveManager.NowData.storydata.MainStoryProgress <= 8)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 18:
					if (!SaveManager.NowData.statistics.NormalEndingClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 19:
					if (!SaveManager.NowData.statistics.TrueEndingClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 20:
					if (!SaveManager.NowData.statistics.TrueEndingClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 21:
					if (!CharacterSkinData.SteamDLCCheck(2780000u) || !SaveManager.NowData.storydata.MonkQuestClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 22:
					if (!CharacterSkinData.SteamDLCCheck(3193720u) || !SaveManager.NowData.storydata.CasinoDLCQuestClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				case 23:
					if (!SaveManager.NowData.storydata.JohanQuestClear)
					{
						component5.GetComponent<MainStoryReplayPrefab>().Lock = true;
					}
					break;
				}
				if (component5.GetComponent<MainStoryReplayPrefab>().Lock)
				{
					component5.GetComponent<MainStoryReplayPrefab>().UnlockObj.gameObject.SetActive(value: false);
					component5.GetComponent<MainStoryReplayPrefab>().LockObj.gameObject.SetActive(value: true);
					if (component5.GetComponent<MainStoryReplayPrefab>().StoryPartType == EStoryPartType.MainStory)
					{
						component5.GetComponent<MainStoryReplayPrefab>().LockDesc.text = ScriptLocalization.UI_StoryReplay.PrefabLock;
					}
					else if (component5.GetComponent<MainStoryReplayPrefab>().StoryPartType == EStoryPartType.SwimDLC)
					{
						component5.GetComponent<MainStoryReplayPrefab>().LockDesc.text = ScriptLocalization.UI_StoryReplay_MainStory.SwimDLCLockDesc;
					}
					else if (component5.GetComponent<MainStoryReplayPrefab>().StoryPartType == EStoryPartType.CasinoDLC)
					{
						component5.GetComponent<MainStoryReplayPrefab>().LockDesc.text = ScriptLocalization.UI_StoryReplay_MainStory.CasinoDLCLockDesc;
					}
					else if (component5.GetComponent<MainStoryReplayPrefab>().StoryPartType == EStoryPartType.JohanStory)
					{
						component5.GetComponent<MainStoryReplayPrefab>().LockDesc.text = ScriptLocalization.UI_StoryReplay_MainStory.JohanStoryLockDesc;
					}
				}
				else
				{
					component5.GetComponent<MainStoryReplayPrefab>().UnlockObj.gameObject.SetActive(value: true);
					component5.GetComponent<MainStoryReplayPrefab>().LockObj.gameObject.SetActive(value: false);
				}
			}
			ObjectList.Add(component5);
		}
		ObjectList.Sort(new MainStoryComparer());
		GameObject gameObject = new GameObject();
		for (int k = 0; k < ObjectList.Count; k++)
		{
			ObjectList[k].transform.SetParent(gameObject.transform);
		}
		for (int l = 0; l < ObjectList.Count; l++)
		{
			ObjectList[l].transform.SetParent(Align);
			ObjectList[l].GetComponent<MainStoryReplayPrefab>().Index = l;
		}
		UnityEngine.Object.Destroy(gameObject);
		PrefabExit(0);
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = 0,
			TargetType = typeof(MainStoryReplayPrefab),
			LayoutType = typeof(MainStoryReplay),
			UseBox = false,
			CanChangeLayout = false
		};
		Layouts.Add("ReplayLayout", padLayout);
		PadLayout padLayout2 = new PadLayout
		{
			ColumnNum = 1,
			Index = 1,
			TargetType = typeof(Button),
			LayoutType = typeof(MainStoryReplay),
			UseBox = false,
			CanChangeLayout = false
		};
		padLayout2.Targets.Add(PlayBtn.GetComponent<RectTransform>());
		Layouts.Add("ButtonLayout", padLayout2);
		if (!GamepadManager.Find(padLayout))
		{
			GamepadManager.ListClear();
			GamepadManager.Add(padLayout);
			GamepadManager.Add(padLayout2);
		}
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(padLayout);
		}
	}

	private void SetButtonInteractable()
	{
		PlayBtn.interactable = false;
	}

	private void IntroStart()
	{
		PlayData.TSavedata._ReplayType = ReplayType.Intro;
		FieldSystem.instance.IntroStart();
		MainWindow.SelfDestroy();
	}

	private void FirstDieStory()
	{
		PlayData.TSavedata._ReplayType = ReplayType.FirstDie_Azar;
		StartCoroutine(Co_FirstDieStory());
	}

	private IEnumerator Co_FirstDieStory()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.GoAzarOpningMap();
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void SecondDieStory()
	{
		PlayData.TSavedata._ReplayType = ReplayType.SecondDie;
		LoopMap componentInChildren = UnityEngine.Object.Instantiate(LoopMapObj).GetComponentInChildren<LoopMap>();
		componentInChildren.Objects.gameObject.SetActive(value: false);
		componentInChildren.CanvasObj.SetActive(value: false);
		componentInChildren.SecondDeath.SetActive(value: true);
		componentInChildren.transform.parent.SetParent(UIManager.inst.FadeUp.transform);
		MainWindow.SelfDestroy();
	}

	private void DreamStart()
	{
		PlayData.TSavedata._ReplayType = ReplayType.Dream;
		GameObject obj = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Map_Dream1).Gameobject_Path, AddressableLoadManager.ManageType.Stage);
		obj.SetActive(value: true);
		obj.GetComponent<MapChange>().GoMap(Nosound: true);
		FieldSystem.instance.NowMap.MapSound();
		MainWindow.SelfDestroy();
	}

	private void LucyStory1()
	{
		PlayData.TSavedata._ReplayType = ReplayType.LucyStory1;
		FieldSystem.instance.LucyStory_1Start();
		MainWindow.SelfDestroy();
	}

	private void FirstKingClear()
	{
		PlayData.TSavedata._ReplayType = ReplayType.FirstKingClear;
		StartCoroutine(Co_FirstKingClear());
	}

	private IEnumerator Co_FirstKingClear()
	{
		PlayData.TSavedata.StageNum = 5;
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage4);
		yield return new WaitForSeconds(2f);
		SpriteRenderer[] componentsInChildren = UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().SetParentMap.GetComponentsInChildren<SpriteRenderer>();
		foreach (SpriteRenderer spriteRenderer in componentsInChildren)
		{
			spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
		}
		MapChange.GoMapStatic(UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().TargetPos);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().gameObject.SetActive(value: true);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().LucyStory2BattleAfter();
		yield return new WaitForSeconds(1f);
		MainWindow.SelfDestroy();
	}

	private void AzarPhoenixDialogue()
	{
		PlayData.TSavedata._ReplayType = ReplayType.AzarPhoenixDialogue;
		StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		FieldSystem.instance.ClearMap();
		AddressableLoadManager.Instantiate("Assets/Map/Dialogue_Lucy_3_AzarPhoenixTalk.prefab", AddressableLoadManager.ManageType.Stage).GetComponent<Dialogue_LucyStory3>().MainStory();
		UIManager.inst.CallSkipNotice(3.5f);
		MainWindow.SelfDestroy();
	}

	private void SecondKingClear()
	{
		PlayData.TSavedata._ReplayType = ReplayType.SecondKingClear;
		StartCoroutine(Co_SecondKingClear());
	}

	private IEnumerator Co_SecondKingClear()
	{
		PlayData.TSavedata.StageNum = 5;
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage4);
		yield return UIManager.inst.FadeBlack_Out(2f);
		yield return new WaitForSeconds(1f);
		SpriteRenderer[] componentsInChildren = UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().SetParentMap.GetComponentsInChildren<SpriteRenderer>();
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
		}
		MapChange.GoMapStatic(UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().TargetPos);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().gameObject.SetActive(value: true);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().LucyStory3BattleAfter();
		yield return new WaitForSeconds(3.2f);
		yield return UIManager.inst.FadeBlack_In(2f);
		MainWindow.SelfDestroy();
	}

	private void AzarCrimsonArchive()
	{
		PlayData.TSavedata._ReplayType = ReplayType.AzarCrimsonArchive;
		StartCoroutine(Co_AzarCrimsonArchive());
	}

	private IEnumerator Co_AzarCrimsonArchive()
	{
		PlayData.TSavedata.StageNum = 3;
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage_Crimson_2);
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.FindObjectOfType<Story4Script>().enabled = true;
		UnityEngine.Object.FindObjectOfType<Story4Script>().Story_0.SetActive(value: true);
		UnityEngine.Object.FindObjectOfType<Story4Script>().gameObject.transform.Find("KingsRoom").GetComponent<Dialogue>().DialogueEnd.AddListener(delegate
		{
			FieldSystem.instance.ClearMap();
			FieldSystem.instance.ReturnToReplayUI();
			UIManager.DestroyAllUI();
		});
		MainWindow.SelfDestroy();
	}

	private void EP5_KingDown()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP5_KingDown;
		StartCoroutine(Co_EP5_KingDown());
	}

	private IEnumerator Co_EP5_KingDown()
	{
		PlayData.TSavedata.StageNum = 5;
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage4);
		yield return UIManager.inst.FadeBlack_Out(2f);
		yield return new WaitForSeconds(1f);
		SpriteRenderer[] componentsInChildren = UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().SetParentMap.GetComponentsInChildren<SpriteRenderer>();
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
		}
		MapChange.GoMapStatic(UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().EP5_TargetPos1);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().gameObject.SetActive(value: true);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().LucyStory5BattleAfter();
		yield return new WaitForSeconds(3.2f);
		yield return UIManager.inst.FadeBlack_In(2f);
		MainWindow.SelfDestroy();
	}

	private void EP5_AzarBattleAfter()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP5_AzarBattleAfter;
		StartCoroutine(Co_EP5_AzarBattleAfter());
	}

	private IEnumerator Co_EP5_AzarBattleAfter()
	{
		PlayData.TSavedata.StageNum = 5;
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage4);
		yield return UIManager.inst.FadeBlack_Out(2f);
		yield return new WaitForSeconds(1f);
		SpriteRenderer[] componentsInChildren = UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().GetComponent<MapChange>().SetParentMap.GetComponentsInChildren<SpriteRenderer>();
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		SpriteRenderer[] array = componentsInChildren;
		foreach (SpriteRenderer spriteRenderer in array)
		{
			spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
		}
		MapChange.GoMapStatic(UnityEngine.Object.FindObjectOfType<KingRoomEntrance>().EP5_TargetPos2);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().gameObject.SetActive(value: true);
		UnityEngine.Object.FindObjectOfType<KingRoomScript>().TempDialoguePlay();
		yield return new WaitForSeconds(3.2f);
		yield return UIManager.inst.FadeBlack_In(2f);
		MainWindow.SelfDestroy();
	}

	private void EP5_PhoenixAwakeLucy()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP5_PhoenixAwakeLucy;
		StartCoroutine(Co_EP5_PhoenixAwakeLucy());
	}

	private IEnumerator Co_EP5_PhoenixAwakeLucy()
	{
		UIManager.FieldUIOff();
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(2f));
		yield return new WaitForSeconds(1f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		AddressableLoadManager.Instantiate(UIManager.inst.GameOverUI.GetComponent<LoopScript>().LoopMapObject.GetComponentInChildren<LoopMap>().MainStory5LucyWakeUpObj, AddressableLoadManager.ManageType.Stage);
		MainWindow.SelfDestroy();
	}

	private void EP6_BeforeAzarMeet()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_BeforeAzarMeet;
		StartCoroutine(Co_EP6_BeforeAzarMeet());
	}

	private IEnumerator Co_EP6_BeforeAzarMeet()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.GoMasterSDMap();
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void EP6_AzarBattleBefore()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_AzarBattleBefore;
		StartCoroutine(Co_EP6_AzarBattleBefore());
	}

	private IEnumerator Co_EP6_AzarBattleBefore()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.GoMaster3DMap();
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void EP6_AzarBattleAfter()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_AzarBattleAfter;
		StartCoroutine(Co_EP6_AzarBattleAfter());
	}

	private IEnumerator Co_EP6_AzarBattleAfter()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.GoMaster3DMap(1);
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void EP6_MasterDialogue()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_MasterDialogue;
		StartCoroutine(Co_EP6_MasterDialogue());
	}

	private IEnumerator Co_EP6_MasterDialogue()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(FieldSystem.instance.GoMasterFinal3DMap_1());
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void EP6_LastBattleAfter1()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_LastBattleAfter1;
		StartCoroutine(Co_EP6_LastBattleAfter1());
	}

	private IEnumerator Co_EP6_LastBattleAfter1()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.Player.SetActive(value: false);
		FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter();
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void EP6_LastBattleAfter2()
	{
		PlayData.TSavedata._ReplayType = ReplayType.EP6_LastBattleAfter2;
		StartCoroutine(Co_EP6_LastBattleAfter2());
	}

	private IEnumerator Co_EP6_LastBattleAfter2()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		MainWindow.GetComponent<Animator>().enabled = false;
		MainWindow.GetComponent<CanvasGroup>().alpha = 0f;
		FieldSystem.instance.Player.SetActive(value: false);
		FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter(1);
		yield return new WaitForSeconds(0.5f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainWindow.SelfDestroy();
	}

	private void NormalEnding()
	{
		PlayData.TSavedata._ReplayType = ReplayType.NormalEnding;
		StartCoroutine(Co_NormalEnding());
	}

	private IEnumerator Co_NormalEnding()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter(101);
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeUp.transform);
		MainWindow.SelfDestroy();
	}

	private void TrueEnding_1()
	{
		PlayData.TSavedata._ReplayType = ReplayType.TrueEnding_1;
		FieldSystem.instance.Player.SetActive(value: false);
		FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter(102);
		MainWindow.SelfDestroy();
	}

	private void TrueEnding_2()
	{
		PlayData.TSavedata._ReplayType = ReplayType.TrueEnding_2;
		StartCoroutine(Co_TrueEnding_2());
	}

	private IEnumerator Co_TrueEnding_2()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.GoMasterFinal3DMap_3();
		MainWindow.SelfDestroy();
	}

	private void SwimDLCStory()
	{
		PlayData.TSavedata._ReplayType = ReplayType.SwimDLC;
		UIManager.inst.StartCoroutine(Co_SwimDLCStory());
	}

	private IEnumerator Co_SwimDLCStory()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord, UIManager.inst.FadeUp.transform);
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab", AddressableLoadManager.ManageType.StoryRecord, UIManager.inst.FadeUp.transform).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_1.asset", AddressableLoadManager.ManageType.StoryRecord);
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			if (PlayData.IsSkip)
			{
				UnityEngine.Object.Destroy(StorySound);
				UnityEngine.Object.Destroy(MainDialogue.gameObject);
				StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
				MainDialogue = null;
				MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
				MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_2.asset", AddressableLoadManager.ManageType.StoryRecord);
				MainDialogue.DialogueEnd.RemoveAllListeners();
				MainDialogue.DialogueEnd.AddListener(delegate
				{
					UnityEngine.Object.Destroy(StorySound);
					UnityEngine.Object.Destroy(MainDialogue.gameObject);
					FieldSystem.instance.ClearMap();
					UIManager.DestroyAllUI();
					FieldSystem.instance.ReturnToReplayUI();
				});
				MainDialogue.Activate();
			}
		});
		MainWindow.SelfDestroy();
	}

	private void CasinoDLCStory()
	{
		PlayData.TSavedata._ReplayType = ReplayType.CasinoDLC;
		UIManager.inst.StartCoroutine(Co_CasinoDLCStory());
	}

	private IEnumerator Co_CasinoDLCStory()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord, UIManager.inst.FadeUp.transform);
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.StoryRecord, UIManager.inst.FadeUp.transform).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Main_1.asset", AddressableLoadManager.ManageType.StoryRecord);
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			if (PlayData.IsSkip)
			{
				UnityEngine.Object.Destroy(StorySound);
				UnityEngine.Object.Destroy(MainDialogue.gameObject);
				StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
				MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
				MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Main_2.asset", AddressableLoadManager.ManageType.StoryRecord);
				MainDialogue.DialogueEnd.RemoveAllListeners();
				MainDialogue.DialogueEnd.AddListener(delegate
				{
					if (PlayData.IsSkip)
					{
						UnityEngine.Object.Destroy(StorySound);
						UnityEngine.Object.Destroy(MainDialogue.gameObject);
						StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
						MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
						MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Main_3.asset", AddressableLoadManager.ManageType.StoryRecord);
						MainDialogue.DialogueEnd.RemoveAllListeners();
						MainDialogue.DialogueEnd.AddListener(delegate
						{
							if (PlayData.IsSkip)
							{
								UnityEngine.Object.Destroy(StorySound);
								StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
								MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
								MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_AfterBattle.asset", AddressableLoadManager.ManageType.StoryRecord);
								MainDialogue.DialogueEnd.RemoveAllListeners();
								MainDialogue.DialogueEnd.AddListener(delegate
								{
									if (PlayData.IsSkip)
									{
										UnityEngine.Object.Destroy(StorySound);
										UnityEngine.Object.Destroy(MainDialogue.gameObject);
										StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
										MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
										MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Last.asset", AddressableLoadManager.ManageType.StoryRecord);
										MainDialogue.DialogueEnd.RemoveAllListeners();
										MainDialogue.DialogueEnd.AddListener(delegate
										{
											UnityEngine.Object.Destroy(StorySound);
											UnityEngine.Object.Destroy(MainDialogue.gameObject);
											FieldSystem.instance.ClearMap();
											UIManager.DestroyAllUI();
											FieldSystem.instance.ReturnToReplayUI();
										});
										MainDialogue.Activate();
									}
								});
								MainDialogue.Activate();
							}
						});
						MainDialogue.Activate();
					}
				});
				MainDialogue.Activate();
			}
		});
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice(1f);
		MainWindow.SelfDestroy();
	}

	private void JohanStory()
	{
		PlayData.TSavedata._ReplayType = ReplayType.JohanQuest;
		UIManager.inst.StartCoroutine(Co_JohanStory());
	}

	private IEnumerator Co_JohanStory()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
		PlayData.TSavedata.IsJohanQuest = true;
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_JohanQuest.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			if (PlayData.TSavedata.IsJohanQuest)
			{
				MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_2.asset", AddressableLoadManager.ManageType.StoryRecord);
				MainDialogue.DialogueEnd.RemoveAllListeners();
				MainDialogue.DialogueEnd.AddListener(delegate
				{
					if (PlayData.TSavedata.IsJohanQuest)
					{
						MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_Final.asset", AddressableLoadManager.ManageType.StoryRecord);
						MainDialogue.DialogueEnd.RemoveAllListeners();
						MainDialogue.DialogueEnd.AddListener(delegate
						{
							UnityEngine.Object.Destroy(StorySound);
							UnityEngine.Object.Destroy(MainDialogue.gameObject);
							PlayData.TSavedata.IsJohanQuest = false;
							FieldSystem.instance.ClearMap();
							UIManager.DestroyAllUI();
							FieldSystem.instance.ReturnToReplayUI();
						});
						MainDialogue.Activate();
					}
					else
					{
						UnityEngine.Object.Destroy(StorySound);
						UnityEngine.Object.Destroy(MainDialogue.gameObject);
						PlayData.TSavedata.IsJohanQuest = false;
					}
				});
				MainDialogue.Activate();
			}
			else
			{
				UnityEngine.Object.Destroy(StorySound);
				UnityEngine.Object.Destroy(MainDialogue.gameObject);
				PlayData.TSavedata.IsJohanQuest = false;
			}
		});
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice(1.5f);
		MainWindow.SelfDestroy();
	}

	public void PrefabOver(int index)
	{
		if (ObjectList[index].Lock || (FixIndex != index && FixIndex != -1))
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
		foreach (MainStoryReplayPrefab @object in ObjectList)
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
		foreach (MainStoryReplayPrefab @object in ObjectList)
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
			foreach (MainStoryReplayPrefab @object in ObjectList)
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
		foreach (MainStoryReplayPrefab object2 in ObjectList)
		{
			if (object2.Index != NowSelectIndex && !object2.Lock)
			{
				object2.BG.color = new Color(1f, 1f, 1f, 0f);
				object2.Icon.sprite = Icon_CanOpen;
			}
		}
	}

	private void OpenRecord(MainStoryReplayPrefab NowRecord)
	{
		if (!NowRecord.Lock)
		{
			MainTitle.text = NowRecord.Title.text;
			MainDesc.text = NowRecord.Desc;
			if (NowRecord.MainImage != null)
			{
				MainImage.sprite = NowRecord.MainImage;
			}
			else
			{
				MainImage.sprite = BaseSprite;
			}
			if (SaveManager.NowData.unlockList.NewCheckKey.Contains(NowRecord.ObjectName))
			{
				NowRecord.NewAlarm.SetActive(value: false);
			}
			_NowRecord = NowRecord;
		}
	}

	public void StartBtn()
	{
		IsStart = true;
		PlayData.TSavedata.IsReplay = true;
		UIManager.inst.UIcameraAni.Play("UIDefult");
		FieldSystem.instance.Player.SetActive(value: true);
		UIManager.inst.FadePlayerstop.enabled = false;
		MasterAudio.StopEverything();
		UnityEngine.Object.Destroy(MainWindow.SoundGroup);
		GamepadManager.GetList().Clear();
		GamepadManager.IsLayoutMode = false;
		GamepadManager.LayoutStop = false;
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.Playercontrol.Spinedata.skeletonDataAsset = FieldSystem.instance.LucySpineData;
		FieldSystem.instance.Playercontrol.Spinedata.initialSkinName = "skin_1";
		FieldSystem.instance.Playercontrol.Spinedata.Initialize(overwrite: true);
		_NowRecord.MyEvent();
	}

	private void ChangeScrollMinMax()
	{
		Debug.Log($"PadIndex : {PadIndex}, Min : {MinScroll}, Max : {MaxScroll}");
		if (PadIndex == 0)
		{
			MinScroll = 0;
			MaxScroll = MaxCount;
			PrefabScrollRect.verticalScrollbar.value = 1f;
		}
		else if (PadIndex == ObjectList.Count - 1)
		{
			MaxScroll = ObjectList.Count - 1;
			MinScroll = MaxScroll - MaxCount;
			PrefabScrollRect.verticalScrollbar.value = 0f;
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
			PrefabScrollRect.content.localPosition = new Vector2(0f, y - MainStoryPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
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
			PrefabScrollRect.content.localPosition = new Vector2(0f, y2 + MainStoryPrefabObj.GetComponent<RectTransform>().sizeDelta.y);
		}
	}
}
