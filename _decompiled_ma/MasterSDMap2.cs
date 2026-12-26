using System;
using System.Collections;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MasterSDMap2 : MonoBehaviour
{
	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public DialogueTree[] PartyTrees;

	public SkeletonDataAsset[] PartySpines;

	public GameObject PhoenixNPCObj;

	private void Start()
	{
		FieldSystem.instance.Player.SetActive(value: true);
		UIManager.FieldUIOn();
		Transform[] partyMember = PartyMember;
		for (int i = 0; i < partyMember.Length; i++)
		{
			partyMember[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
		{
			PartySpine(j, PlayData.TSavedata.Party[j].KeyData);
		}
		bool flag = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.Incapacitated)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (item2.Incapacitated)
				{
					item2.Incapacitated = false;
				}
				item2.HealHP(99);
			}
		}
		PhoenixNPCObj.SetActive(PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode);
	}

	public void CollisionActive()
	{
		SaveManager.savemanager.ProgressOneSave();
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			MasterBattle();
		}
		else
		{
			MasterStoryStart();
		}
	}

	public void MasterBattle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1), GDEItemKeys.BattleMaps_BattleMap_LastBattle, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfterDel;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	public void MasterStoryStart()
	{
		FieldSystem.instance.Playercontrol.gameObject.SetActive(value: false);
		FieldSystem.instance.GoMasterFinal3DMap_LastBattleAfter();
	}

	private void BattleAfterDel()
	{
		bool flag = false;
		if (!PlayData.TSavedata.IsReplay)
		{
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (!item.GetBattleChar.IsDead)
				{
					flag = true;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (SaveManager.NowData.statistics.TrueEndingClear)
			{
				TrueEndingStart();
			}
			else
			{
				NormalEdStart();
			}
		}
		else
		{
			LoseBattle();
		}
	}

	public void NormalEdStart()
	{
		UIManager.FieldUIOff();
		UIManager.inst.StartCoroutine(Co_NormalEndingStart());
		SaveManager.TryNumPlus();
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

	public void TrueEndingStart()
	{
		UIManager.FieldUIOff();
		UIManager.inst.StartCoroutine(Co_TrueEndingStart());
		SaveManager.TryNumPlus();
	}

	private IEnumerator Co_TrueEndingStart()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		FieldSystem.instance.Player.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		AddressableLoadManager.Instantiate(UIManager.inst.AR_TrueendCreditsUI, AddressableLoadManager.ManageType.Stage, UIManager.inst.FadeUp.transform);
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
		PartyMember[Num].gameObject.SetActive(value: true);
		if (CheckCrimsonDialogue(KeyData))
		{
			PartyMember_Dial[Num].ParameterStr = new GDECharacterData(KeyData).name;
			string path = "Assets/Dialogical/Dialogues/NeedMoreFriendShip.asset";
			if (flag)
			{
				path = "Assets/Dialogical/Dialogues/FS_NeedMoreFriendShip_Leryn.asset";
			}
			PartyMember_Dial[Num].tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.Stage);
		}
		else
		{
			PartyMember_Dial[Num].tree = tree;
		}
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
}
