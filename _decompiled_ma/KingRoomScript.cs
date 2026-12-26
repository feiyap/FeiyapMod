using System.Collections;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class KingRoomScript : MonoBehaviour
{
	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public DialogueTree[] PartyTrees;

	public SkeletonDataAsset[] PartySpines;

	public GameObject BattleObject;

	public GameObject KingRoomLucyStory2BattleEnd;

	public Dialogue Dial_LucyStory2BattleEnd;

	public GameObject KingRoomLucyStory3BattleEnd;

	public Dialogue Dial_LucyStory3BattleEnd;

	public GameObject KingRoomLucyStory5BattleEnd;

	public Dialogue Dial_LucyStory5BattleEnd;

	public GameObject NomalBattleEnd;

	public Dialogue Dial_NomalBattleEnd;

	public Collider2D Azar_dial;

	public Dialogue TempDialogue;

	private void Start()
	{
		Transform[] partyMember = PartyMember;
		for (int i = 0; i < partyMember.Length; i++)
		{
			partyMember[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
		{
			PartySpine(j, PlayData.TSavedata.Party[j].KeyData);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 7)
		{
			Azar_dial.enabled = false;
			if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_Azar) == null)
			{
				Azar_dial.gameObject.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
	}

	public void LucyStory2BattleEnd()
	{
		FieldSystem.instance.StartCoroutine(FieldSystem.instance.GoClockTower());
	}

	public void PartySpine(int Num, string KeyData)
	{
		SkeletonDataAsset skeletonDataAsset = null;
		DialogueTree tree = null;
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
			skeletonDataAsset = PartySpines[9];
			tree = PartyTrees[9];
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
		PartyMember_Dial[Num].tree = tree;
		PartyMember[Num].gameObject.SetActive(value: true);
	}

	public void Battle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_S4_King), GDEItemKeys.BattleMaps_BattleMap_King, NomalBattle: false, Curse: false, "Noreward");
		if (SaveManager.NowData.storydata.MainStoryProgress == 3 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			FieldSystem.BattleAfterDel battleAfterDelegate = LucyStory2BattleAfter;
			FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 5 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			FieldSystem.BattleAfterDel battleAfterDelegate2 = LucyStory3BattleAfter;
			FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate2;
		}
		else if (SaveManager.NowData.storydata.MainStoryProgress == 7 && !PlayData.TSavedata.CantStoryAndAchievethisrun)
		{
			FieldSystem.BattleAfterDel battleAfterDelegate3 = LucyStory5BattleAfter;
			FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate3;
		}
		else
		{
			FieldSystem.BattleAfterDel battleAfterDelegate4 = NomalBattleAfter;
			FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate4;
		}
	}

	public void NomalBattleAfter()
	{
		BattleObject.SetActive(value: false);
		NomalBattleEnd.SetActive(value: true);
		Dial_NomalBattleEnd.Activate();
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
	}

	public void LucyStory2BattleAfter()
	{
		UIManager.FieldUIOff();
		BattleObject.SetActive(value: false);
		KingRoomLucyStory2BattleEnd.SetActive(value: true);
		Dial_LucyStory2BattleEnd.Activate();
		UIManager.inst.CallSkipNotice(1f);
		if (!PlayData.TSavedata.IsReplay)
		{
			Dial_LucyStory2BattleEnd.DialogueEnd.RemoveAllListeners();
			Dial_LucyStory2BattleEnd.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
			});
			return;
		}
		Dial_LucyStory3BattleEnd.DialogueEnd.RemoveAllListeners();
		Dial_LucyStory2BattleEnd.DialogueEnd.AddListener(delegate
		{
			MasterAudio.StopEverything();
			FieldSystem.instance.ReturnToReplayUI();
		});
	}

	public void LucyStory3BattleAfter()
	{
		UIManager.FieldUIOff();
		BattleObject.SetActive(value: false);
		KingRoomLucyStory3BattleEnd.SetActive(value: true);
		Dial_LucyStory3BattleEnd.Activate();
		UIManager.inst.CallSkipNotice(4f);
		if (!PlayData.TSavedata.IsReplay)
		{
			Dial_LucyStory3BattleEnd.DialogueEnd.RemoveAllListeners();
			Dial_LucyStory3BattleEnd.DialogueEnd.AddListener(delegate
			{
				SaveManager.NowData.storydata.MainStoryProgress = 6;
				PlayData.IsSkip = false;
			});
		}
		else
		{
			Dial_LucyStory3BattleEnd.DialogueEnd.RemoveAllListeners();
			Dial_LucyStory3BattleEnd.DialogueEnd.AddListener(delegate
			{
				MasterAudio.StopEverything();
				FieldSystem.instance.ReturnToReplayUI();
			});
		}
	}

	public void LucyStory5BattleAfter()
	{
		UIManager.FieldUIOff();
		BattleObject.SetActive(value: false);
		KingRoomLucyStory5BattleEnd.SetActive(value: true);
		Dial_LucyStory5BattleEnd.Activate();
		UIManager.inst.CallSkipNotice(4f);
		if (!PlayData.TSavedata.IsReplay)
		{
			Dial_LucyStory5BattleEnd.DialogueEnd.RemoveAllListeners();
			Dial_LucyStory5BattleEnd.DialogueEnd.AddListener(delegate
			{
				StartOnlyDefeatBattle();
				PlayData.IsSkip = false;
			});
		}
		else
		{
			Dial_LucyStory5BattleEnd.DialogueEnd.RemoveAllListeners();
			Dial_LucyStory5BattleEnd.DialogueEnd.AddListener(delegate
			{
				MasterAudio.StopEverything();
				FieldSystem.instance.ReturnToReplayUI();
			});
		}
	}

	public void LucyStory5DialogueEnd()
	{
		if (!PlayData.TSavedata.IsReplay && PlayData.TSavedata.NowPlayMode != EPlayMode.FreeMode)
		{
			TempDialoguePlay();
		}
	}

	public void NomalBattleEndFunc()
	{
		UIManager.FieldUIOn();
		FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
		FieldSystem.instance.MainMiniMap.gameObject.SetActive(value: false);
		StageSystem.instance.CanNextStage = true;
	}

	public void TempDialoguePlay()
	{
		UIManager.FieldUIOff();
		MasterAudio.StopBus("BGM");
		StartCoroutine(Co_TempDialoguePlay());
	}

	private IEnumerator Co_TempDialoguePlay()
	{
		KingRoomLucyStory5BattleEnd.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		TempDialogue.gameObject.SetActive(value: true);
		if (!PlayData.TSavedata.IsReplay)
		{
			SaveManager.savemanager.TempSave = new TempSaveData();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.Save();
			SaveManager.DeleteOneSave();
			SaveManager.savemanager.TempSave.DeletedFile = true;
			TempDialogue.DialogueEnd.RemoveAllListeners();
			TempDialogue.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
			});
		}
		TempDialogue.Activate();
		yield return new WaitForSeconds(1f);
		UIManager.inst.CallSkipNotice(3f);
	}

	public void StartOnlyDefeatBattle()
	{
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(99f));
		UIManager.FieldUIOn();
		MasterAudio.StopEverything();
		KingRoomLucyStory5BattleEnd.SetActive(value: false);
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LBossFirst_OnlyDefeatQueue), GDEItemKeys.BattleMaps_BattleMap_King, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		FieldSystem.BattleAfterDel battleAfterDelegate = TempDialoguePlay;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}
}
