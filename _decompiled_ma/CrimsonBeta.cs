using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class CrimsonBeta : MonoBehaviour
{
	public int Num;

	public List<Dialogue> MainDial;

	private void Start()
	{
		if (PlayData.TSavedata.StageNum != 3)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
	}

	public void Inter()
	{
		if (Num == 0)
		{
			MainDial[0].Activate();
		}
		else if (Num == 1)
		{
			MainDial[1].Activate();
		}
		else if (Num == 2)
		{
			MainDial[2].Activate();
		}
		else if (Num == 3)
		{
			MainDial[3].Activate();
		}
	}

	public void NeedKey()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) <= 1 || PlayData.Soul <= 3)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void Use()
	{
		PlayData.Soul -= 4;
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 2);
	}

	public void Battle()
	{
		if (Num == 0)
		{
			Num++;
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_CrimsonQueue_E_0), GDEItemKeys.BattleMaps_BattleMap_Crimson, NomalBattle: false);
			MasterAudio.StopAllOfSound("CampAmbi");
			MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
		}
		else if (Num == 1)
		{
			Num++;
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_CrimsonQueue_E_1), GDEItemKeys.BattleMaps_BattleMap_Crimson, NomalBattle: false);
			MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
		}
		else if (Num == 2)
		{
			Num++;
			FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_CrimsonQueue_GunManBoss), GDEItemKeys.BattleMaps_BattleMap_Crimson, NomalBattle: false, Curse: false, "Noreward");
			MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
		}
	}

	public void End()
	{
		PlayData.TSavedata.CampAnvilPlus = true;
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 4));
		base.gameObject.SetActive(value: false);
	}
}
