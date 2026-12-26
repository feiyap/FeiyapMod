using System.Collections;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using UnityEngine;

public class RE_ShiranuiEvent : RandomEventBaseScript
{
	private MiniBossObject m;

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
		else
		{
			ChangeDesc(MyUI.MainEventData.EventDetails, buttonoff: false);
		}
	}

	public override void UseButton1()
	{
		if (SaveManager.NowData.storydata.IsMonkQuestPlaying && !PlayData.TSavedata.CantStoryAndAchievethisrun)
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
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		yield return new WaitForSeconds(1f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsShiranuiStory = true;
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			PlayData.IsSkip = false;
			BattleStart();
			Object.Destroy(StorySound);
			Object.Destroy(MainDialogue.gameObject);
		});
		MyUI.gameObject.SetActive(value: false);
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
	}

	private void BattleStart()
	{
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
		FieldSystem.instance.BattleAfterDelegate = AfterBattle;
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Shiranui_Queue), GDEItemKeys.BattleMaps_BattleMap_Beach, NomalBattle: true);
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
	}

	private void AfterBattle()
	{
		FieldSystem.DelayInput(Co_AfterBattle());
	}

	private IEnumerator Co_AfterBattle()
	{
		yield return new WaitForSeconds(1f);
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		Dialogue MainDialogue = null;
		MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MainDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>("Assets/Dialogical/Dialogues/Story_DLC_2.asset", AddressableLoadManager.ManageType.EachStage);
		bool soundFade = false;
		MainDialogue.DialogueEnd.RemoveAllListeners();
		MainDialogue.DialogueEnd.AddListener(delegate
		{
			Object.Destroy(StorySound);
			Object.Destroy(MainDialogue.gameObject);
			PlayData.IsSkip = false;
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Equip_Shiranui_SwimDLC));
			UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Shiranui_SwimDLC, codeunlock: false);
			PlayData.TSavedata.IsShiranuiStory = false;
			soundFade = true;
		});
		m.BossClear = true;
		SaveManager.NowData.storydata.MonkQuestClear = true;
		yield return new WaitUntil(() => soundFade);
		yield return new WaitForSeconds(4f);
		MyUI.Delete();
		yield return new WaitForSeconds(1f);
		MasterAudio.PlaySound("2st_field_loop");
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 1f, 0.5f);
	}

	private IEnumerator Co_OnlyEvent()
	{
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		yield return new WaitForSeconds(1f);
		EventDisable();
		MyUI.Delete();
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Shiranui_Queue), GDEItemKeys.BattleMaps_BattleMap_Beach, NomalBattle: true);
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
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
