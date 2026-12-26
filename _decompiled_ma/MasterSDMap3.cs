using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MasterSDMap3 : MonoBehaviour
{
	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public DialogueTree[] PartyTrees;

	public SkeletonDataAsset[] PartySpines;

	private FriendShipCompleteUI fc;

	public List<GameObject> TwinsTalkMarkObj = new List<GameObject>();

	private void Start()
	{
		PlayData.IsSkip = false;
		FieldSystem.instance.Player.SetActive(value: true);
		UIManager.FieldUIOn();
		SaveManager.savemanager.ProgressOneSave();
		PartyMember.ToList().ForEach(delegate(Transform v)
		{
			v.gameObject.SetActive(value: false);
		});
		for (int num = 0; num < PlayData.TSavedata.Party.Count; num++)
		{
			PartySpine(num, PlayData.TSavedata.Party[num].KeyData);
		}
		bool flag = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.Incapacitated)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			if (item2.Incapacitated)
			{
				item2.Incapacitated = false;
			}
			item2.HealHP(99);
		}
	}

	public void CollisionActive()
	{
		UIManager.inst.StartCoroutine(MasterStoryStart());
	}

	public void MasterBattle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1), GDEItemKeys.BattleMaps_BattleMap_LastBattle, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfterDel;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	private IEnumerator MasterStoryStart()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.GoMasterFinal3DMap_2();
	}

	private void BattleAfterDel()
	{
	}

	public void NormalEdStart()
	{
		UIManager.inst.StartCoroutine(Co_NormalEndingStart());
	}

	private IEnumerator Co_NormalEndingStart()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.Player.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		AddressableLoadManager.Instantiate("Assets/Map/LucyMainStory/MainFinal/NomalEnding/CutScene_NomalEnding_CraditOnly.prefab", AddressableLoadManager.ManageType.Stage, UIManager.inst.FadeUp.transform);
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.Destroy(base.gameObject);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
	}

	private void LoseBattle()
	{
		UIManager.inst.StartCoroutine(Co_LoseBattle());
	}

	private IEnumerator Co_LoseBattle()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		Action completionCallback = delegate
		{
			MasterAudio.StopBus("BattleBGM");
			MasterAudio.StopBus("StoryBGM");
		};
		Action completionCallback2 = delegate
		{
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("StoryBGM");
		};
		MasterAudio.FadeBusToVolume("BattleBGM", 0f, 1f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("BGM", 0f, 1f, completionCallback2, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.FadeBusToVolume("Ambi", 0f, 1f, null, willStopAfterFade: true, willResetVolumeAfterFade: true);
		yield return new WaitForSeconds(0.5f);
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		if (!SaveManager.NowData.GameOptions.CasualMode)
		{
			UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ResultUI, AddressableLoadManager.ManageType.EachStage);
			PlayData.TSavedata.IsResult = false;
			yield return new WaitUntil(() => PlayData.TSavedata.IsResult);
			UIManager.inst.UIcameraAni.Rebind();
			UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		}
		UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().Init();
		SceneManager.LoadScene("Field");
	}

	public void PartySpine(int Num, string KeyData)
	{
		SkeletonDataAsset skeletonDataAsset = null;
		DialogueTree tree = null;
		PartyMember[Num].gameObject.SetActive(value: false);
		bool flag = false;
		if (KeyData == GDEItemKeys.Character_Azar)
		{
			skeletonDataAsset = null;
		}
		else if (KeyData == GDEItemKeys.Character_ShadowPriest)
		{
			skeletonDataAsset = PartySpines[0];
			tree = PartyTrees[0];
		}
		else if (KeyData == GDEItemKeys.Character_Hein)
		{
			skeletonDataAsset = PartySpines[1];
			tree = PartyTrees[1];
		}
		else if (KeyData == GDEItemKeys.Character_Queen)
		{
			skeletonDataAsset = PartySpines[2];
			tree = PartyTrees[2];
		}
		else if (KeyData == GDEItemKeys.Character_Prime)
		{
			skeletonDataAsset = PartySpines[3];
			tree = PartyTrees[3];
		}
		else if (KeyData == GDEItemKeys.Character_Joey)
		{
			skeletonDataAsset = PartySpines[4];
			tree = PartyTrees[4];
		}
		else if (KeyData == GDEItemKeys.Character_Mement)
		{
			skeletonDataAsset = PartySpines[5];
			tree = PartyTrees[5];
		}
		else if (KeyData == GDEItemKeys.Character_Lian)
		{
			skeletonDataAsset = PartySpines[6];
			tree = PartyTrees[6];
		}
		else if (KeyData == GDEItemKeys.Character_MissChain)
		{
			skeletonDataAsset = PartySpines[7];
			tree = PartyTrees[7];
		}
		else if (KeyData == GDEItemKeys.Character_Control)
		{
			skeletonDataAsset = PartySpines[8];
			tree = PartyTrees[8];
		}
		else if (KeyData == GDEItemKeys.Character_Phoenix)
		{
			skeletonDataAsset = null;
		}
		else if (KeyData == GDEItemKeys.Character_Priest)
		{
			skeletonDataAsset = PartySpines[10];
			tree = PartyTrees[10];
		}
		else if (KeyData == GDEItemKeys.Character_SilverStein)
		{
			skeletonDataAsset = PartySpines[11];
			tree = PartyTrees[11];
		}
		else if (KeyData == GDEItemKeys.Character_Sizz)
		{
			skeletonDataAsset = PartySpines[12];
			tree = PartyTrees[12];
		}
		else if (KeyData == GDEItemKeys.Character_Trisha)
		{
			skeletonDataAsset = PartySpines[13];
			tree = PartyTrees[13];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Red)
		{
			skeletonDataAsset = PartySpines[14];
			tree = PartyTrees[14];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Blue)
		{
			skeletonDataAsset = PartySpines[15];
			tree = PartyTrees[15];
		}
		else if (KeyData == GDEItemKeys.Character_Ilya)
		{
			skeletonDataAsset = PartySpines[16];
			tree = PartyTrees[16];
		}
		else if (KeyData == GDEItemKeys.Character_Leryn)
		{
			skeletonDataAsset = PartySpines[17];
			tree = PartyTrees[17];
			if (SaveManager.NowData.statistics.GetCharData(KeyData).FriendshipLV < 3 || !SaveManager.NowData.statistics.GetCharData(KeyData).IsCrimsonDialogue)
			{
				flag = true;
			}
		}
		else if (KeyData == GDEItemKeys.Character_Momori)
		{
			skeletonDataAsset = PartySpines[18];
			tree = PartyTrees[18];
		}
		if (skeletonDataAsset == null)
		{
			PartyMember[Num].gameObject.SetActive(value: false);
			return;
		}
		PartyMember_SK[Num].skeletonDataAsset = skeletonDataAsset;
		PartyMember_SK[Num].Initialize(overwrite: true);
		PartyMember_SK[Num].loop = true;
		if (CheckCrimsonDialogue(KeyData))
		{
			PartyMember_Dial[Num].ParameterStr = new GDECharacterData(KeyData).name;
			string path = "Assets/Dialogical/Dialogues/NeedMoreFriendShip.asset";
			if (flag)
			{
				path = "Assets/Dialogical/Dialogues/FS_NeedMoreFriendShip_Leryn.asset";
			}
			PartyMember_Dial[Num].tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.Stage);
			PartyMember_Dial[Num].DialogueEnd.RemoveAllListeners();
		}
		else
		{
			PartyMember_Dial[Num].tree = tree;
			PartyMember_Dial[Num].DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
			});
			if (KeyData == GDEItemKeys.Character_TW_Blue || KeyData == GDEItemKeys.Character_TW_Red)
			{
				Statistics_Character sc = SaveManager.NowData.statistics.GetCharData(GDEItemKeys.Character_TW_Red);
				if (sc.FriendshipLV == 3 && sc.IsCrimsonDialogue)
				{
					TwinsTalkMarkObj.ForEach(delegate(GameObject v)
					{
						v.SetActive(value: true);
					});
				}
				PartyMember_Dial[Num].DialogueEnd.AddListener(delegate
				{
					if (sc.FriendshipLV == 3 && sc.IsCrimsonDialogue)
					{
						fc = UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).GetComponent<FriendShipCompleteUI>();
						fc.MaxLevel(GDEItemKeys.Character_TW_Red);
						UIManager.inst.StartCoroutine(Co_DelayFriendShipComplete());
					}
				});
			}
		}
		PartyMember[Num].gameObject.SetActive(value: true);
	}

	private IEnumerator Co_DelayFriendShipComplete()
	{
		yield return new WaitUntil(() => fc == null);
		fc = UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).GetComponent<FriendShipCompleteUI>();
		fc.MaxLevel(GDEItemKeys.Character_TW_Blue);
		TwinsTalkMarkObj.ForEach(delegate(GameObject v)
		{
			v.SetActive(value: false);
		});
	}

	public bool CheckCrimsonDialogue(string KeyData)
	{
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
		bool result = false;
		if (charData.FriendshipLV < 3)
		{
			result = true;
		}
		if (!charData.IsCrimsonDialogue)
		{
			result = true;
		}
		return result;
	}

	public void CallSkipNotice()
	{
		UIManager.inst.CallSkipNotice(1f);
	}
}
