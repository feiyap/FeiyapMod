using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class RE_TheInquisition : RandomEventBaseScript
{
	public override bool SpacialApp()
	{
		if (SaveManager.NowData.storydata.JohanQuestClear)
		{
			return true;
		}
		return false;
	}

	public override void UseButton1()
	{
		if (PlayData.TSavedata.BossClear)
		{
			ChangeDesc(MainData.OrderStrings[1], buttonoff: true);
			EventDisable();
		}
		else if (SaveManager.NowData.storydata.JohanQuestProgress == 1)
		{
			UIManager.inst.StartCoroutine(Co_DelayQuest());
		}
		else
		{
			OnlyEvent();
		}
	}

	private IEnumerator Co_DelayQuest()
	{
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f);
		MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab", AddressableLoadManager.ManageType.EachStage);
		PlayData.TSavedata.IsJohanQuest = true;
		PlayData.TSavedata.TheInquisition = true;
		Dialogue component = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/Dialogue_JohanQuest.prefab", AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
		MyUI.IgnorPause = false;
		component.DialogueEnd.RemoveAllListeners();
		component.DialogueEnd.AddListener(delegate
		{
			SaveManager.NowData.storydata.JohanQuestProgress = 2;
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Equip_Torch_FanaticBoss));
			MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f);
			EventDisable();
			MyUI.Delete();
		});
		component.Activate();
		UIManager.inst.CallSkipNotice(1.5f);
	}

	private void OnlyEvent()
	{
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		PlayData.TSavedata.TheInquisition = true;
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Equip_Torch_FanaticBoss));
		EventDisable();
	}
}
