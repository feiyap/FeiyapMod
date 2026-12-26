using System.Collections;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class RE_GrandCasino : RandomEventBaseScript
{
	private MiniBossObject m;

	private bool DLCEvent;

	private bool goldGet;

	public override void EventInit()
	{
		base.EventInit();
		m = Object.FindObjectOfType<MiniBossObject>();
	}

	public override void EventOpen()
	{
		base.EventOpen();
		if (m == null)
		{
			m = Object.FindObjectOfType<MiniBossObject>();
		}
		if (m.BossClear)
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[1], buttonoff: true);
		}
		else if (goldGet)
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: false);
			MyUI.ButtonList[0].gameObject.SetActive(value: true);
		}
		else
		{
			ChangeDesc(MyUI.MainEventData.EventDetails, buttonoff: false);
			MyUI.ButtonList[0].gameObject.SetActive(value: true);
			MyUI.ButtonList[1].gameObject.SetActive(value: false);
		}
	}

	public override void UseButton1()
	{
		if (goldGet)
		{
			Event();
			return;
		}
		MyUI.ButtonList[0].gameObject.SetActive(value: false);
		ChangeDesc(MyUI.MainEventData.OrderStrings[3], buttonoff: false);
		MyUI.ButtonList[1].gameObject.SetActive(value: true);
	}

	public override void UseButton2()
	{
		UIManager.inst.StartCoroutine(Co_Enter());
	}

	private IEnumerator Co_Enter()
	{
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 500));
		goldGet = true;
		ChangeDesc(MyUI.MainEventData.OrderStrings[2], buttonoff: true);
		MyUI.BackButton.SetActive(value: false);
		MyUI.DisableBack = true;
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		yield return new WaitForSeconds(2f);
		Event();
	}

	private void Event()
	{
		DLCEvent = SaveManager.NowData.storydata.CasinoDLCQuestOn && !SaveManager.NowData.storydata.CasinoDLCQuestClear && !PlayData.TSavedata.CantStoryAndAchievethisrun && PlayData.TSavedata.CasinoDLCTicketGet;
		if (DLCEvent)
		{
			UIManager.inst.StartCoroutine(Co_DelayQuest());
		}
		else
		{
			UIManager.inst.StartCoroutine(Co_OnlyEvent());
		}
	}

	private IEnumerator Co_DelayQuest()
	{
		MyUI.ButtonList.ForEach(delegate(Button v)
		{
			v.gameObject.SetActive(value: false);
		});
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		yield return new WaitForSeconds(1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsCasinoStory = true;
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MyUI.IgnorPause = false;
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			if (PlayData.TSavedata.IsCasinoStory)
			{
				MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Main_2.asset", AddressableLoadManager.ManageType.EachStage);
				MainDialogue.Activate();
				MainDialogue.DialogueEnd.RemoveAllListeners();
				MainDialogue.DialogueEnd.AddListener(delegate
				{
					if (PlayData.TSavedata.IsCasinoStory)
					{
						MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Main_3.asset", AddressableLoadManager.ManageType.EachStage);
						MainDialogue.Activate();
						MainDialogue.DialogueEnd.RemoveAllListeners();
						MainDialogue.DialogueEnd.AddListener(delegate
						{
							Object.Destroy(StorySound);
							Object.Destroy(MainDialogue.gameObject);
							BattleStart();
						});
					}
					else
					{
						Object.Destroy(StorySound);
						Object.Destroy(MainDialogue.gameObject);
						BattleStart();
					}
				});
			}
			else
			{
				Object.Destroy(StorySound);
				Object.Destroy(MainDialogue.gameObject);
				BattleStart();
			}
		});
		MainDialogue.Activate();
		MyUI.ButtonList[0].gameObject.SetActive(value: false);
		MyUI.gameObject.SetActive(value: false);
		UIManager.inst.CallSkipNotice(2f);
	}

	private IEnumerator Co_OnlyEvent()
	{
		yield return null;
		BattleStart();
	}

	private void BattleStart()
	{
		if (MyUI != null && MyUI.ButtonList != null)
		{
			MyUI.ButtonList.ForEach(delegate(Button v)
			{
				v.gameObject.SetActive(value: false);
			});
		}
		PlayData.IsSkip = false;
		EventDisable();
		PlayData.TSavedata.IsCasinoStory = false;
		UIManager.inst.StartCoroutine(Co_BattleStart());
	}

	private IEnumerator Co_BattleStart()
	{
		UIManager.FieldUIOn();
		yield return new WaitUntil(() => !UIManager.inst.TextDialogue.IsUseing);
		FieldSystem.instance.BattleAfterDelegate = AfterBattle;
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Casino_Queue), GDEItemKeys.BattleMaps_BattleMap_Casino, NomalBattle: true);
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
	}

	private void AfterBattle()
	{
		if (!DLCEvent)
		{
			ChangeDesc(base.Orderstrings[1], buttonoff: true);
		}
		FieldSystem.DelayInput(Co_AfterBattle());
	}

	private IEnumerator Co_AfterBattle()
	{
		m.BossAfter();
		MyUI.DisableBack = false;
		if (!DLCEvent)
		{
			MyUI.gameObject.SetActive(value: true);
			MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f);
			MasterAudio.FadeBusToVolume("3DSE", 1f, 0.5f);
			yield break;
		}
		SaveManager.NowData.storydata.CasinoDLCQuestClear = true;
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		bool dialogueEnd = false;
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Casino.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_AfterBattle.asset", AddressableLoadManager.ManageType.EachStage);
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			StageSystem.instance.CanNextStage = true;
			GameObject narhanObj = AddressableLoadManager.Instantiate("Assets/Field/Prefebs/Casino_Narhan.prefab", AddressableLoadManager.ManageType.Stage, FieldSystem.instance.Player.transform);
			narhanObj.name = "narhanObj";
			narhanObj.transform.localPosition = new Vector3(-2f, 0f, 0f);
			narhanObj.transform.rotation = Quaternion.identity;
			MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_Casino_Last.asset", AddressableLoadManager.ManageType.EachStage);
			MainDialogue.DialogueEnd.RemoveAllListeners();
			MainDialogue.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
				Object.Destroy(StorySound);
				Object.Destroy(MainDialogue.gameObject);
				Object.Destroy(narhanObj);
				dialogueEnd = true;
			});
			MainDialogue.Activate();
			UIManager.inst.CallSkipNotice();
		});
		MainDialogue.Activate();
		UIManager.inst.CallSkipNotice();
		yield return new WaitUntil(() => dialogueEnd);
		yield return new WaitForSeconds(1f);
		MyUI.Delete();
		SaveManager.savemanager.Save();
		MasterAudio.PlaySound("2st_field_loop");
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 1f, 0.5f);
	}

	public override bool SpacialApp()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 4)
		{
			return true;
		}
		return false;
	}
}
