using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using PItem;
using TMPro;
using TileTypes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StageSystem : MonoBehaviour
{
	public GameObject GroundTile;

	public static StageSystem instance;

	private Vector2 TileSize = new Vector2(8f, 3f);

	private Vector2 IsoTileSize = new Vector2(2f, 1f);

	public HexMap Map;

	public IsoMap Map_Iso;

	public GameObject HexTilePrefab;

	public GameObject IsoTilePrefab;

	public GameObject TileDecoPrefab;

	public GameObject BlockObjectPrefab;

	public GameObject TeleportEffect;

	public GameObject StageEffect;

	public GameObject BeforeDust;

	public GameObject StageStartTeleportEffect;

	public Material DecoWhite;

	public Material SpriteDefaultMat;

	private int PlayerSight = 4;

	public Vector2 PlayerPos;

	public List<GDEEnemyQueueData> EnemyQueue = new List<GDEEnemyQueueData>();

	private bool peacemode;

	public GDEStageData StageData;

	private AStar SightAstar = new AStar();

	public bool CanNextStage;

	public int MovingTileNum;

	public MiniMap minimap;

	public TextMeshProUGUI ArkReturnText;

	public PlayerStop playerstop;

	public GameObject DemoNextStage;

	public Material spritemat;

	public GameObject ManaLow;

	public GameObject DrawLow;

	public GameObject LevelLow;

	public GameObject InfoKey;

	private bool ClearMap_B;

	public GameObject StageMapObject;

	public MapTile BossTile;

	public Image MainStageTitleImage;

	public Image MainStageTitleImage2;

	public TextMeshProUGUI MainStageTitleText;

	public Animator MainStageTitleAni;

	public Sprite Stage_1_Image;

	public Sprite Stage_2_Image;

	public Sprite Stage_3_Image;

	public Sprite Stage_4_Image;

	public Sprite Stage_Crimson_Image;

	public bool DemoEndB;

	public RuntimeAnimatorController BlockTileAnimation;

	public AssetReference RandomEventMainObject_S1;

	public AssetReference RandomEventMainObject_S2;

	public AssetReference RandomEventMainObject_S3;

	public GameObject RandomEventChangedMainObject;

	public static Vector3 StageNomalPos = new Vector3(0f, 2f, 0f);

	public static Vector3 StageNomalAngle = new Vector3(-15f, 0f, 0f);

	public GameObject Player => FieldSystem.instance.Player;

	public bool ClearMap
	{
		get
		{
			if (CanNextStage)
			{
				if (Map != null)
				{
					Map.DoorOpen = true;
				}
				return true;
			}
			return false;
		}
	}

	public IEnumerator DemoStart(GameObject TutorialObject)
	{
		yield return new WaitForFixedUpdate();
		PlayData.StoryPart = true;
		PlayData.TSavedata.Party.Clear();
		GameObject Temp4 = UnityEngine.Object.Instantiate(TutorialObject, instance.StageMapObject.transform);
		Temp4.transform.localPosition = Vector3.zero;
		FieldSystem.instance.Playercontrol.StopRun = true;
		FieldSystem.instance.Playercontrol.SpeedPer = 75;
		UIManager.inst.LetterBoxOn = true;
		FieldSystem.instance.Playercontrol.Light.LightOn = false;
		FieldSystem.instance.NowMap.PlayerLightOn = false;
		PartyInventory.Ins.gameObject.SetActive(value: false);
		FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		FieldSystem.instance.Playercontrol.Light.LightColor = new Color(1f, 1f, 1f, 0.5f);
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "die";
		FieldSystem.instance.Playercontrol.DonUpdate = true;
		FieldSystem.instance.MainCamera.transform.position = new Vector3(Player.transform.localPosition.x, Player.transform.localPosition.y - 3.5f, -7f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 1.2f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 1f;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.MapCamUpdateStop = true;
		FieldSystem.instance.CamStop = true;
		yield return new WaitForSecondsRealtime(3f);
		FieldSystem.instance.Playercontrol.RoguelikePartSpine();
		FieldSystem.instance.Playercontrol.Spinedata.separatorSlots[0].A = 0f;
		FieldSystem.instance.Playercontrol.Spinedata.separatorSlots[1].A = 0f;
		FieldSystem.instance.MainCamSmooth.Move(new Vector3(Player.transform.localPosition.x, Player.transform.localPosition.y - 3.5f, -6f));
		FieldSystem.instance.MainCamSmooth.Rotate(new Quaternion(-0.3f, 0f, 0f, 0.99f));
		do
		{
			yield return new WaitForSecondsRealtime(0.5f);
		}
		while (LoopScript.NowOn);
		StartCoroutine(UIManager.inst.FadeBlack_In());
		GetComponent<PlayerStop>().Blur = true;
		yield return new WaitForSeconds(3f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		FieldSystem.instance.MainCamSmooth.CamSmooth = 3f;
		yield return null;
		GetComponent<PlayerStop>().enabled = false;
		GetComponent<PlayerStop>().Blur = false;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = false;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "get up";
		yield return new WaitForSeconds(3.66f);
		FieldSystem.instance.Playercontrol.Spinedata.loop = true;
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		FieldSystem.instance.Playercontrol.Light.Radius = 10f;
		yield return new WaitForSeconds(0.3f);
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "headache standing";
		FieldSystem.instance.Playercontrol.Emoji.On(TutorialObject.GetComponent<TutorialEventsCode>().Emoji_Twist);
		yield return new WaitForSeconds(1.5f);
		FieldSystem.instance.Playercontrol.Emoji.Off();
		FieldSystem.instance.Playercontrol.Spinedata.AnimationName = "standing";
		MasterAudio.PlaySound("Ambi_Garden");
		MasterAudio.FadeBusToVolume("Ambi", 1f, 1f);
		UIManager.inst.LetterBoxOn = false;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.MapCamUpdateStop = false;
		FieldSystem.instance.CamStop = false;
		PlayData.TSavedata.StageNum = 0;
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.Playercontrol.DonUpdate = false;
		UIManager.InstantiateActive(Temp4.GetComponent<TutorialEventsCode>().StoryHelp);
		PlayData.GameStarted = true;
		yield return null;
	}

	public static List<GDEEnemyQueueData> BossKeyReturn()
	{
		List<GDEEnemyQueueData> list = new List<GDEEnemyQueueData>();
		foreach (GDEEnemyQueueData i in instance.StageData.Bosses)
		{
			if ((PlayData.TSavedata.SpRule == null || PlayData.TSavedata.SpRule.RuleChange.BanBoss.Find((string a) => a == i.Key) == null) && PlayData.TSavedata.NowBossQueueKeys.Find((string a) => a == i.Key) == null)
			{
				if (!i.Lock)
				{
					list.Add(i);
				}
				else if (i.Lock && SaveManager.IsUnlock(i.Key, SaveManager.NowData.unlockList.UnlockBoss))
				{
					list.Add(i);
				}
			}
		}
		if (list.Count == 0)
		{
			if (PlayData.TSavedata.SpRule != null)
			{
				foreach (GDEEnemyQueueData i2 in instance.StageData.Bosses)
				{
					if (PlayData.TSavedata.SpRule == null || PlayData.TSavedata.SpRule.RuleChange.BanBoss.Find((string a) => a == i2.Key) == null)
					{
						list.Add(i2);
					}
				}
			}
			if (list.Count == 0)
			{
				list.Add(instance.StageData.Bosses[0]);
			}
		}
		return list;
	}

	public IEnumerator BossEnter()
	{
		GetComponent<PlayerStop>().enabled = true;
		List<GDEEnemyQueueData> tempb = BossKeyReturn();
		List<GDEEnemyQueueData> list = new List<GDEEnemyQueueData>();
		int i;
		for (i = 0; i < tempb.Count; i++)
		{
			if (SaveManager.NowData.statistics.BossKills.Find((BossKill a) => a.BossKey == tempb[i].Key) == null)
			{
				list.Add(tempb[i]);
			}
		}
		if (PlayData.TSavedata.SwordSanctuary)
		{
			PlayData.TSavedata.SwordSanctuary = false;
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_DorchiX), instance.StageData.BattleMap.Key, NomalBattle: true);
		}
		else if (PlayData.TSavedata.TheInquisition)
		{
			if (SaveManager.NowData.storydata.JohanQuestClear)
			{
				FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_FanaticBoss), instance.StageData.BattleMap.Key, NomalBattle: true);
			}
			else
			{
				FieldSystem.instance.StartCoroutine(Co_JohanQuest());
			}
		}
		else
		{
			GDEEnemyQueueData gDEEnemyQueueData;
			if (PlayData.TSavedata.SpRule != null && list.Count == 0)
			{
				gDEEnemyQueueData = tempb.Random(RandomClassKey.Boss);
				FieldSystem.instance.BattleStart(gDEEnemyQueueData, instance.StageData.BattleMap.Key, NomalBattle: true);
			}
			else if (list.Count != 0)
			{
				gDEEnemyQueueData = list.Random(RandomClassKey.Boss);
				FieldSystem.instance.BattleStart(gDEEnemyQueueData, instance.StageData.BattleMap.Key, NomalBattle: true);
			}
			else
			{
				gDEEnemyQueueData = tempb.Random(RandomClassKey.Boss);
				FieldSystem.instance.BattleStart(gDEEnemyQueueData, instance.StageData.BattleMap.Key, NomalBattle: true);
			}
			PlayData.TSavedata.NowBossQueueKeys.Add(gDEEnemyQueueData.Key);
		}
		yield return null;
	}

	private IEnumerator Co_JohanQuest()
	{
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		yield return new WaitForSeconds(1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsJohanQuest = true;
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_JohanQuest.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_2.asset", AddressableLoadManager.ManageType.EachStage);
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			UnityEngine.Object.Destroy(StorySound);
			UnityEngine.Object.Destroy(MainDialogue.gameObject);
			SaveManager.NowData.storydata.JohanQuestProgress = 3;
			PlayData.IsSkip = false;
			if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.Level < 4)
			{
				FieldSystem.instance.BattleAfterDelegate = JohanQuestBattleAfter;
			}
			else if (PlayData.TSavedata.bMist == null)
			{
				FieldSystem.instance.BattleAfterDelegate = JohanQuestBattleAfter;
			}
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_FanaticBoss), instance.StageData.BattleMap.Key, NomalBattle: true);
		});
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice(1.5f);
	}

	public void JohanQuestBattleAfter()
	{
		FieldSystem.DelayInput(Co_JohanQuestBattleAfter());
	}

	private IEnumerator Co_JohanQuestBattleAfter()
	{
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		if (UnityEngine.Object.FindObjectOfType<MiniBossObject>() != null)
		{
			UnityEngine.Object.FindObjectOfType<MiniBossObject>().BossAfter();
		}
		yield return new WaitForSecondsRealtime(0.2f);
		yield return new WaitUntil(() => UIManager.NowActiveUI == null);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsJohanQuest = true;
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_JohanQuest.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/JohanStory_Final.asset", AddressableLoadManager.ManageType.EachStage);
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			UnityEngine.Object.Destroy(StorySound);
			UnityEngine.Object.Destroy(MainDialogue.gameObject);
			PlayData.IsSkip = false;
			SaveManager.NowData.storydata.JohanQuestProgress = 4;
			SaveManager.NowData.storydata.JohanQuestClear = true;
			if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.StageNum == 4 && PlayData.TSavedata.bMist.Level >= 4 && PlayData.TSavedata.bMist.Dropartifactpouch && PlayData.TSavedata.bMist.Level4DoubleBoss)
			{
				InventoryManager.Reward(new List<ItemBase>
				{
					ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch),
					ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy)
				});
				PlayData.TSavedata.bMist.Dropartifactpouch = false;
			}
		});
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice(1.5f);
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (!PlayData.GameStarted)
		{
			return;
		}
		if (Map != null && FieldSystem.instance.MiniMap != null)
		{
			FieldSystem.instance.MiniMap.MapImages[(int)instance.PlayerPos.x, (int)instance.PlayerPos.y].SightUpdate(Way: false);
		}
		PlayerCollider();
		if (SaveManager.savemanager._DebugMode)
		{
			CheatChack();
		}
		if (ClearMap != ClearMap_B)
		{
			if (PlayData.StoryPart)
			{
				ArkReturnText.text = ScriptLocalization.UI_Field.ReturnArk;
			}
			else
			{
				ArkReturnText.text = ScriptLocalization.UI_Field.MoveNextStage;
			}
		}
		ClearMap_B = ClearMap;
		if (ClearMap)
		{
			if (minimap.MapMode || !Misc.NullCheck(UIManager.NowActiveUI) || !UIManager.BeforeUI.NullOrEmpty() || !UIManager.NoneUICheckLIst.NullOrEmpty())
			{
				FieldSystem.instance.BackButtonAni.SetBool("On", value: false);
			}
			else
			{
				FieldSystem.instance.BackButtonAni.SetBool("On", value: true);
				if (FieldSystem.instance.NextStage_HoldKey.GetHoldKeyDown())
				{
					FieldSystem.instance.ReturnArkButton();
				}
			}
			if (StageData != null && StageData.Key == GDEItemKeys.Stage_Stage3 && !DemoEndB)
			{
				DemoEndB = true;
				DemoClear();
			}
		}
		else
		{
			FieldSystem.instance.BackButtonAni.SetBool("On", value: false);
		}
		if (PlayData.Soul >= 2 && SceneManager.GetActiveScene().name == "Field")
		{
			TutorialSystem.TutorialFlag(10);
		}
		if (PlayData.TSavedata.StageNum >= 1)
		{
			if (PlayData.TSavedata.SoulUpgrade.AP == 0)
			{
				if (!ManaLow.activeInHierarchy)
				{
					ManaLow.SetActive(value: true);
				}
			}
			else if (ManaLow.activeInHierarchy)
			{
				ManaLow.SetActive(value: false);
			}
			if (PlayData.TSavedata.SoulUpgrade.SkillDraw == 0)
			{
				if (!DrawLow.activeInHierarchy)
				{
					DrawLow.SetActive(value: true);
				}
			}
			else if (DrawLow.activeInHierarchy)
			{
				DrawLow.SetActive(value: false);
			}
			if (PlayData.TSavedata.StageNum <= 3)
			{
				bool flag = false;
				foreach (Character item in PlayData.TSavedata.Party)
				{
					if (item.LV != 1)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					if (!LevelLow.activeInHierarchy)
					{
						LevelLow.SetActive(value: true);
					}
				}
				else if (LevelLow.activeInHierarchy)
				{
					LevelLow.SetActive(value: false);
				}
			}
		}
		if (ManaLow.activeInHierarchy || DrawLow.activeInHierarchy || LevelLow.activeInHierarchy)
		{
			if (!InfoKey.activeInHierarchy)
			{
				InfoKey.SetActive(value: true);
			}
		}
		else if (InfoKey.activeInHierarchy)
		{
			InfoKey.SetActive(value: false);
		}
	}

	private void LateUpdate()
	{
		if (BossTile != null)
		{
			FieldSystem.instance.Playercontrol.TargetLighttr.transform.localRotation = Quaternion.Euler(0f, 0f, Misc.GetAngle(FieldSystem.instance.Playercontrol.TargetLighttr.transform.position, BossTile.HexTileComponent.transform.position));
		}
		if (PlayerStop.IsUsing || UIManager.GetIsdialogue || UIManager.inst.LetterBoxOn)
		{
			LightStop();
		}
	}

	public void FieldHelp()
	{
	}

	public void LightEnable()
	{
		if (!ClearMap)
		{
			FieldSystem.instance.Playercontrol.TargetLight.SetBool("On", value: true);
			FieldSystem.instance.Playercontrol.Movevec = Vector2.zero;
		}
	}

	public void LightStop()
	{
		FieldSystem.instance.Playercontrol.TargetLight.SetBool("On", value: false);
	}

	public void Retiling()
	{
		Debug.Log("Test");
	}

	public void UpdateMove()
	{
		SightView(PlayerPos);
		Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Open = true;
		if (peacemode)
		{
			return;
		}
		if (Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Type is Monster)
		{
			Monster monster = Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Type as Monster;
			if (monster.Queue == null)
			{
				FieldSystem.instance.BattleStart_MapEnemy(StageData.BattleMap.Key, Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Cursed);
			}
			else
			{
				FieldSystem.instance.BattleStart(monster.Queue, StageData.BattleMap.Key, Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Cursed);
			}
			Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Type = new Road();
			Map.EventTileList.Remove(Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y]);
			Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Cursed = false;
		}
		if (Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Type is TileTypes.Event)
		{
			TutorialSystem.TutorialFlag(5);
		}
	}

	public void MonsterTileDelete(Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Type = new Road();
		Map.EventTileList.Remove(Map.MapObject[(int)Pos.x, (int)Pos.y]);
		Map.MapObject[(int)Pos.x, (int)Pos.y].Info.Cursed = false;
		ParticleSystem.EmissionModule emission = Map.MapObject[(int)Pos.x, (int)Pos.y].MonsterEffect.GetComponentInChildren<ParticleSystem>().emission;
		emission.rateOverTime = 0f;
		if (Map.MapObject[(int)Pos.x, (int)Pos.y].MonsterEffect != null)
		{
			UnityEngine.Object.Destroy(Map.MapObject[(int)Pos.x, (int)Pos.y].MonsterEffect);
		}
		UpdateMove();
	}

	public void PlayerCollider()
	{
		if (Map == null || Map.MapObject == null)
		{
			return;
		}
		try
		{
			List<Vector2> list = MapTile.MapRange(MapTile.VecToCube(PlayerPos), 1, Map.Size);
			Vector2 playerPos = PlayerPos;
			for (int i = 0; i < list.Count; i++)
			{
				if (!Map.MapObject[(int)list[i].x, (int)list[i].y].HexTileComponent.PosEnter.OverlapPoint(Player.transform.position))
				{
					continue;
				}
				PlayerPos = list[i];
				if (!Map.MapObject[(int)list[i].x, (int)list[i].y].Info.Type.FogWall)
				{
					if (list[i] != playerPos)
					{
						UpdateMove();
					}
					break;
				}
				float num = 900f;
				Vector2 playerPos2 = PlayerPos;
				for (int j = 0; j < list.Count; j++)
				{
					if (!Map.MapObject[(int)list[j].x, (int)list[j].y].Info.Type.FogWall)
					{
						float num2 = Vector2.Distance(Player.transform.position, Map.MapObject[(int)list[j].x, (int)list[j].y].HexTileComponent.transform.position);
						if (num2 < num)
						{
							num = num2;
							playerPos2 = list[j];
						}
					}
				}
				PlayerPos = playerPos2;
				if (PlayerPos != playerPos)
				{
					UpdateMove();
				}
				break;
			}
			if (Player.transform.position.x < Map_Iso.rect.x)
			{
				Player.transform.position = new Vector3(Map_Iso.rect.x, Player.transform.position.y, 0f);
			}
			if (Player.transform.position.x > Map_Iso.rect.xMax)
			{
				Player.transform.position = new Vector3(Map_Iso.rect.xMax, Player.transform.position.y, 0f);
			}
			if (Player.transform.position.y < Map_Iso.rect.y)
			{
				Player.transform.position = new Vector3(Player.transform.position.x, Map_Iso.rect.y, 0f);
			}
			if (Player.transform.position.y > Map_Iso.rect.yMax)
			{
				Player.transform.position = new Vector3(Player.transform.position.x, Map_Iso.rect.yMax, 0f);
			}
		}
		catch
		{
		}
	}

	public void IsoSetEventObject(ref GDEFieldObjectData TempObject, HexMap hexmap, int i, List<string> LEventList, ref int RareEvent_S, ref int RareEvent_L)
	{
		if (hexmap.EventTileList[i].SaveMapTileData != null && hexmap.EventTileList[i].SaveMapTileData.IsEventList && hexmap.EventTileList[i].SaveMapTileData.BaseEvent != null && !string.IsNullOrEmpty(hexmap.EventTileList[i].SaveMapTileData.BaseEvent.EventObjectKey) && hexmap.EventTileList[i].SaveMapTileData.MainTileInfo.Type is TileTypes.Event)
		{
			TempObject = new GDEFieldObjectData(hexmap.EventTileList[i].SaveMapTileData.BaseEvent.EventObjectKey);
			return;
		}
		if (hexmap.EventTileList[i].Info.Type is TileTypes.Event)
		{
			do
			{
				if ((hexmap.EventTileList[i].Info.Type as TileTypes.Event).EventObject != null)
				{
					TempObject = (hexmap.EventTileList[i].Info.Type as TileTypes.Event).EventObject;
					break;
				}
				TempObject = StageData.EventObject_S.Random(RandomClassKey.Map);
				if (TempObject.Rare && RareEvent_S >= 1)
				{
					RareEvent_S--;
					break;
				}
			}
			while (TempObject.Rare);
		}
		if (hexmap.EventTileList[i].Info.Type is BlockEvent)
		{
			hexmap.EventTileList[i].HexTileComponent.PosEnter.isTrigger = false;
			if (StageData.FixedObject != null && StageData.FixedObject.Key != "null" && LEventList.Find((string a) => a == StageData.FixedObject.Key) == null)
			{
				TempObject = StageData.FixedObject;
			}
			else
			{
				TempObject = StageData.EventObject_L.Random(RandomClassKey.Map);
			}
		}
		if (hexmap.EventTileList[i].Info.Type is Boss && !(hexmap.EventTileList[i].Info.Type is MiniBoss))
		{
			if (!(StageData.Key == GDEItemKeys.Stage_StageDemo_Tutorial))
			{
				if (PlayData.TSavedata.StageNum == 5)
				{
					TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_L_KingRoom);
				}
				else
				{
					TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_F1_Mansion);
				}
			}
		}
		else if (hexmap.EventTileList[i].Info.Type is MiniBoss)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_MiniBossObject);
			if (instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson || instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2)
			{
				TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_CrimsonMiniBoss);
			}
		}
		if (hexmap.EventTileList[i].Info.Type is Start)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_StartDoor);
			if (instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson || instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2)
			{
				TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_CrimsonDoor);
			}
		}
		if (hexmap.EventTileList[i].Info.Type is Objective)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Objective);
		}
		if (hexmap.EventTileList[i].Info.Type is Tutorial_PartyAdd)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Tutorial_PartyAdd);
		}
		if (hexmap.EventTileList[i].Info.Type is DemoEvent_Door)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Demo_Door);
		}
		if (hexmap.EventTileList[i].Info.Type is Demo_Camp)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Tutorial_Camp);
		}
		if (hexmap.EventTileList[i].Info.Type is ItemEvent)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_AncientChest);
		}
		if (hexmap.EventTileList[i].Info.Type is TeleportTile)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_WarpPortal);
		}
		if (hexmap.EventTileList[i].Info.Type is Demo_TutorialEnd)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Tutorial_EndWarp);
		}
		if (hexmap.EventTileList[i].Info.Type is Store)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_L_F_FieldStore);
		}
		if (hexmap.EventTileList[i].Info.Type is Redwilder_Camp)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_CrimsonCampFire);
		}
		if (hexmap.EventTileList[i].Info.Type is TileTypes.Camp)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Campfire);
		}
		if (hexmap.EventTileList[i].Info.Type is ChainEvent)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_L_ChainObject);
		}
		if (hexmap.EventTileList[i].Info.Type is TileTypes.Stage6Chest)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_L_Stage6_NomalChest);
		}
		if (hexmap.EventTileList[i].Info.Type is Stage6ChestKey)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_O_L_Stage6_KeyChest);
		}
		if (hexmap.EventTileList[i].Info.Type is TileTypes.HiddenDoor)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Fieldob_basementdoor);
		}
		if (hexmap.EventTileList[i].Info.Type is Generator)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_Fieldob_Generator);
		}
		if (hexmap.EventTileList[i].Info.Type is CrimsonCampFire)
		{
			TempObject = new GDEFieldObjectData(GDEItemKeys.FieldObject_CrimsonCampFire);
		}
	}

	public void InstantiateIsometric(IsoMap Map, HexMap hexmap)
	{
		Map_Iso = Map;
		FieldSystem.instance.ClearMap();
		StageMapObject = UnityEngine.Object.Instantiate(new GameObject("StageField"), FieldSystem.instance.FieldMap.transform);
		StageMapObject.tag = "FieldMap";
		StageIsoTile component = AddressableLoadManager.LoadAsyncCompletion<GameObject>(StageData.Tile_Iso_Path, AddressableLoadManager.ManageType.Stage).GetComponent<StageIsoTile>();
		AssetReference assetRef = null;
		if (PlayData.TSavedata.StageNum == 0 || PlayData.TSavedata.StageNum == 1)
		{
			assetRef = RandomEventMainObject_S1;
		}
		else if (PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3)
		{
			assetRef = RandomEventMainObject_S2;
		}
		else if (PlayData.TSavedata.StageNum == 4)
		{
			assetRef = RandomEventMainObject_S3;
		}
		bool flag = false;
		int num = 5;
		if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SecretWreath) != null)
		{
			flag = true;
		}
		for (int num2 = 0; (float)num2 < Map.Size.x; num2++)
		{
			for (int num3 = 0; (float)num3 < Map.Size.y; num3++)
			{
				float num4 = (float)num3 * IsoTileSize.y;
				if (num2 % 2 == 1)
				{
					num4 += IsoTileSize.y / 2f;
				}
				Map.MapObject[num2, num3].Create(UnityEngine.Object.Instantiate(IsoTilePrefab, new Vector2((float)num2 * (IsoTileSize.x * 0.5f) - IsoTileSize.x, num4), Quaternion.identity));
			}
		}
		for (int num5 = 0; (float)num5 < hexmap.Size.x; num5++)
		{
			for (int num6 = 0; (float)num6 < hexmap.Size.y; num6++)
			{
				float num7 = (float)num6 * TileSize.y;
				if (num5 % 2 == 1)
				{
					num7 += TileSize.y / 2f;
				}
				hexmap.MapObject[num5, num6].Create(UnityEngine.Object.Instantiate(HexTilePrefab, new Vector2(num5 * 5 + 1, num7), Quaternion.identity), StageMapObject.transform);
				for (int num8 = 0; num8 < hexmap.MapObject[num5, num6].MyTiles.Count; num8++)
				{
					hexmap.MapObject[num5, num6].MyTiles[num8].TileObject.transform.SetParent(hexmap.MapObject[num5, num6].HexTileComponent.enter.transform);
				}
				if (flag && hexmap.MapObject[num5, num6].Info.Type is HiddenWall)
				{
					AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_SecretW_FieldEffect).Gameobject_Path, AddressableLoadManager.ManageType.Stage, hexmap.MapObject[num5, num6].HexTileComponent.enter.transform);
				}
			}
		}
		for (int num9 = 0; (float)num9 < Map.Size.x; num9++)
		{
			for (int num10 = 0; (float)num10 < Map.Size.y; num10++)
			{
				Map.MapObject[num9, num10].SpriteSet(component);
			}
		}
		int RareEvent_S = StageData.RareEvent_S;
		int RareEvent_L = StageData.RareEvent_L;
		List<string> lEventList = new List<string>();
		List<MapTile> list = new List<MapTile>();
		for (int num11 = 0; num11 < hexmap.EventTileList.Count; num11++)
		{
			if (hexmap.EventTileList[num11].Info.Type is ChainEvent)
			{
				list.Add(hexmap.EventTileList[num11]);
			}
		}
		foreach (MapTile item in list)
		{
			hexmap.EventTileList.Remove(item);
			hexmap.EventTileList.Add(item);
		}
		for (int num12 = 0; num12 < hexmap.EventTileList.Count; num12++)
		{
			GDEFieldObjectData TempObject = null;
			IsoSetEventObject(ref TempObject, hexmap, num12, lEventList, ref RareEvent_S, ref RareEvent_L);
			if (hexmap.EventTileList[num12].Info.Type is BlockEvent || hexmap.EventTileList[num12].Info.Type is ItemEvent || hexmap.EventTileList[num12].Info.Type is Store || hexmap.EventTileList[num12].Info.Type is DemoEvent_Start)
			{
				foreach (MapTile_Iso myTile in hexmap.EventTileList[num12].MyTiles)
				{
					myTile.NoDeco = true;
				}
			}
			if (TempObject == null)
			{
				continue;
			}
			GameObject gameObject = null;
			if (hexmap.EventTileList[num12].Info.Type is Reverofoblivion)
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
				gameObject = FieldEventSelectButton.RDEventChange(gameObject, new GDERandomEventData(GDEItemKeys.RandomEvent_RE_FountainOblivion), Trigger: false);
			}
			else if (hexmap.EventTileList[num12].Info.Type is HologramDome)
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
				gameObject = FieldEventSelectButton.RDEventChange(gameObject, new GDERandomEventData(GDEItemKeys.RandomEvent_RE_ShiranuiEvent), Trigger: false);
			}
			else if (hexmap.EventTileList[num12].Info.Type is GrandCasino)
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
				gameObject = FieldEventSelectButton.RDEventChange(gameObject, new GDERandomEventData(GDEItemKeys.RandomEvent_RE_GrandCasino), Trigger: false);
			}
			else if (hexmap.EventTileList[num12].Info.Type is TheInquisition)
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
				gameObject = FieldEventSelectButton.RDEventChange(gameObject, new GDERandomEventData(GDEItemKeys.RandomEvent_RE_TheInquisition), Trigger: false);
			}
			else if (!(hexmap.EventTileList[num12].Info.Type is BlockEvent))
			{
				gameObject = ((PlayData.TSavedata.StageNum == 2 || PlayData.TSavedata.StageNum == 3) ? ((instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : ((instance.StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2) ? (string.IsNullOrEmpty(TempObject.Object2_Path) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : AddressableLoadManager.Instantiate(TempObject.Object2_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity)) : (string.IsNullOrEmpty(TempObject.Object2_Path) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : AddressableLoadManager.Instantiate(TempObject.Object2_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity)))) : ((PlayData.TSavedata.StageNum == 4) ? (string.IsNullOrEmpty(TempObject.Object3_Path) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : AddressableLoadManager.Instantiate(TempObject.Object3_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity)) : ((PlayData.TSavedata.StageNum != 5) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : (string.IsNullOrEmpty(TempObject.Object4_Path) ? AddressableLoadManager.Instantiate(TempObject.Object_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity) : AddressableLoadManager.Instantiate(TempObject.Object4_Path, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position, Quaternion.identity)))));
			}
			else if (hexmap.EventTileList[num12].SaveMapTileData != null && hexmap.EventTileList[num12].SaveMapTileData.BaseEvent != null && hexmap.EventTileList[num12].SaveMapTileData.BaseEvent.IsrandomObject)
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
				gameObject = FieldEventSelectButton.RDEventChange(gameObject, new GDERandomEventData((hexmap.EventTileList[num12].SaveMapTileData.BaseEvent as RandomEvent_Changed_Save).EventString), Trigger: false);
				gameObject.GetComponent<RandomEvent_Changed>().MainSaveData = hexmap.EventTileList[num12].SaveMapTileData.BaseEvent;
			}
			else
			{
				gameObject = AddressableLoadManager.Instantiate(assetRef, AddressableLoadManager.ManageType.Stage, hexmap.EventTileList[num12].TileObject.transform.position);
			}
			gameObject.transform.SetParent(hexmap.EventTileList[num12].HexTileComponent.transform);
			gameObject.transform.localPosition = Vector3.zero;
			if (hexmap.EventTileList[num12].Info.Type is TileTypes.HiddenDoor)
			{
				gameObject.GetComponentInChildren<EventObject>().Init(TempObject, hexmap.EventTileList[num12]);
				hexmap.EventTileList[num12].TileEventObject = gameObject.GetComponentInChildren<EventObject>();
				BaseEventObject baseEventObject = (BaseEventObject)gameObject.GetComponentInChildren(typeof(BaseEventObject));
				if (!(baseEventObject != null))
				{
					continue;
				}
				if (baseEventObject.MainSaveData != null && baseEventObject.MainSaveData is RandomEvent_Changed_Save && (baseEventObject.MainSaveData as RandomEvent_Changed_Save).EventString != GDEItemKeys.RandomEvent_RE_FountainOblivion)
				{
					baseEventObject.Init();
				}
				else if (baseEventObject.MainSaveData == null)
				{
					baseEventObject.Init();
				}
				if (hexmap.EventTileList[num12].SaveMapTileData != null)
				{
					baseEventObject.MainSaveData = hexmap.EventTileList[num12].SaveMapTileData.BaseEvent;
					if (baseEventObject.MainSaveData != null && baseEventObject.MainSaveData.IsUsed)
					{
						baseEventObject.MyEventObj.Useless();
					}
				}
			}
			else if (hexmap.EventTileList[num12].Info.Type is ChainEvent)
			{
				ChainEvent chainEvent = hexmap.EventTileList[num12].Info.Type as ChainEvent;
				try
				{
					gameObject.GetComponent<ChainObject>().Init(hexmap.MapObject[chainEvent.MainEvOb[0].x, chainEvent.MainEvOb[0].y].TileEventObject, hexmap.MapObject[chainEvent.MainEvOb[1].x, chainEvent.MainEvOb[1].y].TileEventObject);
				}
				catch
				{
				}
			}
			else
			{
				if (!(gameObject.GetComponent<EventObject>() != null))
				{
					continue;
				}
				gameObject.GetComponent<EventObject>().Init(TempObject, hexmap.EventTileList[num12]);
				hexmap.EventTileList[num12].TileEventObject = gameObject.GetComponent<EventObject>();
				if (hexmap.StageData.Key == GDEItemKeys.Stage_Stage4 && hexmap.EventTileList[num12].Info.Type is BlockEvent && hexmap.EventTileList[num12].TileEventObject.MainChain != null)
				{
					if (hexmap.EventTileList[num12].MonsterEffect == null)
					{
						hexmap.EventTileList[num12].TileEventObject.MonsterInit();
						MonsterTileEffect(hexmap.EventTileList[num12]);
					}
				}
				else if (hexmap.EventTileList[num12].Info.Type is ItemEvent)
				{
					ItemEvent itemEvent = hexmap.EventTileList[num12].Info.Type as ItemEvent;
					if (itemEvent.ForceEnemy && gameObject.GetComponent<EventObject>().MonsterEvent == null)
					{
						gameObject.GetComponent<EventObject>().MonsterInit();
						if (itemEvent.Queue != null)
						{
							gameObject.GetComponent<EventObject>().MonsterEvent.Queue = itemEvent.Queue;
						}
					}
				}
				BaseEventObject baseEventObject2 = (BaseEventObject)gameObject.GetComponent(typeof(BaseEventObject));
				if (!(baseEventObject2 != null))
				{
					continue;
				}
				if (baseEventObject2.MainSaveData != null && baseEventObject2.MainSaveData is RandomEvent_Changed_Save && (baseEventObject2.MainSaveData as RandomEvent_Changed_Save).EventString != GDEItemKeys.RandomEvent_RE_FountainOblivion && (baseEventObject2.MainSaveData as RandomEvent_Changed_Save).EventString != GDEItemKeys.RandomEvent_RE_ShiranuiEvent && (baseEventObject2.MainSaveData as RandomEvent_Changed_Save).EventString != GDEItemKeys.RandomEvent_RE_GrandCasino && (baseEventObject2.MainSaveData as RandomEvent_Changed_Save).EventString != GDEItemKeys.RandomEvent_RE_TheInquisition)
				{
					baseEventObject2.Init();
				}
				else if (baseEventObject2.MainSaveData == null)
				{
					baseEventObject2.Init();
				}
				if (hexmap.EventTileList[num12].SaveMapTileData != null && ((bool)baseEventObject2.MyEventObj.MainObject || baseEventObject2 is Stage1Events))
				{
					baseEventObject2.MainSaveData = hexmap.EventTileList[num12].SaveMapTileData.BaseEvent;
					if (baseEventObject2.MainSaveData != null && baseEventObject2.MainSaveData.IsUsed)
					{
						baseEventObject2.MyEventObj.Useless();
					}
				}
			}
		}
		if (PlayData.TSavedata.IsLoaded)
		{
			foreach (MapTile eventTile in hexmap.EventTileList)
			{
				if (eventTile.TileEventObject != null && eventTile.TileEventObject.ObjectData != null && eventTile.TileEventObject.MainBaseEventObject != null && eventTile.TileEventObject.MainBaseEventObject.MainSaveData.EventMonster)
				{
					eventTile.TileEventObject.MonsterInit();
					MonsterTileEffect(eventTile.TileEventObject.Tile);
				}
			}
		}
		else
		{
			int num13 = 0;
			List<EventObject> list2 = new List<EventObject>();
			foreach (MapTile eventTile2 in hexmap.EventTileList)
			{
				if (eventTile2.TileEventObject != null && eventTile2.TileEventObject.ObjectData != null && eventTile2.Info.Type.MonsterEvent)
				{
					list2.Add(eventTile2.TileEventObject);
					num13++;
				}
			}
			int num14 = ((num13 > hexmap.StageData.Event_EnemyNum) ? hexmap.StageData.Event_EnemyNum : num13);
			for (int num15 = 0; num15 < num14; num15++)
			{
				EventObject eventObject;
				do
				{
					eventObject = list2.Random(RandomClassKey.Map);
				}
				while (eventObject.Monster);
				eventObject.MonsterInit();
				if (eventObject.Monster)
				{
					MonsterTileEffect(eventObject.Tile);
				}
			}
			if (hexmap.StageData.Cursed_NomalEnemy && SaveManager.Difficalty == 2)
			{
				foreach (MapTile eventTile3 in hexmap.EventTileList)
				{
					if (eventTile3.Info.Type is Monster)
					{
						eventTile3.Info.Cursed = true;
						break;
					}
				}
			}
			else if (hexmap.StageData.Cursed_EventEnemy && SaveManager.Difficalty == 2)
			{
				foreach (MapTile eventTile4 in hexmap.EventTileList)
				{
					if (eventTile4.TileEventObject != null && eventTile4.TileEventObject.ObjectData != null && eventTile4.TileEventObject.Monster)
					{
						eventTile4.Info.Cursed = true;
						break;
					}
				}
			}
			if (PlayData.TSavedata.bMist != null && PlayData.TSavedata.bMist.Level >= 2)
			{
				foreach (MapTile eventTile5 in hexmap.EventTileList)
				{
					if (eventTile5.Info.Type is Monster && !eventTile5.Info.Cursed)
					{
						eventTile5.Info.Cursed = true;
						break;
					}
				}
			}
		}
		for (int num16 = 0; (float)num16 < Map.Size.x; num16++)
		{
			for (int num17 = 0; (float)num17 < Map.Size.y; num17++)
			{
				if (Map.MapObject[num16, num17].NoDeco)
				{
					continue;
				}
				if (Map.MapObject[num16, num17].Info.Type.Wall)
				{
					bool flag2 = false;
					bool flag3 = false;
					if (Map.MapObject[num16, num17].SuperBlock)
					{
						flag2 = true;
					}
					else if (Misc.RandomPer(100, 35))
					{
						flag2 = true;
					}
					if (Misc.RandomPer(100, 15) && flag2)
					{
						bool flag4 = true;
						for (int num18 = 0; num18 < 4; num18++)
						{
							MapTile_Iso mapTile_Iso = Map.MapObject[num16, num17 + num18].NeighborTile(Direction.North);
							if (mapTile_Iso.MyMap == null)
							{
								break;
							}
							if (mapTile_Iso.MyMap != null && !mapTile_Iso.Info.Type.Wall)
							{
								flag4 = false;
								break;
							}
						}
						if (flag4 && Misc.RandomPer(100, 80))
						{
							flag3 = true;
						}
					}
					if (flag2 || flag3)
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate(BlockObjectPrefab, Map.MapObject[num16, num17].TileObject.transform);
						Map.MapObject[num16, num17].DecoObject = gameObject2;
						if (flag2)
						{
							if (Map.MapObject[num16, num17].Edge && Misc.RandomPer(100, 25))
							{
								gameObject2.GetComponent<SpriteRenderer>().sprite = component.BlockObject_Low.Random();
								switch (Map.MapObject[num16, num17].BlockDirection)
								{
								case Direction.SouthEast:
								case Direction.West:
								case Direction.NorthWest:
									Map.MapObject[num16, num17].flipflag = true;
									break;
								case Direction.NorthEast:
								case Direction.East:
								case Direction.SouthWest:
									gameObject2.GetComponent<SpriteRenderer>().flipX = true;
									Map.MapObject[num16, num17].flipflag = true;
									break;
								}
							}
							else
							{
								gameObject2.GetComponent<SpriteRenderer>().sprite = component.BlockObject.Random();
							}
						}
						if (flag3)
						{
							gameObject2.GetComponent<SpriteRenderer>().sprite = component.TopBlock.Random();
						}
						RandObject(gameObject2, component, Map.MapObject[num16, num17]);
					}
					else if (flag && Map.MapObject[num16, num17].MainHexTile != null && Map.MapObject[num16, num17].MainHexTile.Info.Type is HiddenWall && num != 0)
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate(BlockObjectPrefab, Map.MapObject[num16, num17].TileObject.transform);
						gameObject2.GetComponent<SpriteRenderer>().sprite = component.Flower;
						num--;
						RandObject(gameObject2, component, Map.MapObject[num16, num17]);
					}
					if ((Map.MapObject[num16, num17].MainHexTile == null || !Map.MapObject[num16, num17].MainHexTile.Info.Type.FakeWall) && Map.MapObject[num16, num17].SuperBlock)
					{
						Map.MapObject[num16, num17].TileComponent.GetComponent<PolygonCollider2D>().enabled = true;
					}
				}
				else if (Misc.RandomPer(100, 5))
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate(BlockObjectPrefab, Map.MapObject[num16, num17].TileObject.transform);
					gameObject2.GetComponent<SpriteRenderer>().sprite = component.PassObject.Random();
					RandObject(gameObject2, component, Map.MapObject[num16, num17]);
				}
			}
		}
		for (int num19 = 0; (float)num19 < Map.Size.x; num19++)
		{
			for (int num20 = 0; (float)num20 < Map.Size.y; num20++)
			{
				if (!(Map.MapObject[num19, num20].DecoObject != null) || Map.MapObject[num19, num20].BlockOptionflag)
				{
					continue;
				}
				Map.MapObject[num19, num20].BlockOptionflag = true;
				foreach (Sprite item2 in component.BlockOption)
				{
					if (!(Map.MapObject[num19, num20].DecoObject.GetComponent<SpriteRenderer>().sprite == item2) || !Misc.RandomPer(100, 40))
					{
						continue;
					}
					for (int num21 = 0; num21 < 8; num21++)
					{
						if (Misc.RandomPer(100, 15))
						{
							MapTile_Iso mapTile_Iso2 = Map.MapObject[num19, num20].NeighborTile((Direction)num21);
							if (mapTile_Iso2.DecoObject != null)
							{
								mapTile_Iso2.BlockOptionflag = true;
								mapTile_Iso2.DecoObject.GetComponent<SpriteRenderer>().sprite = item2;
							}
						}
					}
				}
			}
		}
		for (int num22 = 0; (float)num22 < hexmap.Size.x; num22++)
		{
			for (int num23 = 0; (float)num23 < hexmap.Size.y; num23++)
			{
				if (!hexmap.MapObject[num22, num23].Info.Type.Wall && Misc.RandomPer(100, 50))
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(TileDecoPrefab, hexmap.MapObject[num22, num23].TileObject.transform);
					gameObject3.GetComponent<SpriteRenderer>().sprite = component.TileDeco.Random();
					if (Misc.RandomPer(100, 50))
					{
						gameObject3.GetComponent<SpriteRenderer>().material = DecoWhite;
					}
					gameObject3.transform.position = Map.HexPosToIso(new Vector2(num22, num23)).TileObject.transform.position;
					gameObject3.transform.position += new Vector3(4f, 0f, 0f);
					gameObject3.transform.position += new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f);
					gameObject3.transform.localScale += new Vector3(UnityEngine.Random.Range(0.85f, 1.4f), UnityEngine.Random.Range(0.85f, 1.4f), 0f);
					if (Misc.RandomPer(100, 50))
					{
						gameObject3.GetComponent<SpriteRenderer>().flipY = true;
					}
					if (Misc.RandomPer(100, 50))
					{
						gameObject3.GetComponent<SpriteRenderer>().flipX = true;
					}
					gameObject3.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.3f);
					if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
					{
						gameObject3.GetComponent<SpriteRenderer>().material = SpriteDefaultMat;
						gameObject3.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
						gameObject3.transform.localScale = Vector3.one;
					}
				}
				if (hexmap.MapObject[num22, num23].Info.Type is Monster)
				{
					MonsterTileEffect(hexmap.MapObject[num22, num23]);
				}
			}
		}
		foreach (MapTile eventTile6 in hexmap.EventTileList)
		{
			if (eventTile6.Info.Type is HiddenWall && ((HiddenWall)eventTile6.Info.Type).IsUnlocked)
			{
				((HiddenWall)eventTile6.Info.Type).IsUnlocked = false;
				eventTile6.HexTileComponent.HiddenWallOpen();
			}
		}
		StageEffect = AddressableLoadManager.Instantiate(StageData.StageEffect_Path, AddressableLoadManager.ManageType.Stage, StageMapObject.transform);
		if (StageEffect.GetComponent<FieldEffect>() != null)
		{
			StageEffect.GetComponent<FieldEffect>().EffectSet();
		}
		StageEffect.transform.localPosition = Vector3.zero;
		Misc.CopyComponent(StageEffect.GetComponent<StageMapChange>(), StageMapObject);
		StageEffect = StageMapObject;
		hexmap.Set();
		FieldSystem.instance.NowMap = StageEffect.GetComponent<StageMapChange>();
		FieldSystem.instance.NowMap.MapSound();
		FieldSystem.instance.NowMap.MapName = "stage";
		FieldSystem.instance.MapViewUpdate();
		BossTile = hexmap.EventTileList.Find((MapTile map) => map.Info.Type is Boss);
		if (hexmap.EventTileList.Find((MapTile map) => map.Info.Type is Demo_TutorialEnd) != null)
		{
			BossTile = hexmap.EventTileList.Find((MapTile map) => map.Info.Type is Demo_TutorialEnd);
		}
	}

	public GameObject MonsterTileEffect(MapTile maptile)
	{
		StageIsoTile component = AddressableLoadManager.LoadAsyncCompletion<GameObject>(StageData.Tile_Iso_Path, AddressableLoadManager.ManageType.Stage).GetComponent<StageIsoTile>();
		List<MapTile_Iso> list = new List<MapTile_Iso>();
		GameObject gameObject = new GameObject("MonsterEffect");
		gameObject.transform.SetParent(maptile.TileObject.transform);
		maptile.MonsterEffect = gameObject;
		UnityEngine.Object.Instantiate(component.GhostParticle, gameObject.transform).transform.position = maptile.TileObject.transform.position;
		for (int i = 0; i < 4; i++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(TileDecoPrefab, gameObject.transform);
			SpriteRenderer component2 = gameObject2.GetComponent<SpriteRenderer>();
			component2.sprite = component.GhostDeco.Random();
			component2.sortingLayerName = "Shadow";
			if (i >= 2)
			{
				component2.sortingLayerName = "Fog";
			}
			MapTile_Iso mapTile_Iso;
			bool flag;
			do
			{
				mapTile_Iso = maptile.MyTiles.Random();
				flag = false;
				foreach (MapTile_Iso item in list)
				{
					if (mapTile_Iso == item)
					{
						flag = true;
					}
				}
			}
			while (flag);
			list.Add(mapTile_Iso);
			gameObject2.transform.position = mapTile_Iso.TileObject.transform.position;
			gameObject2.transform.position += new Vector3(0f, 0f, 0f);
			gameObject2.transform.position += new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f);
			gameObject2.transform.localScale += new Vector3(UnityEngine.Random.Range(0.85f, 1.3f), UnityEngine.Random.Range(0.85f, 1.3f), 0f);
			component2.material = spritemat;
			if (Misc.RandomPer(100, 50))
			{
				component2.flipY = true;
			}
			if (Misc.RandomPer(100, 50))
			{
				component2.flipX = true;
			}
			component2.color = Color.black;
			component2.color = new Color(component2.color.r, component2.color.g, component2.color.b, UnityEngine.Random.Range(0.5f, 1f));
		}
		return gameObject;
	}

	public void RandObject(GameObject Temp, StageIsoTile IsoTileset, MapTile_Iso tileiso)
	{
		if (!tileiso.flipflag && UnityEngine.Random.Range(0, 2) == 0)
		{
			Temp.GetComponent<SpriteRenderer>().flipX = true;
		}
		Temp.transform.localPosition = new Vector3(0f, 0f, 0f);
		bool flag = false;
		for (int i = 0; i < IsoTileset.BlockNonRand.Count; i++)
		{
			if (IsoTileset.BlockNonRand[i] == Temp.GetComponent<SpriteRenderer>().sprite)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			float y = UnityEngine.Random.Range(-0.2f, 0.2f);
			Temp.transform.localPosition += new Vector3(0f, y, 0f);
			Temp.transform.localScale = new Vector3(UnityEngine.Random.Range(0.9f, 1.1f), UnityEngine.Random.Range(0.9f, 1.1f), 0f);
		}
		for (int j = 0; j < IsoTileset.TileOption.Count; j++)
		{
			if (IsoTileset.TileOption[j] == Temp.GetComponent<SpriteRenderer>().sprite)
			{
				Temp.GetComponent<SpriteRenderer>().sortingLayerName = "Block";
			}
		}
	}

	public void StageInit(string StageKey)
	{
		StageData = new GDEStageData(StageKey);
		Map = GetComponent<HexGenerator>().GeneratorMap(StageData);
		Debug.Log("랜덤 맵 생성 완료");
		EnemyQueue = StageData.FieldEnemy;
		InstantiateIsometric(IsoMap.HexToIso(Map), Map);
		if (StageKey == GDEItemKeys.Stage_Stage_Intro_0)
		{
			AddressableLoadManager.Instantiate("Assets/Map/IntroPrefab/Story_IntroMapEvent_0.prefab", AddressableLoadManager.ManageType.Stage, FieldSystem.instance.FieldMap.transform);
		}
		else if (StageKey == GDEItemKeys.Stage_Stage_Intro_1)
		{
			AddressableLoadManager.Instantiate("Assets/Map/IntroPrefab/Story_IntroMapEvent_1.prefab", AddressableLoadManager.ManageType.Stage, FieldSystem.instance.FieldMap.transform);
		}
		CanNextStage = false;
		StageStart();
	}

	public IEnumerator StartAni()
	{
		FieldSystem.instance.Playercontrol.Spinedata.gameObject.SetActive(value: false);
		playerstop.enabled = true;
		yield return new WaitForSeconds(0.5f);
		FieldSystem.instance.MainCamera.transform.position = new Vector3(FieldSystem.instance.MainCamera.transform.position.x, FieldSystem.instance.MainCamera.transform.position.y, FieldSystem.instance.MainCamera.transform.position.z - 5f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 1f;
		UIManager.inst.FadePlayerstop.enabled = true;
		FieldSystem.instance.MapCamUpdateStop = false;
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopBus("FieldBGM");
		MasterAudio.StopBus("BattleBGM");
		if (!PlayData.TSavedata.IsReplay)
		{
			if (PlayData.TSavedata.StageNum == 0)
			{
				MasterAudio.PlaySound("CA_Field01_2");
				MasterAudio.PlaySound("CA_Battle01");
			}
			else if (PlayData.TSavedata.StageNum == 1)
			{
				MasterAudio.PlaySound("CA_Field_1_2");
				MasterAudio.PlaySound("CA_Battle_1_2");
			}
			else if (PlayData.TSavedata.StageNum == 2)
			{
				MasterAudio.PlaySound("2st_field_loop");
				MasterAudio.PlaySound("2st_battle_loop");
			}
			else if (PlayData.TSavedata.StageNum == 3)
			{
				MasterAudio.PlaySound("CA_Field_2_2");
				MasterAudio.PlaySound("CA_Battle_2_2");
			}
			else if (PlayData.TSavedata.StageNum == 4)
			{
				MasterAudio.PlaySound("CA_Field03");
				MasterAudio.PlaySound("CA_Battle03");
			}
			else if (PlayData.TSavedata.StageNum == 5)
			{
				MasterAudio.PlaySound("CA_Field_4");
				MasterAudio.PlaySound("CA_Battle_4");
			}
		}
		MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 1f);
		new List<Vector2>();
		MapTile Main = null;
		for (int i = 0; i < Map.EventTileList.Count; i++)
		{
			if (Map.EventTileList[i].Info.Type is Start || Map.EventTileList[i].Info.Type is DemoEvent_Start)
			{
				Main = Map.EventTileList[i];
				break;
			}
		}
		foreach (Vector2 item in MapTile.MapRange(Main.Pos, 0, Map.Size))
		{
			if (!Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.On)
			{
				Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.Ani.enabled = true;
				Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.Ani.Play("TileAniOn");
				Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.SightOn();
			}
		}
		yield return new WaitForSeconds(0.3f);
		foreach (Vector2 item2 in MapTile.MapRange(Main.Pos, 1, Map.Size))
		{
			if (!Map.MapObject[(int)item2.x, (int)item2.y].HexTileComponent.On)
			{
				Map.MapObject[(int)item2.x, (int)item2.y].HexTileComponent.Ani.enabled = true;
				Map.MapObject[(int)item2.x, (int)item2.y].HexTileComponent.Ani.Play("TileAniOn");
				Map.MapObject[(int)item2.x, (int)item2.y].HexTileComponent.SightOn();
			}
		}
		yield return new WaitForSeconds(0.3f);
		foreach (Vector2 item3 in MapTile.MapRange(Main.Pos, 2, Map.Size))
		{
			if (item3.x > 0f && item3.y > 0f && !Map.MapObject[(int)item3.x, (int)item3.y].HexTileComponent.On)
			{
				Map.MapObject[(int)item3.x, (int)item3.y].HexTileComponent.Ani.enabled = true;
				Map.MapObject[(int)item3.x, (int)item3.y].HexTileComponent.Ani.Play("TileAniOn");
				Map.MapObject[(int)item3.x, (int)item3.y].HexTileComponent.SightOn();
			}
		}
		yield return new WaitForSeconds(0.3f);
		foreach (Vector2 item4 in MapTile.MapRange(Main.Pos, 3, Map.Size))
		{
			if (item4.x > 0f && item4.y > 0f && Map.MapObject[(int)item4.x, (int)item4.y] != null && !Map.MapObject[(int)item4.x, (int)item4.y].HexTileComponent.On)
			{
				Map.MapObject[(int)item4.x, (int)item4.y].HexTileComponent.Ani.enabled = true;
				Map.MapObject[(int)item4.x, (int)item4.y].HexTileComponent.Ani.Play("TileAniOn");
				Map.MapObject[(int)item4.x, (int)item4.y].HexTileComponent.SightOn();
			}
		}
		yield return new WaitForSeconds(0.3f);
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		yield return new WaitForSeconds(0.6f);
		FieldSystem.instance.MainCamSmooth.enabled = false;
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(7f, 7f, 50);
		GameObject obj = UnityEngine.Object.Instantiate(BeforeDust, Player.transform);
		obj.transform.SetParent(StageMapObject.transform);
		obj.transform.localPosition += new Vector3(0f, -0.6f);
		yield return new WaitForSeconds(0.8f);
		FieldSystem.instance.MainCamera.GetComponent<Shake>().ShakeEndbled(40f, 30f, 10);
		GameObject obj2 = UnityEngine.Object.Instantiate(StageStartTeleportEffect, Player.transform);
		obj2.transform.SetParent(StageMapObject.transform);
		obj2.transform.localPosition += new Vector3(0f, -0.6f);
		yield return new WaitForSeconds(0.2f);
		FieldSystem.instance.Playercontrol.Spinedata.gameObject.SetActive(value: true);
		SightView(PlayerPos);
		if (SaveManager.NowData.GameOptions.FastMode)
		{
			foreach (Vector2 item5 in MapTile.MapRange(MapTile.VecToCube(PlayerPos), 30, Map.Size))
			{
				SightAstar.Start(PlayerPos, item5, Map.MapObject);
				SightAstar.InGameSight = true;
				SightAstar.Update(Map.MapObject);
				if (SightAstar.NowNode != null && SightAstar.NowNode.Count() - 1 <= 30)
				{
					Map.MapObject[(int)item5.x, (int)item5.y].HexTileComponent.SightOn();
					if (FieldSystem.instance.MiniMap.MapImages[(int)item5.x, (int)item5.y] != null)
					{
						FieldSystem.instance.MiniMap.MapImages[(int)item5.x, (int)item5.y].SightUpdate(Way: true);
					}
				}
			}
		}
		for (int j = 0; j < Map.MapObject.GetLength(0); j++)
		{
			for (int k = 0; k < Map.MapObject.GetLength(1); k++)
			{
				if (Map.MapObject[j, k].Info.MiniMap_On)
				{
					Map.MapObject[j, k].HexTileComponent.SightOn();
				}
				if (FieldSystem.instance.MiniMap.MapImages[j, k] != null)
				{
					FieldSystem.instance.MiniMap.MapImages[j, k].SightUpdate(Map.MapObject[j, k].Info.MiniMap_On, Map.MapObject[j, k].Info.MiniMap_FalseView);
					if (Map.MapObject[j, k].Info.MiniMap_ObjectOn)
					{
						FieldSystem.instance.MiniMap.MapImages[j, k].gameObject.SetActive(value: true);
					}
				}
			}
		}
		FieldSystem.instance.MainCamSmooth.smoothtime = 0.2f;
		playerstop.enabled = false;
		FieldSystem.instance.MainCamSmooth.enabled = true;
		if (StageData.Key == GDEItemKeys.Stage_Stage1_1)
		{
			MainStageTitleImage.sprite = Stage_1_Image;
			MainStageTitleImage2.sprite = Stage_1_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Field_StageName._1;
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage1_2)
		{
			MainStageTitleImage.sprite = Stage_1_Image;
			MainStageTitleImage2.sprite = Stage_1_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Field_StageName._1 + " 2";
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage2_1)
		{
			MainStageTitleImage.sprite = Stage_2_Image;
			MainStageTitleImage2.sprite = Stage_2_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Field_StageName._2;
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage2_2)
		{
			MainStageTitleImage.sprite = Stage_2_Image;
			MainStageTitleImage2.sprite = Stage_2_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Field_StageName._2 + " 2";
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage3)
		{
			MainStageTitleImage.sprite = Stage_3_Image;
			MainStageTitleImage2.sprite = Stage_3_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Field_StageName._3;
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
		{
			MainStageTitleImage.sprite = Stage_Crimson_Image;
			MainStageTitleImage2.sprite = Stage_Crimson_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson;
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2)
		{
			MainStageTitleImage.sprite = Stage_Crimson_Image;
			MainStageTitleImage2.sprite = Stage_Crimson_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson + "2";
			if (PlayData.TSavedata.CrimsonChest_0)
			{
				CanNextStage = true;
			}
		}
		if (StageData.Key == GDEItemKeys.Stage_Stage4)
		{
			MainStageTitleImage.sprite = Stage_4_Image;
			MainStageTitleImage2.sprite = Stage_4_Image;
			MainStageTitleText.text = ScriptLocalization.UI_Collections_MonsterInfo.Stage4;
		}
		MainStageTitleAni.Rebind();
		MainStageTitleAni.Play("PlayNameAni");
		UIManager.FieldUIOn();
		yield return null;
		foreach (Character item6 in PlayData.TSavedata.Party)
		{
			if (CharacterSkinData.EquipForCharacterDic.ContainsKey(item6.KeyData) && CharacterSkinData.SkinCheck(item6.KeyData, checkOriginSkin: true))
			{
				UnlockWindow.ItemUnlock(CharacterSkinData.EquipForCharacterDic[item6.KeyData], codeunlock: false);
			}
		}
		if (SaveManager.NowData.LucySkin == "Swim_Skin")
		{
			if (CharacterSkinData.EquipForCharacterDic.ContainsKey("Lucy_Swim"))
			{
				UnlockWindow.ItemUnlock(CharacterSkinData.EquipForCharacterDic["Lucy_Swim"], codeunlock: false);
			}
		}
		else if (SaveManager.NowData.LucySkin == "Casino_Skin")
		{
			if (CharacterSkinData.EquipForCharacterDic.ContainsKey("Lucy_Casino_0"))
			{
				UnlockWindow.ItemUnlock(CharacterSkinData.EquipForCharacterDic["Lucy_Casino_0"], codeunlock: false);
			}
			if (CharacterSkinData.EquipForCharacterDic.ContainsKey("Lucy_Casino_1"))
			{
				UnlockWindow.ItemUnlock(CharacterSkinData.EquipForCharacterDic["Lucy_Casino_1"], codeunlock: false);
			}
		}
	}

	public void StageStart()
	{
		PlayData.TSavedata.Ark_SkillChanged = false;
		for (int i = 0; i < Map.EventTileList.Count; i++)
		{
			if (!(Map.EventTileList[i].Info.Type is Start) && !(Map.EventTileList[i].Info.Type is DemoEvent_Start))
			{
				continue;
			}
			PlayerPos = Map.EventTileList[i].Info.Pos;
			Player.transform.position = Map.EventTileList[i].HexTileComponent.transform.position;
			Vector3 position = Player.transform.position - new Vector3(0f, 0f, 25f);
			if (Camera.main != null)
			{
				Camera.main.transform.position = position;
			}
			PlayerSight = 3;
			FieldSystem.instance.MiniMap.init(Map);
			Resources.UnloadUnusedAssets();
			GC.Collect();
			if (StageData.Key != GDEItemKeys.Stage_StageDemo_Tutorial && StageData.Key != GDEItemKeys.Stage_Stage_Camp && StageData.Key != GDEItemKeys.Stage_Stage2_Camp && StageData.Key != GDEItemKeys.Stage_Stage3_Camp && StageData.Key != GDEItemKeys.Stage_Stage4_Camp && StageData.Key != GDEItemKeys.Stage_Stage_Intro_0 && StageData.Key != GDEItemKeys.Stage_Stage_Intro_1 && StageData.Key != GDEItemKeys.Stage_Stage_LucyStory1 && StageData.Key != GDEItemKeys.Stage_Stage_LucyStory1_2 && StageData.Key != GDEItemKeys.Stage_Stage_Crimson && StageData.Key != GDEItemKeys.Stage_Stage_Crimson_2)
			{
				MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
				MasterAudio.SetBusVolumeByName("FieldBGM", 1f);
				if (!PlayData.TSavedata.IsReplay)
				{
					StartCoroutine(StartAni());
				}
			}
			PlayData.TSavedata.NowStageMapKey = StageData.Key;
			if (Map.EventTileList[i].Info.Type is DemoEvent_Start)
			{
				for (int j = 0; j < Map.MapObject.GetLength(0); j++)
				{
					for (int k = 0; k < Map.MapObject.GetLength(1); k++)
					{
						Map.MapObject[j, k].HexTileComponent.SightOn();
					}
				}
				FieldSystem.instance.MiniMap.init(Map);
			}
			if (StageData.Key == GDEItemKeys.Stage_Stage_Crimson || StageData.Key == GDEItemKeys.Stage_Stage_Crimson_2)
			{
				FogoutSanc();
				MasterAudio.StopBus("FieldBGM");
				MasterAudio.StopBus("BattleBGM");
				MasterAudio.PlaySound("RW_field");
				MasterAudio.PlaySound("RW_battle");
				MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
				MasterAudio.FadeBusToVolume("FieldBGM", 1f, 1f);
			}
			break;
		}
		if (PlayData.TSavedata.StageNum == 0)
		{
			PlayData.TSavedata.Crimson_Open = false;
			PlayData.TSavedata.CrimsonChest_0 = false;
			PlayData.TSavedata.CrimsonChest_1 = false;
			PlayData.TSavedata.CrimsonChest_2 = false;
			GamepadManager.ListClear();
		}
		if (PlayData.TSavedata.StageNum == 3 && StageData.Key == GDEItemKeys.Stage_Stage2_2)
		{
			bool num = PlayData.TSavedata.CrimsonChest_0 || PlayData.TSavedata.CrimsonChest_1 || PlayData.TSavedata.CrimsonChest_2;
			int num2 = PlayData.TSavedata.GeneratorNum * 2;
			if (!num && num2 > 0)
			{
				PlayData.TSavedata.GeneratorNum = 0;
				InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, num2));
			}
		}
		CharacterSkinData.ChangeToBasicSkin();
		FieldSystem.instance.PartyWindowInit();
		if (!PlayData.TSavedata.IsLoaded)
		{
			PlayData.TSavedata.TrialofTimeDifficulty = -1;
		}
		UIManager.inst.TimeMoney.gameObject.SetActive(value: false);
		if (FieldSystem.instance.NowMap.VisualStage)
		{
			FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
			FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress < 9)
		{
			PlayData.TSavedata.NowPlayMode = EPlayMode.StoryMode;
		}
		Debug.Log(string.Format("StageSystem StageStart completed, stage key: {0}[{1}], now date: {2}", PlayData.TSavedata.NowStageMapKey, PlayData.TSavedata.StageNum, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
	}

	public void SightView(Vector2 Pos)
	{
		Map.MapObject[(int)Pos.x, (int)Pos.y].HexTileComponent.SightOn();
		foreach (Vector2 item in MapTile.MapRange(MapTile.VecToCube(Pos), PlayerSight, Map.Size))
		{
			SightAstar.Start(Pos, item, Map.MapObject);
			SightAstar.HiddenWall = true;
			SightAstar.InGameSight = true;
			SightAstar.Update(Map.MapObject);
			if (SightAstar.NowNode != null && SightAstar.NowNode.Count() - 1 <= PlayerSight)
			{
				Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.SightOn();
				if (FieldSystem.instance.MiniMap.MapImages[(int)item.x, (int)item.y] != null)
				{
					if (SightAstar.NowNode.Count() <= PlayerSight)
					{
						FieldSystem.instance.MiniMap.MapImages[(int)item.x, (int)item.y].SightUpdate(Way: true);
					}
					else
					{
						FieldSystem.instance.MiniMap.MapImages[(int)item.x, (int)item.y].SightUpdate(Way: false);
					}
				}
			}
			else
			{
				if (Map.MapObject[(int)item.x, (int)item.y].Info.Type is Block)
				{
					continue;
				}
				SightAstar.Start(Pos, item, Map.MapObject);
				SightAstar.HiddenWall = true;
				SightAstar.InGameSight = false;
				SightAstar.Update(Map.MapObject);
				if (SightAstar.NowNode != null && SightAstar.NowNode.Count() - 1 <= PlayerSight)
				{
					Map.MapObject[(int)item.x, (int)item.y].HexTileComponent.SightOn();
					if (FieldSystem.instance.MiniMap.MapImages[(int)item.x, (int)item.y] != null)
					{
						FieldSystem.instance.MiniMap.MapImages[(int)item.x, (int)item.y].SightUpdate(Way: false);
					}
				}
			}
		}
	}

	public void FindHiddenWall()
	{
		foreach (Vector2 item in MapTile.MapRange(MapTile.VecToCube(PlayerPos), 2, Map.Size))
		{
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is HiddenWall && Map.EventTileList[i].Pos == item)
				{
					Map.EventTileList[i].HexTileComponent.HiddenWallOpen();
				}
			}
		}
		SightView(PlayerPos);
	}

	public void Purfication()
	{
		List<Vector2> list = MapTile.MapRange(MapTile.VecToCube(PlayerPos), 1, Map.Size);
		List<ItemBase> list2 = new List<ItemBase>();
		foreach (Vector2 item in list)
		{
			for (int i = 0; i < Map.EventTileList.Count; i++)
			{
				if (Map.EventTileList[i].Info.Type is Monster && Map.EventTileList[i].Pos == item)
				{
					Map.MapObject[(int)item.x, (int)item.y].Info.Type = new Road();
					MonsterTileDelete(Map.EventTileList[i].Pos);
					list2.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Battle));
					if (Map.StageData.BattleSoulStoneNum != 0)
					{
						list2.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, Map.StageData.BattleSoulStoneNum));
					}
					break;
				}
				if (Map.EventTileList[i].TileEventObject != null && Map.EventTileList[i].Pos == item && (Map.EventTileList[i].Info.Type is BlockEvent || Map.EventTileList[i].Info.Type is ItemEvent) && Map.EventTileList[i].TileEventObject.Monster)
				{
					Map.EventTileList[i].TileEventObject.MonsterEvent.MonsterEnd();
					list2.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, Map.StageData.BattleSoulStoneNum));
					break;
				}
			}
		}
		if (list2.Count != 0)
		{
			InventoryManager.Reward(list2);
		}
	}

	public void FogoutSanc()
	{
		for (int i = 0; i < Map.MapObject.GetLength(0); i++)
		{
			for (int j = 0; j < Map.MapObject.GetLength(1); j++)
			{
				Map.MapObject[i, j].HexTileComponent.SightOn();
			}
		}
	}

	public void Fogout(bool fasttrip)
	{
		for (int i = 0; i < Map.MapObject.GetLength(0); i++)
		{
			for (int j = 0; j < Map.MapObject.GetLength(1); j++)
			{
				if (fasttrip)
				{
					Map.MapObject[i, j].HexTileComponent.SightOn();
				}
				else if (Map.MapObject[i, j].Info.Type is HiddenWall)
				{
					(Map.MapObject[i, j].Info.Type as HiddenWall).IsView = true;
				}
				if (FieldSystem.instance.MiniMap.MapImages[i, j] != null && FieldSystem.instance.MiniMap.MapImages[i, j].MyTile != null)
				{
					FieldSystem.instance.MiniMap.MapImages[i, j].SightUpdate(Way: true, !fasttrip);
					FieldSystem.instance.MiniMap.TeleportMap.MapImages[i, j].SightUpdate(Way: true, !fasttrip);
				}
			}
		}
	}

	public void FogOn()
	{
		FieldSystem.instance.MiniMap.init(Map);
	}

	public void CheatChack()
	{
		if (Input.GetKey(KeyCode.Return))
		{
			PlayData.CheatChat = "";
		}
		string inputString = Input.inputString;
		for (int i = 0; i < inputString.Length; i++)
		{
			char c = inputString[i];
			if (c == "\n"[0] || c == "\r"[0])
			{
				PlayData.CheatChat = "";
			}
			else
			{
				PlayData.CheatChat += c;
			}
		}
		switch (PlayData.CheatChat)
		{
		case "desave":
			break;
		case "deload":
			break;
		case "supersupersuper":
			CheatEnabled();
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			break;
		case "dlcticket":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC, 30),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_DLC_Ticket_CasinoDLC, 30)
			});
			break;
		case "enforce":
			CheatEnabled();
			UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: false);
			break;
		case "mastersdmap":
			CheatEnabled();
			FieldSystem.instance.GoMasterSDMap();
			break;
		case "story":
			CheatEnabled();
			FieldSystem.instance.GoTrueend_ClockTower();
			break;
		case "lonewolf":
			CheatEnabled();
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[23]);
			}
			break;
		case "roulette":
			CheatEnabled();
			new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SmallBarrierMachine),
				ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_GasMask),
				ItemBase.GetItem(GDEItemKeys.Item_Active_PotLid)
			};
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_RouletteUI, AddressableLoadManager.ManageType.Battle).GetComponent<UI_MiniGame_Roulette>().Init();
			break;
		case "fogout":
			CheatEnabled();
			Fogout(fasttrip: true);
			break;
		case "fogon":
			CheatEnabled();
			FogOn();
			break;
		case "master":
			CheatEnabled();
			FieldSystem.instance.NowMap.MapName = "MasterMap";
			break;
		case "carrot":
		{
			CheatEnabled();
			DeliciousCarrot deliciousCarrot = new DeliciousCarrot();
			deliciousCarrot.MyItem = new Item_Passive();
			deliciousCarrot.MyItem.itemkey = "qweqwe";
			deliciousCarrot.EnableItem();
			break;
		}
		case "fogwayout":
			CheatEnabled();
			{
				foreach (Vector2 item2 in MapTile.MapRange(MapTile.VecToCube(PlayerPos), 30, Map.Size))
				{
					SightAstar.Start(PlayerPos, item2, Map.MapObject);
					SightAstar.HiddenWall = true;
					SightAstar.Update(Map.MapObject);
					if (SightAstar.NowNode != null && SightAstar.NowNode.Count() - 1 <= 30)
					{
						Map.MapObject[(int)item2.x, (int)item2.y].HexTileComponent.SightOn();
						if (FieldSystem.instance.MiniMap.MapImages[(int)item2.x, (int)item2.y] != null)
						{
							FieldSystem.instance.MiniMap.MapImages[(int)item2.x, (int)item2.y].SightUpdate(Way: true);
						}
					}
				}
				break;
			}
		case "playtest":
			Time.timeScale = 2f;
			break;
		case "battlefield":
			CheatEnabled();
			FieldSystem.instance.BattleStart_MapEnemy(StageData.BattleMap.Key, Map.MapObject[(int)PlayerPos.x, (int)PlayerPos.y].Info.Cursed);
			break;
		case "battletest":
			CheatEnabled();
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TestQueue), StageData.BattleMap.Key, NomalBattle: false);
			break;
		case "battledefeat":
			CheatEnabled();
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LBossFirst_OnlyDefeatQueue), StageData.BattleMap.Key, NomalBattle: false);
			break;
		case "fastrun":
			CheatEnabled();
			Player.GetComponent<PlayerController>().FastRun();
			break;
		case "peace":
			CheatEnabled();
			peacemode = !peacemode;
			break;
		case "fly":
			CheatEnabled();
			Player.GetComponent<PlayerController>().Fly();
			break;
		case "arkreturn":
			CheatEnabled();
			SaveManager.NowData.TutorialEnd = true;
			SaveManager.savemanager.Save();
			FieldSystem.instance.NextStage();
			break;
		case "startani":
			CheatEnabled();
			StartCoroutine(StartAni());
			break;
		case "getkey":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 10) });
			break;
		case "restart":
			CheatEnabled();
			StageInit(GDEItemKeys.Stage_Stage1_2);
			break;
		case "crimson":
			CheatEnabled();
			StageInit(GDEItemKeys.Stage_Stage_Crimson);
			break;
		case "tiledebug":
			CheatEnabled();
			Map.DebugSet();
			break;
		case "eventtest":
		{
			CheatEnabled();
			GameObject obj2 = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_RandomEventMainUI, AddressableLoadManager.ManageType.None);
			obj2.GetComponent<RandomEventUI>().EventInit(GDEItemKeys.RandomEvent_RE_EatingKnowledge);
			obj2.transform.SetParent(FieldSystem.instance.RandomEventUITrans);
			break;
		}
		case "stageevent":
		{
			CheatEnabled();
			List<string> list16 = new List<string>();
			foreach (GDERandomEventData randomEvent in instance.Map.StageData.RandomEventList)
			{
				list16.Add(randomEvent.Key);
			}
			FieldEventSelect.FieldEventSelectOpen(list16, null, null, IsDebug: true);
			break;
		}
		case "allevent":
		{
			CheatEnabled();
			List<string> dataKeys4 = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.RandomEvent, out dataKeys4);
			FieldEventSelect.FieldEventSelectOpen(dataKeys4, null, null, IsDebug: true);
			break;
		}
		case "allitem":
			CheatEnabled();
			ItemCheck();
			break;
		case "allenforce":
		{
			CheatEnabled();
			List<Skill_Extended> list15 = new List<Skill_Extended>();
			List<string> dataKeys3 = new List<string>();
			UI_Enforce component = UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SkillExtended, out dataKeys3);
			foreach (string item3 in dataKeys3)
			{
				GDESkillExtendedData gDESkillExtendedData = new GDESkillExtendedData(item3);
				if (gDESkillExtendedData.Drop)
				{
					list15.Add(Skill_Extended.DataToExtended(gDESkillExtendedData));
				}
			}
			for (int num7 = 0; num7 < list15.Count; num7++)
			{
				EnforceButton component2 = UnityEngine.Object.Instantiate(component.EnforceButton, component.DebugAlign).GetComponent<EnforceButton>();
				component2.MainExtended = list15[num7];
				if (component2.MainExtended.Data.Debuff)
				{
					component2.Weak = true;
				}
				component2.MainUI = component;
				component2.SelectChar = null;
			}
			break;
		}
		case "cleansed":
			CheatEnabled();
			instance.Purfication();
			break;
		case "text":
			CheatEnabled();
			break;
		case "sound":
			CheatEnabled();
			MasterAudio.PlaySound("2st_field_loop");
			break;
		case "rewards":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity, 10) });
			break;
		case "strength2":
			CheatEnabled();
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_TrialofStrength2), StageData.BattleMap.Key, NomalBattle: false);
			break;
		case "strength1":
			CheatEnabled();
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_TrialofStrength), StageData.BattleMap.Key, NomalBattle: false);
			break;
		case "brave":
			CheatEnabled();
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Trial_Brave), instance.StageData.BattleMap.Key, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
			break;
		case "soulstone":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 100) });
			break;
		case "skillbook":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Public_0)) });
			break;
		case "curseitem":
		{
			CheatEnabled();
			List<ItemBase> list14 = new List<ItemBase>();
			ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: true, null));
			(item as Item_Equip).Curse = EquipCurse.NewCurse(item as Item_Equip, GDEItemKeys.CurseList_Curse_confusion);
			list14.Add(item);
			list14.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 10));
			InventoryManager.Reward(list14);
			break;
		}
		case "reward1":
		{
			CheatEnabled();
			List<ItemBase> list13 = new List<ItemBase>();
			list13.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Jar));
			list13.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Jar));
			list13.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_SmallReward));
			list13.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 10));
			InventoryManager.Reward(list13);
			break;
		}
		case "reward2":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			break;
		case "reward3":
		{
			CheatEnabled();
			List<ItemBase> list12 = new List<ItemBase>();
			for (int num6 = 0; num6 < 10; num6++)
			{
				list12.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			}
			InventoryManager.Reward(list12);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenApple));
			break;
		}
		case "reward4":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Lucy_17)),
				ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Public_7)),
				ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Public_36))
			});
			break;
		case "reward5":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare)
			});
			break;
		case "reward6":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(4, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, null))
			});
			break;
		case "gomastermap2":
			CheatEnabled();
			FieldSystem.instance.GoMasterSDMap2();
			break;
		case "entest":
			CheatEnabled();
			Debug.Log("치트");
			PlayData.TSavedata.Party[1].SkillDatas[2].SKillExtended = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SkillEn_Azar_0);
			PlayData.TSavedata.Party[0].SkillDatas[3].SKillExtended = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SkillEn_BattleStartDraw);
			break;
		case "PotionTest":
		{
			CheatEnabled();
			List<ItemTest> list10 = new List<ItemTest>();
			for (int num5 = 0; num5 < 12000; num5++)
			{
				List<ItemBase> list11 = InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll);
				if (list11.Count == 0)
				{
					Debug.Log("뽑기?\ufffd패");
					continue;
				}
				ItemBase TempPo = list11[0];
				(TempPo as Item_Scroll).Debug = true;
				if (list10.Find((ItemTest a) => a.Name == TempPo.GetName) != null)
				{
					list10.Find((ItemTest a) => a.Name == TempPo.GetName).Num++;
					continue;
				}
				ItemTest itemTest = new ItemTest();
				itemTest.Name = TempPo.GetName;
				itemTest.Num = 1;
				list10.Add(itemTest);
			}
			{
				foreach (ItemTest item4 in list10)
				{
					Debug.Log(item4.Name + " : " + item4.Num);
				}
				break;
			}
		}
		case "stage2":
		{
			CheatEnabled();
			List<ItemBase> list9 = new List<ItemBase>();
			list9.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 20));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Boss));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_Boss));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Ancient_Chest2));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Ancient_Chest2));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list9.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list9.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 1500));
			InventoryManager.Reward(list9);
			break;
		}
		case "potions":
		{
			CheatEnabled();
			List<string> dataKeys2 = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys2);
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Potions_Potion_heal),
				ItemBase.GetItem(GDEItemKeys.Item_Potions_Potion_weak),
				ItemBase.GetItem(GDEItemKeys.Item_Potions_Potion_holywater)
			});
			break;
		}
		case "scroll":
			CheatEnabled();
			new List<string>();
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse, 9));
			break;
		case "enemycast":
			CheatEnabled();
			PlayData.EnemyCastView = true;
			break;
		case "hphalf":
			CheatEnabled();
			{
				foreach (Character item5 in PlayData.TSavedata.Party)
				{
					item5.Hp /= 2;
				}
				break;
			}
		case "main":
			CheatEnabled();
			StartCoroutine(LoadManager.Ins.LoadFade("Main"));
			break;
		case "fasttest":
		{
			CheatEnabled();
			List<StageRewardAnalysis> list7 = new List<StageRewardAnalysis>();
			StageRewardAnalysis stageRewardAnalysis = new StageRewardAnalysis();
			for (int num2 = 0; num2 < 50; num2++)
			{
				list7.Add(new StageRewardAnalysis());
				List<ItemBase> list8 = new List<ItemBase>();
				for (int num3 = 0; num3 < Map.EventTileList.Count; num3++)
				{
					if (Map.EventTileList[num3].Info.Type is TileTypes.Event)
					{
						list8.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Object_S));
					}
					if (Map.EventTileList[num3].Info.Type is BlockEvent)
					{
						list8.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Object_L));
					}
					if (Map.EventTileList[num3].Info.Type is Monster)
					{
						list8.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Battle));
					}
				}
				for (int num4 = 0; num4 < list8.Count; num4++)
				{
					if (list8[num4].itemkey == GDEItemKeys.Item_Misc_Soul)
					{
						list7[num2].Soul += list8[num4].StackCount;
					}
					if (list8[num4].itemkey == GDEItemKeys.Item_Misc_Item_Key)
					{
						list7[num2].Key += list8[num4].StackCount;
					}
					if (list8[num4].itemkey == GDEItemKeys.Item_Misc_Gold)
					{
						list7[num2].Gold += list8[num4].StackCount;
					}
					if (list8[num4].itemkey == GDEItemKeys.Item_Consume_Bread)
					{
						list7[num2].Heal += list8[num4].StackCount;
					}
					if (list8[num4] is Item_Equip)
					{
						list7[num2].Equip += 1f;
					}
				}
				stageRewardAnalysis += list7[num2];
				Debug.Log(num2 + "번째루프 골드 : " + list7[num2].Gold + " ?\ufffd울 : " + list7[num2].Soul + " ?\ufffd스 : " + list7[num2].Heal + " ??: " + list7[num2].Key + " ?\ufffd비 : " + list7[num2].Equip);
			}
			stageRewardAnalysis /= 50;
			Debug.Log("총합 ?\ufffd균 : 골드 : " + stageRewardAnalysis.Gold + " ?\ufffd울 : " + stageRewardAnalysis.Soul + " ?\ufffd스 : " + stageRewardAnalysis.Heal + " ??: " + stageRewardAnalysis.Key + " ?\ufffd비 : " + stageRewardAnalysis.Equip);
			CanNextStage = true;
			break;
		}
		case "retiling":
			CheatEnabled();
			Retiling();
			break;
		case "tuto":
			CheatEnabled();
			TutorialSystem.TutorialFlag(10);
			break;
		case "boss":
			CheatEnabled();
			BossEnterFunc();
			break;
		case "money":
			CheatEnabled();
			PlayData.Gold += 1000;
			break;
		case "clear":
			CheatEnabled();
			CanNextStage = true;
			break;
		case "memory":
		{
			CheatEnabled();
			double num = (double)GC.GetTotalMemory(forceFullCollection: false) / 1048576.0;
			Debug.Log("NowMemory: " + num + " MB");
			break;
		}
		case "bloodymist":
			CheatEnabled();
			if (PlayData.TSavedata.bMist == null)
			{
				PlayData.TSavedata.bMist = new BloodyMist();
			}
			PlayData.TSavedata.bMist.IncreaseLevel();
			PlayData.TSavedata.bMist.IncreaseLevel();
			break;
		case "replica":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Equip_Replica),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_Morph)
			});
			break;
		case "eventclear":
			CheatEnabled();
			PlayData.TSavedata.RandomEvent_ChooseEvents.Clear();
			PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Clear();
			break;
		case "eventroll":
			CheatEnabled();
			PlayData.TSavedata.ReRollCount += 500;
			Debug.Log("리롤");
			break;
		case "cleaboss":
			CheatEnabled();
			CanNextStage = true;
			break;
		case "mapfadein":
			CheatEnabled();
			FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_In());
			break;
		case "mapfadeout":
			CheatEnabled();
			FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out());
			break;
		case "skip2":
			CheatEnabled();
			break;
		case "passivecopy":
			CheatEnabled();
			PlayData.TSavedata.Passive_Itembase.Add(null);
			break;
		case "equipget":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Equip_SweetPotato),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_SweetPotato_0),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_SweetPotato_1),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_FoxOrb),
				ItemBase.GetItem(GDEItemKeys.Item_Equip_FoxOrb_0),
				ItemBase.GetItem(GDEItemKeys.Item_Passive_EndlessSoul)
			});
			break;
		case "dlcget":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Consume_DLC_Ticket_SwimDLC, 10) });
			break;
		case "getpassive":
			CheatEnabled();
			InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch, 45) });
			break;
		case "save":
			CheatEnabled();
			SaveManager.savemanager.ProgressOneSaveDebug();
			break;
		case "load":
			CheatEnabled();
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_DebugLoad, AddressableLoadManager.ManageType.Battle);
			break;
		case "getskill":
			CheatEnabled();
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Lucy_27);
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Lucy_28);
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Lucy_29);
			ChildClear.Clear(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign);
			{
				foreach (string lucySkill in PlayData.TSavedata.LucySkills)
				{
					GameObject obj = UnityEngine.Object.Instantiate(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillBtn);
					obj.transform.SetParent(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign);
					Misc.UIInit(obj);
					obj.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
				}
				break;
			}
		case "sethope":
			CheatEnabled();
			SaveManager.NowData.GameOptions.CasualMode = !SaveManager.NowData.GameOptions.CasualMode;
			Debug.Log("?\ufffd망모드 치트 : " + SaveManager.NowData.GameOptions.CasualMode);
			break;
		case "countup":
			CheatEnabled();
			PlayData.TSavedata.AnvilCount += 1000;
			PlayData.TSavedata.ReRollCount += 1000;
			Debug.Log("Count Up");
			break;
		case "storymode":
			CheatEnabled();
			PlayData.TSavedata.NowPlayMode = EPlayMode.StoryMode;
			break;
		case "zxc":
		{
			CheatEnabled();
			List<IP_BattleEndField> list6 = new List<IP_BattleEndField>();
			if (PlayData.TSavedata.bMist != null)
			{
				list6.Add(PlayData.TSavedata.bMist);
			}
			Debug.Log(list6.Count);
			break;
		}
		case "change":
			CheatEnabled();
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_AllRandom)
			{
				(PlayData.TSavedata.SpRule as SR_AllRandom).BattleEndOutBattle();
			}
			break;
		case "endingskip2":
			CheatEnabled();
			PlayData.TSavedata.NowPlayMode = EPlayMode.StoryMode;
			FieldSystem.instance.GoMasterSDMap3();
			break;
		case "endingskip1":
			CheatEnabled();
			FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter(99);
			break;
		case "endingskip3":
			CheatEnabled();
			FieldSystem.instance.GoMonoMap1();
			break;
		case "lucyallskill":
		{
			CheatEnabled();
			List<GDESkillData> list2 = new List<GDESkillData>();
			List<string> dataKeys = new List<string>();
			GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Skill, out dataKeys);
			list2.Clear();
			List<string> list3 = new List<string>();
			list3.AddRange(dataKeys);
			foreach (string item6 in list3)
			{
				if (item6 != "")
				{
					GDESkillData gDESkillData = new GDESkillData(item6);
					gDESkillData.KeyID = gDESkillData.Key;
					list2.Add(gDESkillData);
				}
			}
			List<Skill> list4 = new List<Skill>();
			foreach (GDESkillData item7 in list2)
			{
				if (item7.Category != null)
				{
					if (item7.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item7.User == "LucyDraw")
					{
						list4.Add(Skill.TempSkill(item7.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
					}
					else if (item7.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item7.User == "LucyDraw3")
					{
						list4.Add(Skill.TempSkill(item7.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
					}
					else if (item7.Category.Key == GDEItemKeys.SkillCategory_LucySkill)
					{
						list4.Insert(0, Skill.TempSkill(item7.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
					}
				}
			}
			List<Skill> list5 = new List<Skill>();
			foreach (Skill item8 in list4)
			{
				list5.Add(Skill.TempSkill(item8.MySkill.KeyID, PlayData.BattleLucy, PlayData.TempBattleTeam));
			}
			PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_SkillBookLucy);
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list5, Debug_SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
			break;
		}
		case "getrareskill":
		{
			CheatEnabled();
			List<Skill> list = new List<Skill>();
			List<BattleAlly> battleallys = PlayData.Battleallys;
			BattleTeam tempBattleTeam = PlayData.TempBattleTeam;
			for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
			{
				foreach (GDESkillData mySkill in PlayData.GetMySkills(PlayData.TSavedata.Party[j].KeyData, Rare: true))
				{
					if (mySkill != null)
					{
						list.Add(Skill.TempSkill(mySkill.KeyID, battleallys[j], tempBattleTeam));
					}
				}
			}
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, delegate(SkillButton v)
			{
				v.Myskill.Master.Info.UseSoulStone(v.Myskill);
				UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
			}, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
			break;
		}
		}
	}

	public void Debug_SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}

	public void BossEnterFunc()
	{
		StartCoroutine(BossEnter());
	}

	public void CheatEnabled()
	{
		PlayData.CheatChat = "";
	}

	public void DemoClear()
	{
	}

	public void ItemCheck()
	{
		InventoryManager component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_AllItemViewUI, AddressableLoadManager.ManageType.Stage).GetComponent<InventoryManager>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Active, out dataKeys);
		List<string> dataKeys2 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Consume, out dataKeys2);
		List<string> dataKeys3 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Equip, out dataKeys3);
		List<string> dataKeys4 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Misc, out dataKeys4);
		List<string> dataKeys5 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Passive, out dataKeys5);
		List<string> dataKeys6 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys6);
		List<string> dataKeys7 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out dataKeys7);
		List<ItemBase> list = new List<ItemBase>();
		foreach (string item in dataKeys)
		{
			list.Add(ItemBase.GetItem(item));
		}
		foreach (string item2 in dataKeys2)
		{
			list.Add(ItemBase.GetItem(item2));
		}
		List<ItemBase> list2 = new List<ItemBase>();
		foreach (string item3 in dataKeys3)
		{
			if (!CharacterSkinData.SwimDLCItemKeyList.Contains(item3))
			{
				list2.Add(ItemBase.GetItem(item3));
			}
		}
		list2.Sort(new DebugScript.ClassComparer());
		list.AddRange(list2);
		foreach (string item4 in dataKeys4)
		{
			list.Add(ItemBase.GetItem(item4));
		}
		foreach (string item5 in dataKeys5)
		{
			if (!CharacterSkinData.SwimDLCItemKeyList.Contains(item5))
			{
				list.Add(ItemBase.GetItem(item5));
			}
		}
		foreach (string item6 in dataKeys6)
		{
			list.Add(ItemBase.GetItem(item6));
		}
		foreach (string item7 in dataKeys7)
		{
			list.Add(ItemBase.GetItem(item7));
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].GetOff || list[i] is Item_Skill)
			{
				list.RemoveAt(i);
				i--;
			}
			if (list[i] is Item_Potions)
			{
				(list[i] as Item_Potions).Debug = true;
			}
			if (list[i] is Item_Scroll)
			{
				(list[i] as Item_Scroll).Debug = true;
			}
		}
		list.Add(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Public_0)));
		list.Add(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Lucy_0)));
		component.CreateInven(list);
	}
}
