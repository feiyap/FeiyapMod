using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using UnityEngine;

public class Camp : BaseEventObject
{
	public HopeStatue hopeStatue;

	public List<Transform> PartyPos;

	public List<Transform> LucyPos;

	public GameObject ObjectLight_Main;

	public DLight Light1;

	public DLight Light2;

	public List<GameObject> EnableObjects;

	public Animator CampAni;

	public Transform CameraPos;

	public StageMapChange CampEffect;

	public StageMapChange OriginalEffect;

	public CampUI UIObject;

	public GameObject CampUIObject;

	public GDECharacterData NewParty;

	public GameObject Vending;

	public GameObject SaveObject;

	public GameObject HuzUnlock;

	public GameObject CampColl;

	public GameObject Crimson;

	public GameObject CrimsonHiddenSound;

	public GameObject Story4Azar;

	public RedWall CrimsonWall;

	public GameObject MainStory6EventObj;

	public GameObject MainStory6_PhoenixCampObj;

	public Dialogue MainStory6_PhoenixDialogue;

	public List<DialogueTree> MainStory6_PhoenixDialogueTrees;

	public DialogueTree MainStory6_PhoenixDialogueEnd;

	public List<GameObject> PhoenixSpineObj;

	public List<GameObject> PhoenixPaintingObj;

	public GameObject PhoenixTalkMark;

	private bool PheonixEnable;

	public bool IsMasterMap;

	public GameObject UseNecklaceObj;

	public GameObject MasterMapPortal;

	public GameObject Special_Store;

	public Dialogue MemoryDialogue;

	private GameObject LucyMain;

	public IEnumerator DialCo;

	public bool AddParty
	{
		get
		{
			return Save.AddParty;
		}
		set
		{
			Save.AddParty = value;
		}
	}

	public bool Healed
	{
		get
		{
			return Save.Healed;
		}
		set
		{
			Save.Healed = value;
		}
	}

	public bool CampEnd
	{
		get
		{
			return Save.CampEnd;
		}
		set
		{
			Save.CampEnd = value;
		}
	}

	public bool SweetPotato
	{
		get
		{
			return Save.SweetPotato;
		}
		set
		{
			Save.SweetPotato = value;
		}
	}

	public bool PartyAdded
	{
		get
		{
			return Save.PartyAdded;
		}
		set
		{
			Save.PartyAdded = value;
		}
	}

	public bool Identify
	{
		get
		{
			return Save.Identify;
		}
		set
		{
			Save.Identify = value;
		}
	}

	public bool EnableCamp
	{
		get
		{
			return Save.EnableCamp;
		}
		set
		{
			Save.EnableCamp = value;
		}
	}

	public bool Enforce
	{
		get
		{
			return Save.Enforce;
		}
		set
		{
			Save.Enforce = value;
		}
	}

	public bool BMist
	{
		get
		{
			return Save.BMist;
		}
		set
		{
			Save.BMist = value;
		}
	}

	public CampSave Save
	{
		get
		{
			return MainSaveData as CampSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public bool CrimsonOpen
	{
		get
		{
			return Save.CrimsonOpen;
		}
		set
		{
			Save.CrimsonOpen = value;
		}
	}

	public bool CasualPartyAdd
	{
		get
		{
			return Save.CasualPartyAdd;
		}
		set
		{
			Save.CasualPartyAdd = value;
		}
	}

	public bool FriendShip
	{
		get
		{
			return Save.FriendShip;
		}
		set
		{
			Save.FriendShip = value;
		}
	}

	public override void Init()
	{
		Save = new CampSave();
		base.Init();
	}

	private void Start()
	{
		if (UIObject == null)
		{
			EnableCamp = false;
		}
		if (PlayData.TSavedata.StageNum == 3)
		{
			CampColl.SetActive(value: false);
			Crimson.SetActive(value: true);
			if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_RWEnterItem) >= 1)
			{
				CrimsonHiddenSound.SetActive(value: true);
			}
			else
			{
				CrimsonHiddenSound.SetActive(value: false);
			}
		}
		else if (CampColl != null)
		{
			CampColl.SetActive(value: true);
			Crimson.SetActive(value: false);
		}
		if (Story4Azar != null)
		{
			Story4Azar.SetActive(value: false);
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo)
			{
				Story4Azar.SetActive(value: true);
				CrimsonHiddenSound.SetActive(value: true);
			}
		}
		if (PlayData.TSavedata.StageNum == 1 || SaveManager.NowData.unlockList.UnlockCharacter.Find((string a) => a == GDEItemKeys.Character_Queen) != null || Misc.RandomPer(100, 33))
		{
			HuzUnlock.SetActive(value: false);
		}
		MasterAudio.PlaySound("CampAmbi");
		if (Save.CampEnd)
		{
			foreach (GameObject enableObject in EnableObjects)
			{
				enableObject.SetActive(value: true);
			}
			ObjectLight_Main.SetActive(value: true);
			Light1.gameObject.SetActive(value: true);
			Light2.gameObject.SetActive(value: true);
		}
		int stageNum = PlayData.TSavedata.StageNum;
		Statistics_Character sc = SaveManager.NowData.statistics.GetCharData("Phoenix");
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8 && (PlayData.TSavedata.SpRule == null || string.IsNullOrEmpty(PlayData.TSavedata.SpRule.Key)) && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			if (stageNum == 1 || stageNum == 2 || stageNum == 4 || stageNum == 5)
			{
				PheonixEnable = true;
				PhoenixTalkMark?.SetActive(value: false);
				PlayData.TSavedata.MainStory6PhoenixLevelup = false;
				bool flag = false;
				bool MaxFlag = false;
				MainStory6_PhoenixDialogue.tree = MainStory6_PhoenixDialogueEnd;
				switch (stageNum)
				{
				case 1:
					PhoenixSpineObj.ForEach(delegate(GameObject a)
					{
						a.SetActive(value: true);
					});
					PhoenixPaintingObj.ForEach(delegate(GameObject a)
					{
						a.SetActive(value: false);
					});
					if (sc.FriendshipLV >= 0)
					{
						MainStory6_PhoenixDialogue.tree = MainStory6_PhoenixDialogueTrees[3];
						MainStory6_PhoenixCampObj.GetComponent<EventObject>().TargetEvent.AddListener(delegate
						{
							SkipOn();
						});
						if (sc.FriendshipLV == 0)
						{
							flag = true;
						}
					}
					break;
				case 2:
					if (sc.FriendshipLV >= 1)
					{
						MainStory6_PhoenixDialogue.tree = MainStory6_PhoenixDialogueTrees[0];
						if (sc.FriendshipLV == 1)
						{
							flag = true;
							PhoenixTalkMark?.SetActive(value: true);
						}
					}
					break;
				case 4:
					if (sc.FriendshipLV >= 2)
					{
						MainStory6_PhoenixDialogue.tree = MainStory6_PhoenixDialogueTrees[1];
						if (sc.FriendshipLV == 2)
						{
							flag = true;
							PhoenixTalkMark?.SetActive(value: true);
						}
					}
					break;
				case 5:
					PhoenixSpineObj.ForEach(delegate(GameObject a)
					{
						a.SetActive(value: true);
					});
					PhoenixPaintingObj.ForEach(delegate(GameObject a)
					{
						a.SetActive(value: false);
					});
					if (sc.FriendshipLV >= 3)
					{
						MainStory6_PhoenixDialogue.tree = MainStory6_PhoenixDialogueTrees[2];
						if (sc.FriendshipLV == 3)
						{
							flag = true;
							MaxFlag = true;
							PhoenixTalkMark?.SetActive(value: true);
						}
					}
					break;
				}
				if (flag)
				{
					PhoenixTalkMark?.SetActive(value: true);
					MainStory6_PhoenixDialogue.DialogueEnd.AddListener(delegate
					{
						if (PlayData.TSavedata.MainStory6PhoenixLevelup)
						{
							if (MaxFlag)
							{
								UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.EachStage).GetComponent<FriendShipCompleteUI>().MaxLevel("Phoenix");
							}
							else
							{
								UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.EachStage).GetComponent<FriendShipCompleteUI>().Init(sc, null);
							}
							PhoenixTalkMark?.SetActive(value: false);
							PlayData.TSavedata.MainStory6PhoenixLevelup = false;
						}
					});
				}
			}
			else
			{
				PheonixEnable = false;
			}
		}
		else
		{
			PheonixEnable = false;
		}
		MainStory6_PhoenixCampObj.SetActive(PheonixEnable);
		MainStory6_PhoenixDialogue.DialogueEnd.AddListener(delegate
		{
			PlayData.IsSkip = false;
		});
		if (UseNecklaceObj != null)
		{
			UseNecklaceObj.SetActive(PheonixEnable);
		}
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			MainStory6_PhoenixCampObj.SetActive(value: false);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.SpRule == null && UseNecklaceObj != null)
		{
			UseNecklaceObj.SetActive(value: true);
		}
		if (Special_Store != null && PlayData.TSavedata.StageNum == 3 && !string.IsNullOrEmpty(PlayData.SpalcialRule) && PlayData.TSavedata.SpRule.OpenSpecialStore)
		{
			Special_Store.SetActive(value: true);
		}
		if (MasterMapPortal != null && PlayData.TSavedata.UseNecklaceOn)
		{
			MasterMapPortal.SetActive(value: true);
		}
	}

	private void SkipOn()
	{
		UIManager.inst.CallSkipNotice(0.5f);
	}

	public void OnDestroy()
	{
	}

	private void Update()
	{
		if (EnableCamp)
		{
			FieldSystem.instance.CamStop = true;
			FieldSystem.instance.MainCamSmooth.Move(CameraPos.position);
			FieldSystem.instance.MainCamSmooth.Rotate(CameraPos.rotation);
			CampEffect.UpdateCam(FieldSystem.instance);
		}
		else
		{
			FieldSystem.instance.CamStop = false;
		}
		if (CrimsonWall != null && Save.CrimsonOpen && !CrimsonWall.on)
		{
			CrimsonWall.Off();
		}
	}

	public void CampEnable()
	{
		if (!CampEnd)
		{
			GetComponent<EventObject>().Useless();
			StartCoroutine(_CampEnable());
			MainStory6_PhoenixCampObj.SetActive(value: false);
		}
		else
		{
			AfterEnable();
		}
	}

	public void AfterEnable()
	{
		UIObject = UIManager.InstantiateActive(CampUIObject).GetComponent<CampUI>();
		UIObject.Init(this);
	}

	public void CampTutorial()
	{
		TutorialSystem.TutorialFlag(13);
	}

	public void SaveTutorial()
	{
		TutorialSystem.TutorialFlag(17);
	}

	public IEnumerator _CampEnable()
	{
		OriginalEffect = FieldSystem.instance.NowMap;
		UIManager.inst.ForceFadeOut();
		yield return new WaitForSecondsRealtime(0.5f);
		EnableCamp = true;
		FieldSystem.instance.Player.SetActive(value: false);
		CampAni.Play("CampCamera_Enter");
		foreach (GameObject enableObject in EnableObjects)
		{
			enableObject.SetActive(value: true);
		}
		ObjectLight_Main.SetActive(value: true);
		Light1.gameObject.SetActive(value: true);
		Light2.gameObject.SetActive(value: true);
		int num = Random.Range(0, 2);
		LucyMain = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Object_CampSDObject).Gameobject_Path, AddressableLoadManager.ManageType.Stage, LucyPos[num]);
		LucyMain.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		if (num == 0)
		{
			string path = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp).Sprites_Path[2];
			string path2 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp).Sprites_Path[3];
			if (SaveManager.NowData.LucySkin == "skin_3")
			{
				path = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Cat).Sprites_Path[2];
				path2 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Cat).Sprites_Path[3];
			}
			if (SaveManager.NowData.LucySkin == "Swim_Skin")
			{
				path = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_SwimSuit).Sprites_Path[2];
				path2 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_SwimSuit).Sprites_Path[3];
			}
			if (SaveManager.NowData.LucySkin == "skin_5")
			{
				path = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Uniform).Sprites_Path[2];
				path2 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Uniform).Sprites_Path[3];
			}
			if (SaveManager.NowData.LucySkin == "Casino_Skin")
			{
				path = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Casino).Sprites_Path[2];
				path2 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Casino).Sprites_Path[3];
			}
			AddressableLoadManager.LoadAsyncAction(path, AddressableLoadManager.ManageType.Stage, LucyMain.transform.Find("Char").GetComponent<SpriteRenderer>());
			AddressableLoadManager.LoadAsyncAction(path2, AddressableLoadManager.ManageType.Stage, LucyMain.transform.Find("Light").GetComponent<SpriteRenderer>());
		}
		else
		{
			string path3 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp).Sprites_Path[0];
			string path4 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp).Sprites_Path[1];
			if (SaveManager.NowData.LucySkin == "skin_3")
			{
				path3 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Cat).Sprites_Path[0];
				path4 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Cat).Sprites_Path[1];
			}
			if (SaveManager.NowData.LucySkin == "Swim_Skin")
			{
				path3 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_SwimSuit).Sprites_Path[0];
				path4 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_SwimSuit).Sprites_Path[1];
			}
			if (SaveManager.NowData.LucySkin == "skin_5")
			{
				path3 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Uniform).Sprites_Path[0];
				path4 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Uniform).Sprites_Path[1];
			}
			if (SaveManager.NowData.LucySkin == "Casino_Skin")
			{
				path3 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Casino).Sprites_Path[0];
				path4 = new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_LucyCamp_Casino).Sprites_Path[1];
			}
			AddressableLoadManager.LoadAsyncAction(path3, AddressableLoadManager.ManageType.Stage, LucyMain.transform.Find("Char").GetComponent<SpriteRenderer>());
			AddressableLoadManager.LoadAsyncAction(path4, AddressableLoadManager.ManageType.Stage, LucyMain.transform.Find("Light").GetComponent<SpriteRenderer>());
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.Party[i].GetData.CampSD_Path.Count == 0)
			{
				continue;
			}
			if (PlayData.TSavedata.Party[i].KeyData == GDEItemKeys.Character_TW_Red)
			{
				PartyPos[i].localPosition = new Vector3(2.19f, 1.2f, 0f);
			}
			if (PlayData.TSavedata.Party[i].KeyData == GDEItemKeys.Character_TW_Blue)
			{
				PartyPos[i].localPosition = new Vector3(3.41f, 0.6f, 0f);
			}
			GameObject gameObject = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Object_CampSDObject).Gameobject_Path, AddressableLoadManager.ManageType.Stage, PartyPos[i]);
			gameObject.GetComponent<CampSDObject>().Info = PlayData.TSavedata.Party[i];
			gameObject.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
			if (i <= 1)
			{
				string path5 = PlayData.TSavedata.Party[i].GetData.CampSD_Path[0];
				string path6 = PlayData.TSavedata.Party[i].GetData.CampSD_Path[1];
				if (CharacterSkinData.SkinCheck(PlayData.TSavedata.Party[i].KeyData))
				{
					GDECharacter_SkinData skinData = CharacterSkinData.GetSkinData(PlayData.TSavedata.Party[i].KeyData);
					path5 = skinData.CampSD_Path[0];
					path6 = skinData.CampSD_Path[1];
				}
				AddressableLoadManager.LoadAsyncAction(path5, AddressableLoadManager.ManageType.Stage, gameObject.transform.Find("Char").GetComponent<SpriteRenderer>());
				AddressableLoadManager.LoadAsyncAction(path6, AddressableLoadManager.ManageType.Stage, gameObject.transform.Find("Light").GetComponent<SpriteRenderer>());
				if (i == 1)
				{
					gameObject.transform.Find("Char").GetComponent<SpriteRenderer>().flipX = true;
					gameObject.transform.Find("Light").GetComponent<SpriteRenderer>().flipX = true;
				}
			}
			else
			{
				string path7 = PlayData.TSavedata.Party[i].GetData.CampSD_Path[2];
				string path8 = PlayData.TSavedata.Party[i].GetData.CampSD_Path[3];
				if (CharacterSkinData.SkinCheck(PlayData.TSavedata.Party[i].KeyData))
				{
					GDECharacter_SkinData skinData2 = CharacterSkinData.GetSkinData(PlayData.TSavedata.Party[i].KeyData);
					path7 = skinData2.CampSD_Path[2];
					path8 = skinData2.CampSD_Path[3];
				}
				AddressableLoadManager.LoadAsyncAction(path7, AddressableLoadManager.ManageType.Stage, gameObject.transform.Find("Char").GetComponent<SpriteRenderer>());
				AddressableLoadManager.LoadAsyncAction(path8, AddressableLoadManager.ManageType.Stage, gameObject.transform.Find("Light").GetComponent<SpriteRenderer>());
				if (i == 2)
				{
					gameObject.transform.Find("Char").GetComponent<SpriteRenderer>().flipX = true;
					gameObject.transform.Find("Light").GetComponent<SpriteRenderer>().flipX = true;
				}
			}
		}
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.1f));
		yield return new WaitForSecondsRealtime(0.5f);
		UIObject = UIManager.InstantiateActive(CampUIObject).GetComponent<CampUI>();
		List<GDESimpleCampDialogueData> list = new List<GDESimpleCampDialogueData>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.SimpleCampDialogue, out dataKeys);
		foreach (string item in dataKeys)
		{
			GDESimpleCampDialogueData Temp = new GDESimpleCampDialogueData(item);
			if (PlayData.TSavedata.Party.Find((Character a) => a.Name == Temp.CharA.name) != null && PlayData.TSavedata.Party.Find((Character a) => a.Name == Temp.CharB.name) != null)
			{
				list.Add(Temp);
			}
		}
		GDESimpleCampDialogueData Selected = null;
		if (PlayData.TSavedata.CampDialogueKeys != null)
		{
			foreach (string i2 in PlayData.TSavedata.CampDialogueKeys)
			{
				GDESimpleCampDialogueData gDESimpleCampDialogueData = list.Find((GDESimpleCampDialogueData a) => a.Key == i2);
				if (gDESimpleCampDialogueData != null)
				{
					list.Remove(gDESimpleCampDialogueData);
				}
			}
		}
		if (list.Count != 0)
		{
			Selected = list.Random();
		}
		if (Selected != null)
		{
			if (PlayData.TSavedata.CampDialogueKeys == null)
			{
				PlayData.TSavedata.CampDialogueKeys = new List<string>();
			}
			PlayData.TSavedata.CampDialogueKeys.Add(Selected.Key);
			DialCo = CampDialogue(Selected, PlayData.TSavedata.Party.Find((Character a) => a.Name == Selected.CharA.name), PlayData.TSavedata.Party.Find((Character a) => a.Name == Selected.CharB.name));
			StartCoroutine(DialCo);
		}
		UIObject.Init(this);
	}

	public IEnumerator CampDialogue(GDESimpleCampDialogueData Selected, Character A, Character B)
	{
		yield return new WaitForSeconds(0.1f);
		while (UIManager.NowActiveUI != null && UIManager.NowActiveUI.GetComponent<UI_BloodyMistUp>() != null)
		{
			yield return new WaitForSeconds(0.1f);
		}
		foreach (string dialogue in Selected.Dialogues)
		{
			Vector3 pos = Vector3.zero;
			Vector3 pos2 = Vector3.zero;
			bool flag = false;
			bool flag2 = false;
			foreach (Transform partyPo in PartyPos)
			{
				if (partyPo.childCount > 0)
				{
					if (A == partyPo.GetChild(0).GetComponent<CampSDObject>().Info && !flag)
					{
						pos = partyPo.position;
						flag = true;
					}
					if (B == partyPo.GetChild(0).GetComponent<CampSDObject>().Info && !flag2)
					{
						pos2 = partyPo.position;
						flag2 = true;
					}
				}
			}
			string text = (string)dialogue.Clone();
			if (text.Contains("[A]"))
			{
				text = text.Replace("[A]", "");
				yield return StartCoroutine(BattleText.InstCampText_Co(pos, text, base.transform));
			}
			else
			{
				text = text.Replace("[B]", "");
				yield return StartCoroutine(BattleText.InstCampText_Co(pos2, text, base.transform));
			}
		}
	}

	public IEnumerator _CampEnd()
	{
		CampEnd = true;
		UIObject.SelfDestroy();
		if (DialCo != null)
		{
			StopCoroutine(DialCo);
		}
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		FieldSystem.instance.NowMap = OriginalEffect;
		FieldSystem.instance.NowMap.PlayerLightOn = true;
		EnableCamp = false;
		FieldSystem.instance.Player.SetActive(value: true);
		MasterAudio.StopAllOfSound("Campfire");
		Light1.gameObject.SetActive(value: false);
		try
		{
			foreach (Transform partyPo in PartyPos)
			{
				partyPo.gameObject.SetActive(value: false);
			}
			LucyMain.SetActive(value: false);
			NewPartyadd();
			foreach (GameObject enableObject in EnableObjects)
			{
				enableObject.SetActive(value: false);
			}
		}
		catch
		{
		}
		if (PheonixEnable)
		{
			MainStory6_PhoenixCampObj.SetActive(value: true);
		}
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.MainUICanvasOff = false;
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		GetComponent<EventObject>()._Useless = false;
	}

	public void NewPartyadd()
	{
		if (NewParty != null && !PartyAdded)
		{
			PartyAdded = true;
			PlayData.TSavedata.NowMaxMemberNum++;
			FieldSystem.PartyAdd(NewParty, (PlayData.TSavedata.Party.Count >= 3) ? 2 : 0);
		}
	}

	public void NextMap()
	{
		if (SaveManager.NowData.storydata.GetStory8orBook && PlayData.TSavedata.StageNum <= 4)
		{
			FieldSystem.instance.StartCoroutine(_MasterMemory(PlayData.TSavedata.StageNum));
		}
		else
		{
			FieldSystem.DelayInput(_NextMap());
		}
	}

	public static IEnumerator _MasterMemory(int Num, bool IsCrimson = false, RedWall CrimsonWall = null)
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		MasterAudio.FadeOutAllOfSound("Campfire", 1f);
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		FieldSystem.instance.Playercontrol.Spinedata.gameObject.SetActive(value: false);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.StoryRecord);
		yield return new WaitForSecondsRealtime(2f);
		MasterAudio.StopEverything();
		UIManager.inst.CallSkipNotice(2f);
		Dialogue MainDialogue = null;
		if (Num == 1)
		{
			MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_MasterMemory_1.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
		}
		if (Num == 2)
		{
			MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_MasterMemory_2.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
		}
		if (Num == 3)
		{
			MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_MasterMemory_3.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
		}
		if (Num == 4)
		{
			MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_MasterMemory_4.prefab", AddressableLoadManager.ManageType.StoryRecord).GetComponent<Dialogue>();
		}
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			if (IsCrimson)
			{
				FieldSystem.instance.Playercontrol.Spinedata.gameObject.SetActive(value: true);
				FieldSystem.instance.StartCoroutine(CrimsonWall.redwilderenter());
			}
			else
			{
				FieldSystem.instance.ClearMap();
				FieldSystem.instance.StageStart();
			}
			SaveManager.savemanager.MainDialogue.DialogueEnd.RemoveAllListeners();
			PlayData.IsSkip = false;
			Object.Destroy(StorySound);
			Object.Destroy(MainDialogue.gameObject);
			AddressableLoadManager.UnloadAddressableData(AddressableLoadManager.ManageType.StoryRecord);
			UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		});
		MasterAudio.PlaySound("AnalogTape_Memory");
		UIManager.inst.UIcameraAni.Play("UI_VHS");
		yield return new WaitForSeconds(5f);
		UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
		MasterAudio.FadeOutAllOfSound("AnalogTape_Memory", 5f);
	}

	public static IEnumerator _NextMap()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeSquare_Out());
		MasterAudio.FadeOutAllOfSound("Campfire", 1f);
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.StageStart();
	}

	public void NextMap_Master()
	{
		FieldSystem.DelayInput(Co_NextMap_Master());
	}

	public IEnumerator _MasterMemory5()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		MasterAudio.FadeOutAllOfSound("Campfire", 1f);
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.Stage);
		yield return new WaitForSecondsRealtime(1f);
		MasterAudio.StopEverything();
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_Lucy_MasterMemory_5.prefab", AddressableLoadManager.ManageType.Stage).GetComponent<Dialogue>();
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			Object.Destroy(StorySound);
			PlayData.IsSkip = false;
			FieldSystem.instance.StartCoroutine(Co_GoMasterSDMapAfterDialogue());
			Object.Destroy(MainDialogue.gameObject);
			AddressableLoadManager.UnloadAddressableData(AddressableLoadManager.ManageType.StoryRecord);
		});
		yield return new WaitForSecondsRealtime(2f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		UIManager.inst.CallSkipNotice(2f);
	}

	private IEnumerator Co_GoMasterSDMapAfterDialogue()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.GoMasterSDMap();
		yield return new WaitForSecondsRealtime(1f);
	}

	public IEnumerator Co_NextMap_Master()
	{
		if (SaveManager.NowData.storydata.GetStory8orBook)
		{
			FieldSystem.instance.StartCoroutine(_MasterMemory5());
			yield break;
		}
		yield return StartCoroutine(UIManager.inst.FadeSquare_Out());
		MasterAudio.FadeOutAllOfSound("Campfire", 1f);
		MasterAudio.FadeOutAllOfSound("CampAmbi", 1f);
		yield return new WaitForSecondsRealtime(1f);
		FieldSystem.instance.GoMasterSDMap();
	}
}
