using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class Dorchi_Quest : MonoBehaviour
{
	public bool End;

	public QuestDialogue[] Quest;

	private Dialogue EndDialogue;

	public Dialogue LastQuest;

	public Dialogue BattleEndDial;

	public SkeletonAnimation SkAni;

	public GameObject DeadSprite;

	public GameObject Shadow;

	private void Start()
	{
		base.gameObject.SetActive(value: false);
		if (SaveManager.NowData.TryNum >= 4)
		{
			if (SaveManager.NowData.Quest_Dorchi == 0 && PlayData.TSavedata.StageNum == 0)
			{
				base.gameObject.SetActive(value: true);
			}
			if (SaveManager.NowData.Quest_Dorchi == 1 && PlayData.TSavedata.StageNum == 2)
			{
				base.gameObject.SetActive(value: true);
			}
			if (SaveManager.NowData.Quest_Dorchi == 2 && PlayData.TSavedata.StageNum == 4)
			{
				base.gameObject.SetActive(value: true);
				SkAni.AnimationName = "stand2";
			}
			if (SaveManager.NowData.Quest_Dorchi == 3 && PlayData.TSavedata.StageNum == 5)
			{
				base.gameObject.SetActive(value: true);
			}
		}
	}

	private void Update()
	{
	}

	public void Active()
	{
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.EventUnder.transform);
		if (End)
		{
			EndDialogue.Activate();
			return;
		}
		if (PlayData.TSavedata.StageNum == 0 && SaveManager.NowData.Quest_Dorchi == 0 && !End)
		{
			Quest[0].Main.Activate();
			EndDialogue = Quest[0].End;
		}
		if (PlayData.TSavedata.StageNum == 2 && SaveManager.NowData.Quest_Dorchi == 1 && !End)
		{
			Quest[1].Main.Activate();
			EndDialogue = Quest[1].End;
		}
		if (PlayData.TSavedata.StageNum == 4 && SaveManager.NowData.Quest_Dorchi == 2 && !End)
		{
			Quest[2].Main.Activate();
			EndDialogue = Quest[2].End;
		}
		if (PlayData.TSavedata.StageNum == 5 && SaveManager.NowData.Quest_Dorchi == 3 && !End)
		{
			LastQuest.Activate();
		}
	}

	public void Quest1Need()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Bread) <= 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void EndEnable1()
	{
		End = true;
		SaveManager.NowData.Quest_Dorchi = 1;
	}

	public void BreadUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Bread, 1);
	}

	public void Quest2Need()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) < 2)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void EndEnable2()
	{
		End = true;
		SaveManager.NowData.Quest_Dorchi = 2;
	}

	public void KeyUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 2);
	}

	public void GetApple()
	{
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenApple));
	}

	public void QuestSunCape()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Equip_SunCape) <= 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void QuestCrescentCape()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Equip_CrescentCape) <= 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void QuestHerbs()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Consume_Herb) <= 0)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void EndEnable3()
	{
		End = true;
		SaveManager.NowData.Quest_Dorchi = 3;
	}

	public void sunCapeUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Equip_SunCape, 1);
	}

	public void CrescentCapeUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Equip_CrescentCape, 1);
	}

	public void HerbUse()
	{
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Consume_Herb, 2);
	}

	public void Battle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_Dorchi_EventBattle), GDEItemKeys.BattleMaps_BattleMap_Snow, NomalBattle: false, Curse: false, "Noreward");
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfter;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	public void BattleAfter()
	{
		MasterAudio.StopBus("BGM");
		SkAni.gameObject.SetActive(value: false);
		DeadSprite.SetActive(value: true);
		BattleEndDial.Activate();
	}

	public void DeadEffect()
	{
		Shadow.SetActive(value: false);
		_2dxFX_BurnFX bufnfx = DeadSprite.GetComponent<_2dxFX_BurnFX>();
		DOTween.To(() => bufnfx.Destroyed, delegate(float x)
		{
			bufnfx.Destroyed = x;
		}, 1f, 1.5f);
		SaveManager.NowData.Quest_Dorchi = 4;
		SaveManager.NowData.unlockList.UnlockBoss.Add(GDEItemKeys.EnemyQueue_Queue_DorchiX);
		SaveManager.savemanager.Save();
	}

	public void FieldBGMOn()
	{
		FieldSystem.FieldBGMOn();
		base.gameObject.SetActive(value: false);
	}
}
