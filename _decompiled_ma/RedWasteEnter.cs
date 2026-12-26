using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class RedWasteEnter : MonoBehaviour
{
	public List<Dialogue> Quests;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Activate()
	{
		Quests[0].Activate();
		Quests[1].Activate();
	}

	public void Quest1Need()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) <= 0 || PlayData.Soul < 4)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void KeyAndSoulUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
		PlayData.Soul -= 4;
	}

	public void GoCamp()
	{
		PlayData.TSavedata.StageNum = 2;
		FieldSystem.instance.ReturnArkButton();
	}
}
