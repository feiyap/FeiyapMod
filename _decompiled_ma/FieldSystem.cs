using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using LOS;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FieldSystem : MonoBehaviour
{
	public delegate void BattleAfterDel();

	public delegate void FieldTargetClickDel(AllyWindow Ally);

	public static FieldSystem instance;

	public StageMapChange NowMap;

	public Canvas MainUICanvas;

	public Animator MainUICanvasAni;

	public bool MainUICanvasOff;

	public GameObject Player;

	public GameObject AllyWindowPrefab;

	public GameObject ObjectDialog;

	public GameObject TopWindow;

	public GameObject GetMessage;

	public GameObject FieldMap;

	public MiniMap MiniMap;

	public GameObject TutorialTriggers;

	public Transform MainMiniMap;

	public Image ItemUseBack;

	public GameObject ReturnArkButtonObject;

	public bool TargetSelecting;

	public bool FieldTarget;

	public UseitemBase Usingitem;

	public ItemBase UseingItemObject;

	public PlayerController Playercontrol;

	public Material GrayLucy;

	public GameObject FieldAllyAlign;

	public Animator FieldAllyAlignAni;

	public Vector3 CameraPos;

	public Vector3 CameraAngle;

	public static float CameraSize = 5f;

	private float NowCameraSize;

	private float CF;

	private Vector3 DefaultCamPos;

	private Vector3 DefaultMapViewPos = new Vector3(0f, 2f, 17f);

	private Vector3 DefaultScrollPos = new Vector3(0f, 5f, 5f);

	public List<Camera> FieldCameras = new List<Camera>();

	public Camera BlockCamera;

	public Camera LightCamera;

	public Camera MainCamera;

	private Queue<ItemBase> PassiveMessgeQueue = new Queue<ItemBase>();

	private bool RightClick;

	public bool MapView;

	public bool FirstBattle;

	public bool MapCamUpdateStop;

	public Color FogColor;

	private Transform MainCamTrans;

	private Vector3 DefaultView = new Vector3(-15f, 0f, 0f);

	private Vector3 ScrollView = new Vector3(-50f, 0f, 0f);

	public SmoothMove MainCamSmooth;

	public Animator FrontAni;

	public Animator MainCameraAni;

	public Animator BackButtonAni;

	public List<GameObject> OffOnBattle;

	public List<GameObject> LowSpec;

	public bool CamStop;

	public LucyM LucyM;

	public ScrollFront ScFront;

	public Image EventBackground;

	public Canvas BlockLight;

	public PlayerStop FieldDelayPlayerStop;

	public Queue<IEnumerator> EffectDelays = new Queue<IEnumerator>();

	public bool BossBattle;

	private bool _DelaywaitFlag;

	public GameObject EffectViewOb;

	public FieldScriptOut FieldScript;

	public LOSManager lOSManager;

	public Transform FieldAllyWindowTrans;

	public bool ShareAllyWindow;

	public SkeletonDataAsset LucySpineData;

	public SkeletonDataAsset AzarSpineData;

	public BattleAfterDel BattleAfterDelegate;

	public Transform RandomEventUITrans;

	public AssetReference AzarOpeningMap;

	public AssetReference MasterSDMap;

	public AssetReference MasterSDMap2;

	public AssetReference MasterSDMap3;

	public AssetReference Master3DMap;

	public AssetReference Mainstory5LucyWakeup;

	public AssetReference MonoMap1;

	public PadLayout BuffLayout;

	[HideInInspector]
	public bool BuffLayoutUpdate;

	public GameObject GoalObj;

	public TextMeshProUGUI GoalDesc;

	public Gamepad_HoldKey NextStage_HoldKey;

	[HideInInspector]
	public bool BattleStartFlag;

	public FieldTargetClickDel ClickDelegate;

	public List<AllyWindow> PartyWindow => FieldAllyAlign.transform.GetComponentsInChildren<AllyWindow>().ToList();

	public bool DelayWait
	{
		get
		{
			if (EffectDelays.Count != 0 || _DelaywaitFlag)
			{
				return true;
			}
			return false;
		}
	}

	private bool IsClear
	{
		get
		{
			if (SaveManager.NowData.storydata.MainStoryProgress == 0 && PlayData.TSavedata.StageNum == 4)
			{
				return true;
			}
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.EndisStage4 && PlayData.TSavedata.StageNum == 4)
			{
				return true;
			}
			if (SaveManager.NowData.storydata.MainStoryProgress >= 1 && PlayData.TSavedata.StageNum == 5)
			{
				return true;
			}
			return false;
		}
	}

	public void ShareAllyWindowEquipOn()
	{
		ShareAllyWindow = true;
		UIManager.CharstatClose();
		foreach (AllyWindow item in PartyWindow)
		{
			item.EquipViewBool = true;
			item.EquipUpdateBool = true;
		}
	}

	public void ShareAllyWindowOff()
	{
		ShareAllyWindow = false;
		foreach (AllyWindow item in PartyWindow)
		{
			item.EquipViewBool = false;
		}
	}

	public IEnumerator EffectDelaysCo()
	{
		while (true)
		{
			if (EffectDelays.Count != 0)
			{
				_DelaywaitFlag = true;
				FieldDelayPlayerStop.enabled = true;
				yield return StartCoroutine(EffectDelays.Dequeue());
				_DelaywaitFlag = false;
			}
			else
			{
				if (EffectDelays.Count == 0)
				{
					FieldDelayPlayerStop.enabled = false;
				}
				yield return new WaitForFixedUpdate();
			}
		}
	}

	public static void DelayInput(IEnumerator corutin)
	{
		instance.EffectDelays.Enqueue(corutin);
	}

	private void OnEnable()
	{
	}

	private void Awake()
	{
		instance = this;
		TopWindow.SetActive(value: false);
		DefaultCamPos = CameraPos;
		MainCamTrans = MainCamera.transform;
		MainCamSmooth = MainCamTrans.GetComponent<SmoothMove>();
		StartCoroutine(EffectDelaysCo());
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	public static void GoArk_LucyWakeUp()
	{
		UIManager.inst.StartCoroutine(Co_GoArk_LucyWakeUp());
	}

	public static IEnumerator Co_GoArk_LucyWakeUp()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			MasterAudio.StopEverything();
			SceneManager.LoadScene("Field");
			yield return null;
		}
	}

	public static void GoLucyStartRoom(bool dontfadein = false)
	{
		UIManager.inst.StartCoroutine(GoLucyStartRoomIenum(dontfadein));
	}

	public static IEnumerator GoLucyStartRoomIenum(bool dontfadein)
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			MasterAudio.StopEverything();
			SceneManager.LoadScene("Field");
			if (!dontfadein)
			{
				UIManager.inst.ForceFadeIn();
			}
			yield return null;
		}
	}

	private IEnumerator Start()
	{
		yield return new WaitForFixedUpdate();
		if (FieldCameras == null)
		{
			FieldCameras = Camera.main.GetComponentsInChildren<Camera>().ToList();
		}
		NowCameraSize = CameraSize;
		Playercontrol = Player.GetComponent<PlayerController>();
		bool flag = false;
		if (PlayData.TSavedata.Party.Count == 0)
		{
			flag = true;
		}
		PlayData.init();
		PlayData.TSavedata.StageNum = 0;
		GDEDataManager.Init();
		Goal.Start();
		if (!SaveManager.NowData.IntrolEnd)
		{
			instance.IntroStart();
		}
		else if (PlayData.FieldNoLucyRoomInit && SaveManager.NowData.storydata.MainStoryProgress == 3)
		{
			PlayData.FieldNoLucyRoomInit = false;
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 4)
		{
			StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
			ClearMap();
			AddressableLoadManager.Instantiate("Assets/Map/Dialogue_Lucy_3_AzarPhoenixTalk.prefab", AddressableLoadManager.ManageType.Stage).GetComponent<Dialogue_LucyStory3>().MainStory();
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 2)
		{
			ClearMap();
			LucyStory_1Start();
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 8 && !SaveManager.NowData.storydata.LucyWakeUp)
		{
			ClearMap();
			Mainstory5LucyWakeup.InstantiateAsync().WaitForCompletion();
		}
		else if (!SaveManager.NowData.TutorialEnd && SaveManager.NowData.TryNum >= 1)
		{
			if (flag)
			{
				GoAzarOpningMap();
			}
		}
		else
		{
			StartCoroutine(Load());
		}
	}

	public void GoAzarOpningMap()
	{
		MapChange.GoMapStatic(AzarOpeningMap.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion().GetComponent<StageMapChange>()
			.PlayerArrivePositions[0]);
	}

	public void GoMonoMap1()
	{
		PlayData.TSavedata.NowStageMapKey = "MonoMap1";
		StartCoroutine(Gomonomap1Corutine());
	}

	public IEnumerator Gomonomap1Corutine()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		ClearMap();
		StageSystem.instance.Map = null;
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		MonoMap1.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion().GetComponent<MapChange>()
			.GoMap();
	}

	public void GoMasterSDMap()
	{
		ClearMap();
		PlayData.TSavedata.NowStageMapKey = "MasterMap";
		StageSystem.instance.Map = null;
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		MapChange.GoMapStatic(MasterSDMap.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion().GetComponent<StageMapChange>()
			.PlayerArrivePositions[0]);
	}

	public void GoMasterSDMap2()
	{
		ClearMap();
		PlayData.TSavedata.NowStageMapKey = "MasterMap2";
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		UIManager.FieldUIOn();
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.inst.TimeMoney.gameObject.SetActive(value: false);
		MapChange.GoMapStatic(MasterSDMap2.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion().GetComponent<StageMapChange>()
			.PlayerArrivePositions[0]);
		StartCoroutine(UIManager.inst.FadeSquare_In());
	}

	public void GoMasterSDMap3()
	{
		ClearMap();
		PlayData.TSavedata.NowStageMapKey = "MasterMap3";
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		UIManager.FieldUIOn();
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.inst.TimeMoney.gameObject.SetActive(value: false);
		MapChange.GoMapStatic(MasterSDMap3.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion().GetComponent<StageMapChange>()
			.PlayerArrivePositions[0]);
		StartCoroutine(UIManager.inst.FadeSquare_In());
	}

	public void GoMasterFinal3DMap_1(int StoryNum = 0)
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		GameObject gameObject = AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_StoryOnly.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform);
		MapChange.GoMapStatic(gameObject.GetComponent<StageMapChange>().PlayerArrivePositions[0]);
		if (gameObject.GetComponent<MasterMapFinal_Dialogue>() != null)
		{
			gameObject.GetComponent<MasterMapFinal_Dialogue>().StoryNum = StoryNum;
		}
	}

	public IEnumerator GoMasterFinal3DMap_1()
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		PlayData.TSavedata.NowStageMapKey = "MasterMap_PMFirstSee";
		yield return new WaitForSecondsRealtime(0.4f);
		MapChange.GoMapStatic(AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_StoryOnly.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform).GetComponent<StageMapChange>().PlayerArrivePositions[0]);
	}

	public void GoMasterFinal3DMap_LastBattleAfter(int StoryNum = 0)
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		GameObject gameObject = AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_LastBattleAfter.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform);
		if (gameObject.GetComponent<MasterFinalMap_Dialogue_LastBattleAfter>() != null)
		{
			gameObject.GetComponent<MasterFinalMap_Dialogue_LastBattleAfter>().StoryNum = StoryNum;
		}
		if (StoryNum == 1)
		{
			PlayData.TSavedata.NowStageMapKey = "MasterMap_LastBattleAfter1";
		}
		MapChange.GoMapStatic(gameObject.GetComponent<StageMapChange>().PlayerArrivePositions[0]);
	}

	public void GoMasterFinal3DMap_2()
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		MapChange.GoMapStatic(AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_StoryOnly2.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform).GetComponent<StageMapChange>().PlayerArrivePositions[0]);
	}

	public void GoMasterFinal3DMap_3()
	{
		ClearMap();
		PlayData.TSavedata.NowStageMapKey = "MasterMapEnding";
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		MapChange.GoMapStatic(AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/MasterMapFinal_Dialogue_StoryOnly3.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform).GetComponent<StageMapChange>().PlayerArrivePositions[0]);
	}

	public void GoTrueend_ClockTower()
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		MapChange.GoMapStatic(AddressableLoadManager.Instantiate("Assets/Resources_moved/BTBackGround/TrueEnding/ClockTower_mono_Story.prefab", AddressableLoadManager.ManageType.Stage, instance.FieldMap.transform).GetComponent<StageMapChange>().PlayerArrivePositions[0]);
	}

	public void GoMaster3DMap(int StoryNum = 0)
	{
		ClearMap();
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		GameObject gameObject = Master3DMap.InstantiateAsync(instance.FieldMap.transform).WaitForCompletion();
		MapChange.GoMapStatic(gameObject.GetComponent<StageMapChange>().PlayerArrivePositions[0]);
		if (gameObject.GetComponentInChildren<MasterMap_Dialogue>() != null)
		{
			gameObject.GetComponentInChildren<MasterMap_Dialogue>().StoryNum = StoryNum;
		}
		StartCoroutine(UIManager.inst.FadeSquare_In());
	}

	public void LucyRoomInit()
	{
		ClearMap();
		GetComponent<StageSystem>().enabled = false;
		FogColor = Color.gray;
		GameObject gameObject = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Map_ArkfieldMap).Gameobject_Path, AddressableLoadManager.ManageType.EachStage, default(Vector3), default(Quaternion));
		gameObject.transform.SetParent(FieldMap.transform);
		if (SaveManager.NowData.storydata.MainStoryProgress == 8 && !SaveManager.NowData.storydata.IsStory5Init)
		{
			MapChange.GoMapStatic(gameObject.GetComponent<ArkCode>().RoomTr);
			gameObject.GetComponent<ArkCode>().ArkBGMPlay();
			gameObject.GetComponent<ArkCode>().MainStory5Obj.SetActive(value: true);
			gameObject.GetComponent<ArkCode>().MainStory5_3.Activate();
		}
		else
		{
			Player.transform.position = gameObject.GetComponent<ArkCode>().LucyRoomStartPos.position;
			gameObject.GetComponent<ArkCode>().LucyRoomStart();
		}
		MasterAudio.SetBusVolumeByName("Ambi", 1f);
		MasterAudio.SetBusVolumeByName("SE", 1f);
		MasterAudio.SetBusVolumeByName("BGM", 1f);
		MasterAudio.SetBusVolumeByName("StoryBGM", 1f);
		MasterAudio.SetBusVolumeByName("3DSE", 1f);
		MasterAudio.SetBusVolumeByName("SE2", 1f);
		PartyWindowInit();
	}

	public IEnumerator Load()
	{
		yield return new WaitForSeconds(0.1f);
		if (SaveManager.savemanager.TempSave.QuickRestart)
		{
			SaveManager.savemanager.TempSave.QuickRestart = false;
		}
		else if (SaveManager.savemanager.TempSave != null && SaveManager.savemanager.TempSave.Party.Count != 0 && !SaveManager.savemanager.TempSave.DeletedFile)
		{
			SaveManager.savemanager.OneSaveLoad();
			PlayData.TSavedata.IsLoaded = true;
			LoadOneSaveMap();
			PlayData.TSavedata.IsLoaded = false;
			StartCoroutine(UIManager.inst.FadeBlack_In());
			LucyM.Skin.SkinUpdate();
		}
		else
		{
			LucyRoomInit();
		}
	}

	public static void LoadOneSaveMap()
	{
		PlayData.GameStarted = true;
		if (PlayData.TSavedata.HopeMode)
		{
			PlayData.TSavedata.RandomEvent_ChooseEvents = new List<string>();
		}
		try
		{
			if (PlayData.TSavedata.NowStageMapKey == "MasterMap")
			{
				instance.GoMasterSDMap();
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MasterMap2")
			{
				instance.GoMasterSDMap2();
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MasterMap3")
			{
				instance.GoMasterSDMap3();
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MasterMapEnding")
			{
				instance.GoMasterFinal3DMap_3();
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MasterMap_LastBattleAfter1")
			{
				instance.GoMasterFinal3DMap_LastBattleAfter(1);
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MasterMap_PMFirstSee")
			{
				instance.StartCoroutine(instance.GoMasterFinal3DMap_1());
			}
			else if (PlayData.TSavedata.NowStageMapKey == "ClockTower")
			{
				instance.StartCoroutine(instance.GoClockTower());
			}
			else if (PlayData.TSavedata.NowStageMapKey == "MonoMap1")
			{
				instance.GoMonoMap1();
			}
			else if (PlayData.TSavedata.NowStageMapKey == "Story_Root")
			{
				if (PlayData.TSavedata.StageNum == 3)
				{
					Dochichi.GoFastAchiveSaveLoad();
					StageSystem.instance.enabled = true;
				}
			}
			else if (PlayData.TSavedata.Data_StageMapData.CampSaveData != null || PlayData.GetIsCampKey(PlayData.TSavedata.NowStageMapKey))
			{
				instance.CampfireMap();
			}
			else if (string.IsNullOrEmpty(PlayData.TSavedata.NowStageMapKey))
			{
				instance.StageStart();
			}
			else if (new GDEStageData(PlayData.TSavedata.NowStageMapKey).StoryMap)
			{
				instance.StageStart();
			}
			else
			{
				instance.StageStart(PlayData.TSavedata.NowStageMapKey);
			}
		}
		catch
		{
			instance.StageStart();
		}
	}

	public void MapViewUpdate()
	{
		if (NowMap != null)
		{
			NowMap.UpdateCam(this);
		}
	}

	private void Update()
	{
		if (MainUICanvas.worldCamera == null)
		{
			MainUICanvas.worldCamera = UIManager.inst.UIcamera;
		}
		MainUICanvasAni.SetBool("Off", MainUICanvasOff);
		TutorialUpdate();
		if (!CamStop)
		{
			CameraUpdate();
			if (!MapCamUpdateStop)
			{
				MapViewUpdate();
			}
		}
		FieldAlignDisable.IsUsing = false;
		PlayerStop.IsUsing = false;
		if (PlayerStop.IsUsing)
		{
			PlayerStop.CanstatOpen = false;
		}
		else
		{
			PlayerStop.CanstatOpen = true;
		}
		if (PassiveMessgeQueue.Count != 0 && ItemGetMessage.ShowPassiveMessage == null)
		{
			ItemGetMessage.ShowPassiveMessage = Misc.UIInst(GetMessage);
			ItemGetMessage.ShowPassiveMessage.GetComponent<ItemGetMessage>().Init(PassiveMessgeQueue.Dequeue());
		}
		if (MiniMap.MapMode)
		{
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if ((Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.Escape)) && !TargetSelecting)
				{
					if (FieldTarget)
					{
						TopWindow.SetActive(value: false);
						FieldTarget = false;
					}
					MiniMap.MapMode = false;
				}
			}
			else if ((Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[7]) || Input.GetKeyDown(KeyCode.Escape)) && !TargetSelecting)
			{
				if (FieldTarget)
				{
					TopWindow.SetActive(value: false);
					FieldTarget = false;
				}
				MiniMap.MapMode = false;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY) && !TargetSelecting)
			{
				if (FieldTarget)
				{
					TopWindow.SetActive(value: false);
					FieldTarget = false;
				}
				MiniMap.MapMode = false;
			}
		}
		if (TargetSelecting)
		{
			ItemUseBack.color = new Color(0f, 0f, 0f, 0.5f);
			if (RightClick && (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY)))
			{
				Cancel();
			}
		}
		else
		{
			ItemUseBack.color = new Color(0f, 0f, 0f, 0f);
		}
		if (!UIManager.inst.CharstatUI.activeSelf && GamepadManager.FindWithLayoutType(typeof(BuyWindow)).Count == 0)
		{
			if (BuffLayout != null)
			{
				if (BattleSystem.instance == null)
				{
					if (BuffLayout.Targets.Count > 0)
					{
						bool flag = false;
						foreach (RectTransform target in BuffLayout.Targets)
						{
							if (!target)
							{
								flag = true;
							}
						}
						if (flag)
						{
							GamepadManager.Remove(BuffLayout);
						}
						else if (GamepadManager.GetList().Find((PadLayout a) => a == BuffLayout) == null)
						{
							GamepadManager.Add(BuffLayout);
						}
					}
					else
					{
						GamepadManager.Remove(BuffLayout);
					}
				}
				else
				{
					GamepadManager.Remove(BuffLayout);
				}
			}
			if (BuffLayoutUpdate)
			{
				BuffLayoutUpdate = false;
				List<RectTransform> list = new List<RectTransform>();
				if (PlayData.TSavedata.LucyInfo.Buffs_Field.Count > 0)
				{
					foreach (Buff i in PlayData.TSavedata.LucyInfo.Buffs_Field)
					{
						if (i != null && !(i.BuffIcon == null) && !(i.BuffIcon.GetComponent<RectTransform>() == null) && list.Find((RectTransform a) => a == i.BuffIcon.GetComponent<RectTransform>()) == null)
						{
							list.Add(i.BuffIcon.GetComponent<RectTransform>());
						}
					}
				}
				if (BuffLayout != null)
				{
					foreach (AllyWindow i2 in PartyWindow)
					{
						List<RectTransform> list2 = new List<RectTransform>();
						int j;
						for (j = 0; j < i2.BuffAlign.childCount; j++)
						{
							if (list2.Find((RectTransform a) => a == i2.BuffAlign.GetChild(j).GetComponent<RectTransform>()) == null)
							{
								list2.Add(i2.BuffAlign.GetChild(j).GetComponent<RectTransform>());
							}
						}
						if (list2.Count > 0)
						{
							list.AddRange(list2);
						}
					}
					if (list.Count > 0)
					{
						BuffLayout.Targets = list;
						GamepadManager.RefreshTarget();
					}
				}
			}
		}
		else if (BuffLayout != null)
		{
			GamepadManager.Remove(BuffLayout);
		}
		if (SaveManager.NowData.GameOptions.LowSpecMode)
		{
			if (LowSpec[0].activeInHierarchy)
			{
				foreach (GameObject item in LowSpec)
				{
					item.SetActive(value: false);
				}
				lOSManager.enabled = false;
			}
		}
		else if (!LowSpec[0].activeInHierarchy)
		{
			foreach (GameObject item2 in LowSpec)
			{
				item2.SetActive(value: true);
			}
			lOSManager.enabled = true;
		}
		RightClick = true;
		Goal.Update();
	}

	public void Cancel()
	{
		TopWindow.SetActive(value: false);
		TargetSelecting = false;
		UseingItemObject = null;
		Usingitem = null;
		ClickDelegate = null;
		TargetSelects.Clear();
	}

	private void LateUpdate()
	{
		if (!FieldAlignDisable.IsUsing && PlayData.GameStarted)
		{
			FieldAllyAlignAni.SetBool("On", value: true);
		}
		if (!PlayerStop.IsUsing)
		{
			Playercontrol.enabled = true;
			MainCameraAni.SetBool("Blur", value: false);
		}
		else
		{
			bool flag = false;
			foreach (PlayerStop allPlayerStop in PlayerStop.AllPlayerStops)
			{
				if (allPlayerStop.Blur)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				MainCameraAni.SetBool("Blur", value: true);
			}
			else
			{
				MainCameraAni.SetBool("Blur", value: false);
			}
		}
		ObjectAngle.NowAngle = MainCamera.transform.localRotation;
	}

	public void PartyWindowInit()
	{
		FieldAllyAlign.SetActive(value: true);
		foreach (AllyWindow item in PartyWindow)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			Misc.UIInst(AllyWindowPrefab, FieldAllyAlign.transform).GetComponent<AllyWindow>().init(PlayData.TSavedata.Party[i]);
		}
		if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) != null)
		{
			LucyM.Skin.gameObject.SetActive(value: false);
		}
		else
		{
			LucyM.Skin.gameObject.SetActive(value: true);
		}
		LucyM.LucyChar = null;
		if (BuffLayout == null)
		{
			BuffLayout = new PadLayout();
			BuffLayout.Index = 100;
			BuffLayout.ColumnNum = 100;
			BuffLayout.Size = new Vector2(62f, 62f);
			BuffLayout.LayoutType = typeof(AllyWindow);
			BuffLayout.TargetType = typeof(BuffObject);
		}
		BuffLayoutUpdate = true;
		GamepadManager.RefreshList();
	}

	public void TutorialUpdate()
	{
	}

	public void CameraUpdate()
	{
		Vector3 pos = CamClamp();
		MainCamSmooth.Move(pos);
		MainCamSmooth.Rotate(Quaternion.Euler(CameraAngle));
	}

	public Vector3 CamClamp()
	{
		Vector3 result = Player.transform.position - CameraPos;
		if (NowMap != null)
		{
			float x = Mathf.Clamp(result.x, NowMap.transform.position.x + NowMap.minPosX, NowMap.transform.position.x + NowMap.maxPosX);
			float y = Mathf.Clamp(result.y, NowMap.transform.position.y + NowMap.minPosY, NowMap.transform.position.y + NowMap.maxPosY);
			result = new Vector3(x, y, result.z);
		}
		return result;
	}

	public Rect CameraRect()
	{
		Rect result = default(Rect);
		result.height = CameraPos.z;
		result.width = result.height * MainCamera.aspect;
		result.x = result.width * 0.5f;
		result.y = result.height * 0.5f;
		return result;
	}

	private IEnumerator BattleStartCo(GDEEnemyQueueData QueueData, string MapKey, bool curse = false, string RewardKey = "", string Preset = "", bool NomalBattle = false, bool NoGameOver = false)
	{
		PlayData.BattleQueue = QueueData.Key;
		PlayData.BattlePreset = Preset;
		MasterAudio.PlaySound("BattleStart");
		StageSystem.instance.MainStageTitleAni.Play("PlayNameAni", 0, 1f);
		AsyncOperation Temp = SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive);
		Temp.allowSceneActivation = false;
		PlayData.NomalBattle = NomalBattle;
		GamepadManager.Remove(BuffLayout);
		instance.MiniMap.MapMode = false;
		UIManager.DestroyAllUI();
		if (QueueData.BattleReward.Key != "null")
		{
			PlayData.BattleReward = QueueData.BattleReward.Key;
		}
		else if (RewardKey == "")
		{
			PlayData.BattleReward = GDEItemKeys.Reward_Battle;
		}
		else if (RewardKey == "Noreward")
		{
			PlayData.BattleReward = "";
		}
		else
		{
			PlayData.BattleReward = RewardKey;
		}
		PlayData.BattleMap = MapKey;
		PlayData.BattleCurse = curse;
		PlayData.BattleNoGameover = NoGameOver;
		UIManager.inst.TextDialogue.Pause();
		GetComponent<PlayerStop>().enabled = true;
		MainCamera.GetComponent<Animator>().SetTrigger("Battle");
		yield return new WaitForSeconds(0.3f);
		while (Temp.progress < 0.9f)
		{
			yield return new WaitForSeconds(0.01f);
		}
		BossBattle = false;
		foreach (GDEEnemyData enemy in QueueData.Enemys)
		{
			if (enemy.Boss)
			{
				BossBattle = true;
			}
		}
		if (!(QueueData.Key == GDEItemKeys.EnemyQueue_LBossFirst_Queue))
		{
			if (QueueData.Key == GDEItemKeys.EnemyQueue_TestQueue)
			{
				MasterAudio.FadeBusToVolume("FieldBGM", 0f, 1f);
				MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f);
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("StoryBGM");
				MasterAudio.PlaySound("pheonix_theme");
			}
			else if (QueueData.CustomBGM)
			{
				MasterAudio.FadeBusToVolume("FieldBGM", 0f, 1f);
				MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f);
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("StoryBGM");
			}
			else if (BossBattle)
			{
				MasterAudio.FadeBusToVolume("FieldBGM", 0f, 1f);
				MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f);
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("BGM");
				MasterAudio.StopBus("StoryBGM");
				if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage_Crimson)
				{
					MasterAudio.PlaySound("RW_boss_Intro");
				}
				else if (PlayData.TSavedata.StageNum <= 1)
				{
					if (QueueData.Key == GDEItemKeys.EnemyQueue_Queue_Witch)
					{
						MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
					}
					else
					{
						MasterAudio.PlaySound("CA_Boss01");
					}
				}
				else if (PlayData.TSavedata.StageNum <= 3)
				{
					if (QueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_Joker || QueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_BombClown)
					{
						MasterAudio.PlaySound("06 Show Time (Boss Front)");
					}
					else
					{
						MasterAudio.PlaySound("2st_Boss");
					}
				}
				else if (PlayData.TSavedata.StageNum <= 4)
				{
					MasterAudio.PlaySound("CA_Boss03_Intro");
				}
				else if (PlayData.TSavedata.StageNum == 5 && QueueData.Key == GDEItemKeys.EnemyQueue_Queue_S4_King)
				{
					MasterAudio.PlaySound("CA_Boss_04_Intro");
				}
				if (QueueData.Key == GDEItemKeys.EnemyQueue_LBossFirst_OnlyDefeatQueue)
				{
					MasterAudio.PlaySound("Challenge_Loop");
				}
				if (QueueData.Key == GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1)
				{
					MasterAudio.PlaySound("ProgramMaster_Boss_Theme_Phase1_(Intro)");
				}
			}
			else
			{
				MasterAudio.FadeBusToVolume("FieldBGM", 0f, 1f);
				MasterAudio.FadeBusToVolume("BattleBGM", 1f, 0.5f);
			}
		}
		MasterAudio.FadeBusToVolume("BGM", 1f, 0.5f);
		Temp.allowSceneActivation = true;
		while (!Temp.isDone)
		{
			yield return new WaitForSeconds(0.01f);
		}
		Playercontrol.Emoji.ForceOff();
		foreach (GameObject item in OffOnBattle)
		{
			item.SetActive(value: false);
		}
		if (!PlayData.StoryPart)
		{
			instance.FieldMap.SetActive(value: false);
		}
		MainCamera.GetComponent<Animator>().Play("DefultCamera");
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("Battle"));
		BattleStartFlag = false;
	}

	public void BattleStart(GDEEnemyQueueData QueueData, string MapKey, bool NomalBattle, bool Curse = false, string RewardKey = "", string Preset = "", bool NoGameover = false)
	{
		if (!BattleStartFlag)
		{
			BattleStartFlag = true;
			StartCoroutine(BattleStartCo(QueueData, MapKey, Curse, RewardKey, Preset, NomalBattle, NoGameover));
		}
	}

	public void BattleStart_MapEnemy(string MapKey, bool Curse = false, string RewardKey = "", string Preset = "")
	{
		if (BattleStartFlag)
		{
			return;
		}
		List<GDEEnemyQueueData> list = new List<GDEEnemyQueueData>();
		if (PlayData.TSavedata.StageBattleNum >= StageSystem.instance.StageData.StrongEnemyNum)
		{
			list.AddRange(StageSystem.instance.StageData.EventEnemy);
			if (list.Count == 0)
			{
				list.AddRange(StageSystem.instance.StageData.FieldEnemy);
			}
		}
		else
		{
			list.AddRange(StageSystem.instance.StageData.FieldEnemy);
		}
		string Tempkey = list.Random(RandomClassKey.Enemy).Key;
		for (int i = 0; i < 10; i++)
		{
			Tempkey = list.Random(RandomClassKey.Enemy).Key;
			if (PlayData.TSavedata.EnemyQueueList.Find((string a) => a == Tempkey) == null)
			{
				PlayData.TSavedata.EnemyQueueList.Add(Tempkey);
				break;
			}
		}
		PlayData.TSavedata.StageBattleNum++;
		BattleStartFlag = true;
		StartCoroutine(BattleStartCo(new GDEEnemyQueueData(Tempkey), MapKey, Curse, RewardKey, Preset, NomalBattle: true));
	}

	public IEnumerator BattleEnd(bool NoSaveAfterEnd = false, bool isDefeat = false)
	{
		bool CustomBgm = BattleSystem.instance.MainQueueData.CustomBGM;
		yield return SceneManager.UnloadSceneAsync("Battle");
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("Field"));
		if (isDefeat)
		{
			List<IP_BattleEnd_Defeat> list = new List<IP_BattleEnd_Defeat>();
			if (PlayData.TSavedata.SpRule != null)
			{
				list.Add(PlayData.TSavedata.SpRule as IP_BattleEnd_Defeat);
			}
			foreach (IP_BattleEnd_Defeat item in list)
			{
				if (item != null)
				{
					yield return StartCoroutine(item.Co_BattleEnd_Defeat());
				}
			}
		}
		yield return new WaitForSeconds(0.1f);
		if (StageSystem.instance != null && StageSystem.instance.enabled)
		{
			if (StageSystem.instance.Map.MapObject[(int)StageSystem.instance.PlayerPos.x, (int)StageSystem.instance.PlayerPos.y].MonsterEffect != null)
			{
				StageSystem.instance.MonsterTileDelete(StageSystem.instance.PlayerPos);
			}
			StageSystem.instance.UpdateMove();
		}
		yield return new WaitForSeconds(0.2f);
		foreach (GameObject item2 in OffOnBattle)
		{
			item2.SetActive(value: true);
		}
		instance.FieldMap.SetActive(value: true);
		EventObject[] componentsInChildren = instance.FieldMap.GetComponentsInChildren<EventObject>();
		foreach (EventObject i2 in componentsInChildren)
		{
			i2.gameObject.SetActive(value: false);
			yield return new WaitForSeconds(0.001f);
			i2.gameObject.SetActive(value: true);
		}
		if (SaveManager.NowData.GameOptions.LowSpecMode)
		{
			foreach (GameObject item3 in LowSpec)
			{
				item3.SetActive(value: false);
			}
			lOSManager.enabled = false;
		}
		else
		{
			foreach (GameObject item4 in LowSpec)
			{
				item4.SetActive(value: true);
			}
			lOSManager.enabled = true;
		}
		MasterAudio.FadeBusToVolume("BGM", 0f, 1f);
		if (!CustomBgm)
		{
			FieldBGMOn();
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Shiranui_Queue)
		{
			FieldBGMOn();
		}
		SaveManager.AudioInit();
		if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Shiranui_Queue)
		{
			UnityEngine.Object.FindObjectOfType<MiniBossObject>().BossClear = true;
		}
		FirstBattle = true;
		GetComponent<PlayerStop>().enabled = false;
		BattleSystem.instance = null;
		PartyInventory.InvenM.ItemStatUpdate();
		foreach (ItemBase inventoryItem in PartyInventory.Ins.ActiveInven.InventoryItems)
		{
			if (inventoryItem == null || !(inventoryItem is Item_Active))
			{
				continue;
			}
			Item_Active item_Active = inventoryItem as Item_Active;
			if (item_Active.ChargeMax <= item_Active.ChargeNow)
			{
				continue;
			}
			item_Active.ChargeLeftBattle--;
			PartyInventory.Ins.ActiveInven.ActiveChargeUpdate(item_Active);
			if (item_Active.ChargeLeftBattle <= 0)
			{
				item_Active.ChargeNow++;
				item_Active.ChargeLeftBattle = item_Active.Data.ChargeBattleNum;
				if (!(inventoryItem as Item_Active).Data.Special)
				{
					UIManager.inst.ActiveChargeText.gameObject.SetActive(value: true);
					UIManager.inst.ActiveChargeTextBG.gameObject.SetActive(value: true);
					UIManager.inst.ActiveChargeText.text = (PartyInventory.Ins.ActiveInven.InventoryItems[0] as Item_Active).ChargeNow.ToString();
				}
			}
		}
		UIManager.inst.TextDialogue.Play();
		StartCoroutine(EffectDelaysCo());
		PartyWindowInit();
		if (BattleAfterDelegate != null && BattleAfterDelegate.GetInvocationList().GetLength(0) != 0)
		{
			BattleAfterDelegate();
			BattleAfterDelegate = null;
		}
		List<IP_BattleEndField> list2 = new List<IP_BattleEndField>();
		if (PlayData.TSavedata.SpRule != null)
		{
			list2.Add(PlayData.TSavedata.SpRule as IP_BattleEndField);
		}
		if (PlayData.TSavedata.bMist != null)
		{
			list2.Add(PlayData.TSavedata.bMist);
		}
		foreach (IP_BattleEndField item5 in list2)
		{
			item5?.BattleEndField();
		}
		AddressableLoadManager.UnloadAddressableData(AddressableLoadManager.ManageType.Battle);
		if (!NoSaveAfterEnd)
		{
			SaveManager.savemanager.ProgressOneSave();
		}
		yield return null;
	}

	public static void FieldBGMOn()
	{
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f);
		MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f);
	}

	public static void PartyAdd(GDECharacterData CData, int Levelup = 0)
	{
		Character character = new Character();
		character.Set_AllyData(CData);
		character.Hp = character.get_stat.maxhp;
		PlayData.TSavedata.DonAliveChars.Add(CData.Key);
		PlayData.TSavedata.Party.Add(character);
		if (instance != null)
		{
			instance.PartyWindowInit();
		}
		try
		{
			AddressableLoadManager.AddPartyAssetLoad(CData);
		}
		catch (Exception ex)
		{
			Debug.LogError("An error occurred at AddressableLoadManager.AddPartyAssetLoad: " + ex);
		}
		UIManager.inst.StartCoroutine(PartyAdd_After(character, Levelup));
	}

	private static IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		try
		{
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().Init();
		}
		catch (Exception ex)
		{
			Debug.LogError("An error occurred at PartyAdd_After.Del: " + ex);
		}
		yield return new WaitForFixedUpdate();
	}

	private static IEnumerator PartyAdd_After(Character ch, int Levelup)
	{
		yield return UIManager.inst.StartCoroutine(Del());
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		if (Levelup > 0)
		{
			try
			{
				List<CharFace> charInfos = UIManager.inst.CharstatUI.GetComponent<CharStatV4>().CharInfos;
				int num = -1;
				for (int i = 0; i < charInfos.Count; i++)
				{
					if (charInfos[i].AllyCharacter.Info == ch)
					{
						num = i;
					}
				}
				if (num >= 0)
				{
					for (int j = 0; j < Levelup; j++)
					{
						charInfos[num].Upgrade(free: true);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("An error occurred at PartyAdd_After: " + ex);
			}
			UIManager.inst.StartCoroutine(PartyAdd_AfterCheck(ch, Levelup));
		}
		yield return new WaitForFixedUpdate();
		if (!(PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage_Camp) && !(PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage2_Camp) && !(PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage3_Camp) && !(PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage4_Camp))
		{
			yield break;
		}
		foreach (ItemBase item in PlayData.TSavedata.Passive_Itembase)
		{
			if (item != null && (item as Item_Passive).ItemScript is IP_CampPartySelect iP_CampPartySelect)
			{
				iP_CampPartySelect.CampPartySelect();
			}
		}
	}

	private static IEnumerator PartyAdd_AfterCheck(Character ch, int Levelup)
	{
		if (Levelup <= 0)
		{
			yield break;
		}
		yield return new WaitUntil(() => UIManager.NowActiveUI == null);
		yield return new WaitForSecondsRealtime(2.5f);
		if (ch.LV != Levelup + 1)
		{
			UIManager.CharstatOpen();
		}
		yield return new WaitForSecondsRealtime(0.5f);
		try
		{
			List<CharFace> charInfos = UIManager.inst.CharstatUI.GetComponent<CharStatV4>().CharInfos;
			int num = -1;
			for (int num2 = 0; num2 < charInfos.Count; num2++)
			{
				if (charInfos[num2].AllyCharacter.Info == ch)
				{
					num = num2;
				}
			}
			if (num > 0 && charInfos[num].AllyCharacter.Info.LV < Levelup + 1)
			{
				int num3 = Levelup + 1 - charInfos[num].AllyCharacter.Info.LV;
				for (int num4 = 0; num4 < num3; num4++)
				{
					charInfos[num].Upgrade(free: true);
				}
			}
		}
		catch
		{
		}
	}

	public static void PartyAdd(string key)
	{
		PartyAdd(new GDECharacterData(key));
	}

	public void RandomPartyAdd()
	{
		if (PlayData.TSavedata.Party.Count == 4)
		{
			return;
		}
		string key;
		bool flag;
		do
		{
			key = GDEDataManager.GetRandom<GDECharacterData>().Key;
			flag = true;
			foreach (string donAliveChar in PlayData.TSavedata.DonAliveChars)
			{
				if (donAliveChar == key)
				{
					flag = false;
				}
			}
		}
		while (!flag);
		PartyAdd(key);
	}

	public void ItemAdd(string key)
	{
		PartyInventory.InvenM.AddNewItem(key);
	}

	public void UseItem(UseitemBase _UseingItem)
	{
		Usingitem = _UseingItem;
		TargetSelecting = true;
		TopWindow.SetActive(value: true);
		if (_UseingItem.MyItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace || _UseingItem.MyItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || _UseingItem.MyItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || _UseingItem.MyItem.itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
		{
			TargetSelects.FieldTarget(PartyWindow[0]);
		}
		else
		{
			foreach (AllyWindow item in PartyWindow)
			{
				if (!item.Info.Incapacitated)
				{
					TargetSelects.FieldTarget(item);
					break;
				}
			}
		}
		RightClick = false;
		if (UIManager.inst.CharstatUI.activeInHierarchy)
		{
			UIManager.CharstatClose();
		}
	}

	public void UseItemfieldTarget(UseitemBase _UseingItem)
	{
		Usingitem = _UseingItem;
		FieldTarget = true;
		MiniMap.MapMode = true;
		TopWindow.SetActive(value: true);
		MiniMap.RaycastMini();
		RightClick = false;
	}

	public void Target(AllyWindow Ally)
	{
		if (Usingitem != null && Usingitem.CantTarget(Ally.Info))
		{
			EffectView.SimpleTextout(Ally.transform, ScriptLocalization.System_Item.CantTarget);
			return;
		}
		TopWindow.SetActive(value: false);
		TargetSelecting = false;
		if (Usingitem != null && UseingItemObject != null)
		{
			if (Usingitem.Use(Ally.Info))
			{
				UseingItemObject.MyManager.UseItem(UseingItemObject);
				if (UseingItemObject is Item_Consume || UseingItemObject is Item_Potions)
				{
					PlayData.TSavedata.UseItemKeys.Add(UseingItemObject.itemkey);
				}
			}
			UseingItemObject = null;
			Usingitem = null;
		}
		if (ClickDelegate != null)
		{
			ClickDelegate(Ally);
			ClickDelegate = null;
		}
		TargetSelects.Clear();
	}

	public void Target(Vector2 Pos)
	{
		Usingitem.Use(Pos);
		TopWindow.SetActive(value: false);
		FieldTarget = false;
		UseingItemObject.MyManager.UseItem(UseingItemObject);
		UseingItemObject = null;
		Usingitem = null;
		TargetSelects.Clear();
	}

	public void ItemMessage(ItemBase Item)
	{
		PassiveMessgeQueue.Enqueue(Item);
	}

	public void RogurLikeGameStart()
	{
		PartyWindowInit();
		if (!PlayData.GameStarted)
		{
			AddressableLoadManager.UnloadAllAddressableData();
		}
		PlayData.GameStarted = true;
		LucyM.gameObject.SetActive(value: true);
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.inst.TimeMoney.gameObject.SetActive(value: false);
		FieldAllyAlign.SetActive(value: true);
	}

	public void StageStart(string StageKey = "")
	{
		MasterAudio.StopEverything();
		SaveManager.savemanager.ProgressOneSave();
		ClearMap();
		GetComponent<StageSystem>().enabled = true;
		RogurLikeGameStart();
		MainMiniMap.gameObject.SetActive(value: true);
		MiniMap.gameObject.SetActive(value: true);
		double num = (double)GC.GetTotalMemory(forceFullCollection: false) / 1048576.0;
		Debug.Log("BeforeMemory: " + num + " MB");
		if (StageKey.IsEmpty())
		{
			switch (PlayData.TSavedata.StageNum)
			{
			case 0:
				StageKey = GDEItemKeys.Stage_Stage1_1;
				break;
			case 1:
				StageKey = GDEItemKeys.Stage_Stage1_2;
				break;
			case 2:
				StageKey = GDEItemKeys.Stage_Stage2_1;
				break;
			case 3:
				StageKey = GDEItemKeys.Stage_Stage2_2;
				break;
			case 4:
				StageKey = GDEItemKeys.Stage_Stage3;
				break;
			case 5:
				StageKey = GDEItemKeys.Stage_Stage4;
				break;
			}
		}
		StageSystem.instance.StageInit(StageKey);
		double num2 = (double)GC.GetTotalMemory(forceFullCollection: false) / 1048576.0;
		Debug.Log("AfterMemory: " + num2 + " MB");
		PartyInventory.Ins.PadLayoutSetting();
		if (PlayData.TSavedata.StageNum == 0 && !PlayData.TSavedata.GameStarted)
		{
			if (!PlayData.TSavedata.IsLoaded)
			{
				if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless3))
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace4));
				}
				else if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless2))
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace3));
				}
				else if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless1))
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace2));
				}
				else
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Active_LucysNecklace));
				}
				if (SaveManager.NowData.GameOptions.Difficulty == 2)
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 1));
				}
				else
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 2));
				}
				PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
				if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.PlusItem.Count > 0)
				{
					foreach (string item2 in PlayData.TSavedata.SpRule.RuleChange.PlusItem)
					{
						PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(item2));
					}
				}
				if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.DeleteStartItem.Count > 0)
				{
					for (int i = 0; i < PartyInventory.InvenM.InventoryItems.Count; i++)
					{
						for (int j = 0; j < PlayData.TSavedata.SpRule.RuleChange.DeleteStartItem.Count; j++)
						{
							if (PartyInventory.InvenM.InventoryItems[i] != null && PartyInventory.InvenM.InventoryItems[i].itemkey == PlayData.TSavedata.SpRule.RuleChange.DeleteStartItem[j])
							{
								PartyInventory.InvenM.DelItem(PartyInventory.InvenM.InventoryItems[i], PartyInventory.InvenM.InventoryItems[i].StackCount);
							}
						}
					}
				}
				if (PlayData.TSavedata.SpRule != null && !string.IsNullOrEmpty(PlayData.TSavedata.SpRule.Key) && PlayData.TSavedata.SpRule.Key != GDEItemKeys.SpecialRule_Story_AzarSolo)
				{
					if (PlayData.TSavedata.SpRule.RuleChange.PlusSoul != 0)
					{
						PlayData.TSavedata._Soul += PlayData.TSavedata.SpRule.RuleChange.PlusSoul;
					}
					if (PlayData.TSavedata.SpRule.RuleChange.PlusGold != 0)
					{
						PlayData.TSavedata._Gold += PlayData.TSavedata.SpRule.RuleChange.PlusGold;
					}
					PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
				}
				if (SaveManager.NowData.LianTutorialBook && !SaveManager.IsUnlock(GDEItemKeys.Character_Lian, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_LianUnlock)));
					PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_LianUnlock)));
				}
				if (!string.IsNullOrEmpty(SaveManager.NowData.SaveedKey))
				{
					ItemBase item = ItemBase.GetItem(SaveManager.NowData.SaveedKey);
					if (item != null)
					{
						PartyInventory.InvenM.AddNewItem(item);
					}
					if (item.GetisEquip)
					{
						if (SaveManager.NowData.SaveedKey == GDEItemKeys.Item_Equip_FoxOrb_0)
						{
							PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_FoxOrb);
						}
						if (SaveManager.NowData.SaveedKey == GDEItemKeys.Item_Equip_SweetPotato_1 || SaveManager.NowData.SaveedKey == GDEItemKeys.Item_Equip_SweetPotato_0)
						{
							PlayData.TSavedata.EquipList_Unique.Add(GDEItemKeys.Item_Equip_SweetPotato);
						}
						if (item.ItemClassNum == 3)
						{
							PlayData.TSavedata.EquipList_Unique.Add(SaveManager.NowData.SaveedKey);
						}
						if (item.ItemClassNum == 4)
						{
							PlayData.TSavedata.EquipList_Legendary.Add(SaveManager.NowData.SaveedKey);
						}
					}
					else if (item is Item_Passive)
					{
						PlayData.TSavedata.PassiveList.Add(SaveManager.NowData.SaveedKey);
					}
					SaveManager.NowData.SaveedKey = "";
					SaveManager.savemanager.Save();
				}
				List<string> list = new List<string>();
				list.Add(GDEItemKeys.Item_Equip_King_Sword);
				list.Add(GDEItemKeys.Item_Equip_King_Armor);
				list.Add(GDEItemKeys.Item_Equip_King_Cape);
				PlayData.TSavedata.EquipList_Legendary.AddRange(list.Random(RandomClassKey.Equip5, 2));
				PlayData.TSavedata.GameStarted = true;
			}
			else
			{
				PlayData.TSavedata.IsLoaded = false;
			}
			PartyWindowInit();
		}
		FogColor = Color.black;
		List<IP_StageStart> list2 = new List<IP_StageStart>();
		foreach (Item_Passive item3 in PlayData.Passive)
		{
			if (item3.ItemScript.OnePassive)
			{
				list2.Add(item3.ItemScript as IP_StageStart);
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			list2.Add(PlayData.TSavedata.SpRule as IP_StageStart);
		}
		foreach (IP_StageStart item4 in list2)
		{
			item4?.StageStart();
		}
		Debug.Log(string.Format("FieldSystem StageStart completed, stage key: {0}[{1}], now date: {2}", PlayData.TSavedata.NowStageMapKey, PlayData.TSavedata.StageNum, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
		SaveManager.savemanager.Save();
		StartCoroutine(UIManager.inst.FadeSquare_In());
	}

	public void FastCam()
	{
		instance.CameraUpdate();
		instance.MapViewUpdate();
		instance.MainCamera.transform.position = instance.CamClamp();
		instance.MainCamSmooth.SavePos = instance.CamClamp();
	}

	public void TutorialStart()
	{
		ClearMap();
		GetComponent<StageSystem>().enabled = true;
		FogColor = Color.black;
		PlayData.TSavedata.Party.Clear();
		UnityEngine.Object.Instantiate(TutorialTriggers, base.transform).transform.localPosition = Vector3.zero;
	}

	public void IntroStart()
	{
		ClearMap();
		GetComponent<StageSystem>().enabled = true;
		FogColor = Color.black;
		PlayData.TSavedata.Party.Clear();
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage_Intro_0);
		instance.FieldAllyAlign.SetActive(value: false);
	}

	public void LucyStory_1Start()
	{
		ClearMap();
		GetComponent<StageSystem>().enabled = true;
		FogColor = Color.black;
		PlayData.TSavedata.Party.Clear();
		StageSystem.instance.StageInit(GDEItemKeys.Stage_Stage_LucyStory1);
		AddressableLoadManager.Instantiate("Assets/Map/IntroPrefab/Story_LucyStory_1_0.prefab", AddressableLoadManager.ManageType.Stage, default(Vector3), default(Quaternion), instance.FieldMap.transform);
	}

	public void ReturnARkStoryTest()
	{
		PlayData.StoryPart = true;
		SaveManager.NowData.Try1Ark = false;
		DelayInput(_ReturnArkStory1());
	}

	public void ReturnArkButton()
	{
		Debug.Log(string.Format("Start ReturnArk, stage key: {0}[{1}], now date: {2}", PlayData.TSavedata.NowStageMapKey, PlayData.TSavedata.StageNum, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
		StageSystem.instance.CanNextStage = false;
		BackButtonAni.SetBool("On", value: false);
		if (PlayData.StoryPart)
		{
			DelayInput(_ReturnArkStory1());
		}
		else
		{
			DelayInput(_ReturnArkbutton(clear: false));
		}
	}

	public IEnumerator _ReturnArkStory1()
	{
		instance.MiniMap.MapMode = false;
		instance.TopWindow.SetActive(value: false);
		yield return new WaitForSeconds(0.1f);
		yield return new WaitForSeconds(0.4f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(1f);
		instance.Playercontrol.StopRun = false;
		PlayData.TSavedata.Party.Clear();
		SaveManager.NowData.TutorialEnd = true;
		SaveManager.NowData.Try1Ark = true;
		if (StageSystem.instance.minimap.MapMode)
		{
			StageSystem.instance.minimap.MapMode = false;
		}
		PlayData.TSavedata.StageNum = 0;
		ClearMap();
		GameObject Tempm = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Map_ArkfieldMap).Gameobject_Path, AddressableLoadManager.ManageType.EachStage, default(Vector3), default(Quaternion));
		GetComponent<StageSystem>().enabled = false;
		NowMap = Tempm.GetComponent<ArkCode>().MainArk.GetComponent<StageMapChange>();
		NowMap.UpdateCam(instance);
		PlayData.GameStarted = false;
		FogColor = Color.gray;
		PartyWindowInit();
		MasterAudio.StopBus("Ambi");
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
		MasterAudio.StopBus("BGM");
		MasterAudio.StopBus("BGM");
		yield return new WaitForSeconds(1f);
		Tempm.GetComponent<ArkCode>().Story_7.SetActive(value: true);
		Tempm.GetComponent<ArkCode>().TalkMarkList.ForEach(delegate(GameObject v)
		{
			v.SetActive(value: false);
		});
		Tempm.GetComponent<ArkCode>().LucyRoom.SetActive(value: false);
		Tempm.GetComponent<ArkCode>().MainArk.SetActive(value: true);
		MasterAudio.PlaySound("Ark_intro");
	}

	public IEnumerator GoClockTower()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			ClearMap();
			MasterAudio.StopEverything();
			GetComponent<StageSystem>().enabled = false;
			Resources.UnloadUnusedAssets();
			GC.Collect();
			yield return new WaitForSeconds(2f);
			MapChange.GoMapStatic(AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Map_ClockTower).Gameobject_Path, AddressableLoadManager.ManageType.Stage, default(Vector3), default(Quaternion)).GetComponent<ClockTowerMap>().MainTr);
			PlayData.TSavedata.TimeTick += PlayData.RunPlayTime.ElapsedTicks;
			yield return new WaitForSeconds(2f);
		}
	}

	public IEnumerator _ReturnArkbutton(bool clear)
	{
		if (PlayData.TSavedata.NowStageMapKey == "Stage_Crimson_2" || (instance.NowMap != null && instance.NowMap.MapName == "Story_Root"))
		{
			if (SaveManager.NowData.storydata.GetStory8orBook)
			{
				if (PlayData.TSavedata.GoRedWild)
				{
					yield return new WaitForSeconds(0.1f);
					yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
					NextStage();
					yield return StartCoroutine(UIManager.inst.FadeBlack_In());
				}
				else
				{
					instance.StartCoroutine(Camp._MasterMemory(PlayData.TSavedata.StageNum));
				}
			}
			else if (PlayData.TSavedata.GoRedWild)
			{
				yield return new WaitForSeconds(0.1f);
				yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
				NextStage();
				yield return StartCoroutine(UIManager.inst.FadeBlack_In());
			}
			else
			{
				DelayInput(Camp._NextMap());
				Playercontrol.StopRun = false;
			}
		}
		else if (IsClear || clear)
		{
			UnityEngine.Object.Instantiate(StageSystem.instance.TeleportEffect).transform.position = instance.Player.transform.position;
			yield return new WaitForSeconds(0.1f);
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
			yield return StartCoroutine(GoClockTower());
		}
		else
		{
			yield return new WaitForSeconds(0.1f);
			yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
			NextStage();
			yield return StartCoroutine(UIManager.inst.FadeBlack_In());
		}
	}

	public void CampfireMap()
	{
		if (StageSystem.instance.minimap.MapMode)
		{
			StageSystem.instance.minimap.MapMode = false;
		}
		ClearMap();
		GetComponent<StageSystem>().enabled = false;
		FogColor = Color.gray;
		GameObject gameObject = null;
		if (PlayData.TSavedata.StageNum >= 2)
		{
			SaveManager.NowData.FountainOblivion = true;
		}
		if (PlayData.TSavedata.StageNum == 1)
		{
			SaveManager.NowData.VendingRefill = true;
		}
		if (PlayData.TSavedata.StageNum == 1 || PlayData.TSavedata.StageNum == 2)
		{
			StageStart(GDEItemKeys.Stage_Stage_Camp);
			gameObject = AddressableLoadManager.Instantiate(new GDEFieldObjectData(GDEItemKeys.FieldObject_Campfire).Object_Path, AddressableLoadManager.ManageType.Stage, StageSystem.instance.StageMapObject.transform);
		}
		if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 4)
		{
			PlayData.TSavedata.GetRecord = false;
		}
		if (PlayData.TSavedata.StageNum == 3 || PlayData.TSavedata.StageNum == 4)
		{
			StageStart(GDEItemKeys.Stage_Stage2_Camp);
			gameObject = AddressableLoadManager.Instantiate(new GDEFieldObjectData(GDEItemKeys.FieldObject_Campfire).Object2_Path, AddressableLoadManager.ManageType.Stage, StageSystem.instance.StageMapObject.transform);
			if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart && PlayData.TSavedata.StageNum == 3)
			{
				StartCoroutine(Co_DelayPartySelect());
			}
		}
		if (PlayData.TSavedata.StageNum == 5)
		{
			StageStart(GDEItemKeys.Stage_Stage3_Camp);
			gameObject = AddressableLoadManager.Instantiate(new GDEFieldObjectData(GDEItemKeys.FieldObject_Campfire).Object3_Path, AddressableLoadManager.ManageType.Stage, StageSystem.instance.StageMapObject.transform);
			List<string> dataKeys = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Passive, out dataKeys);
			foreach (string p in dataKeys)
			{
				if (PlayData.TSavedata.PassiveList.Find((string a) => a == p) == null)
				{
					GDEItem_PassiveData gDEItem_PassiveData = new GDEItem_PassiveData(p);
					if ((!gDEItem_PassiveData.Lock || SaveManager.IsUnlock(p)) && !gDEItem_PassiveData.NoDrop && gDEItem_PassiveData.LastAreaNoDrop)
					{
						PlayData.TSavedata.PassiveList.Add(gDEItem_PassiveData.Key);
					}
				}
			}
		}
		if (PlayData.TSavedata.StageNum == 6)
		{
			StageStart(GDEItemKeys.Stage_Stage4_Camp);
			gameObject = AddressableLoadManager.Instantiate(new GDEFieldObjectData(GDEItemKeys.FieldObject_Campfire).Object4_Path, AddressableLoadManager.ManageType.Stage, StageSystem.instance.StageMapObject.transform);
		}
		if (gameObject.GetComponent<Camp>() != null)
		{
			Camp component = gameObject.GetComponent<Camp>();
			component.Init();
			StageSystem.instance.Map.MainCamp = component;
			if (PlayData.TSavedata.IsLoaded && PlayData.TSavedata.Data_StageMapData.CampSaveData != null)
			{
				PlayData.TSavedata.Data_StageMapData.CampSaveData.Load();
				StageSystem.instance.Map.MainCamp.Save = PlayData.TSavedata.Data_StageMapData.CampSaveData;
			}
		}
		NowMap.minPosX = 10f;
		NowMap.maxPosX = 20f;
		NowMap.minPosY = 4.5f;
		NowMap.maxPosY = 25.4f;
		gameObject.transform.localPosition = new Vector3(17f, 11.5f);
		PartyWindowInit();
		instance.MainMiniMap.gameObject.SetActive(value: false);
		SaveManager.savemanager.Save();
		MasterAudio.StopBus("Ambi");
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
	}

	private IEnumerator Co_DelayPartySelect()
	{
		if (PlayData.TSavedata.Party.Count <= 0)
		{
			yield return new WaitForSeconds(3.5f);
			GameObject g = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PartyAddUIV2, AddressableLoadManager.ManageType.Stage);
			g.GetComponent<CharSelectMainUIV2>().Init(4);
			yield return new WaitUntil(() => g == null);
			PartyWindowInit();
			(PlayData.TSavedata.SpRule as SR_QuickStart).SkillSelect(null);
		}
	}

	public void NextStage()
	{
		if (StageSystem.instance.Map.StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
		{
			StageStart(GDEItemKeys.Stage_Stage_Crimson_2);
			return;
		}
		PlayData.TSavedata.HopeModeBossCradit = false;
		PlayData.TSavedata.StageBattleNum = 0;
		PlayData.TSavedata.StageArkPartOn = false;
		ClearMap();
		PlayData.ArkUnlockUpdate();
		Player.transform.position = default(Vector3);
		PlayData.TSavedata.LucyInfo.Buffs_Field.Clear();
		if (PlayData.TSavedata.CampAnvilPlus)
		{
			PlayData.TSavedata.AnvilCount = 5;
		}
		else
		{
			PlayData.TSavedata.AnvilCount = 2;
		}
		PlayData.TSavedata.ReRollCount = 1;
		PlayData.TSavedata.BossClear = false;
		PlayData.TSavedata.RandomEvent_ChooseEvents.Clear();
		ChildClear.Clear(LucyM.Align.transform);
		PlayData.TSavedata.FieldBuffs.Clear();
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.Buffs_Field.Clear();
		}
		PlayData.TSavedata.StageNum++;
		CampfireMap();
		RandomManager.NextStage();
	}

	public void DemoNextStage()
	{
		foreach (ItemBase item in PlayData.TSavedata.Inventory)
		{
			if (item is Item_Active)
			{
				Item_Active item_Active = item as Item_Active;
				if (item_Active.IsCharge)
				{
					item_Active.ChargeNow = item_Active.ChargeMax;
				}
			}
		}
		PlayData.TSavedata.StageNum++;
		StageStart();
	}

	public void ClearMap()
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < FieldMap.transform.childCount; i++)
		{
			if (!(FieldMap.transform.GetChild(i).GetComponent<StageMapChange>() != null) || !FieldMap.transform.GetChild(i).GetComponent<StageMapChange>().Test)
			{
				list.Add(FieldMap.transform.GetChild(i));
			}
		}
		foreach (Transform item in list)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}

	public void FieldMapDisable()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("FieldMap");
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}

	public void CamChange(bool Mode, bool front = false)
	{
		if (!Mode)
		{
			CameraPos = DefaultCamPos;
			CameraAngle = new Vector3(-15f, 0f, 0f);
			if (FrontAni.isActiveAndEnabled)
			{
				FrontAni.SetBool("On", value: false);
			}
		}
		else
		{
			CameraPos = DefaultScrollPos;
			CameraAngle = ScrollView;
			if (Mode != MapCamUpdateStop && front)
			{
				if (FrontAni.isActiveAndEnabled)
				{
					FrontAni.SetBool("On", value: true);
				}
				ScFront.OnEnable();
			}
		}
		MapCamUpdateStop = Mode;
	}

	public void ReturnToReplayUI()
	{
		StartCoroutine(Co_ReturnToReplayUI());
	}

	private IEnumerator Co_ReturnToReplayUI()
	{
		PlayData.IsSkip = false;
		MasterAudio.StopEverything();
		GetComponent<StageSystem>().enabled = false;
		instance.MainCamera.clearFlags = CameraClearFlags.Color;
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.33f));
		yield return new WaitForSecondsRealtime(1f);
		Addressables.LoadAssetAsync<GameObject>("Assets/UI/StoryReplayV2/StoryReplayUIInit.prefab").WaitForCompletion().GetComponent<RecordInitUI>()
			.InstantiateInsp();
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		UIManager.inst.UIcameraAni.Rebind();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		CamStop = false;
		MainCamSmooth.Stop();
		MainCamSmooth.smoothtime = 0.2f;
		MainCamSmooth.CamSmooth = 3f;
	}
}
