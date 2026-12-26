using System;
using System.Collections;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class EventBattle_TrialofTime : PassiveBase, IP_BattleEnd, IP_BattleStart_UIOnBefore
{
	private bool flag;

	private float TimeDelta;

	private GameObject MyUI;

	private Text MyText;

	public override void Init()
	{
		base.Init();
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		BattleSystem.DelayInput(UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TrialStartUI, AddressableLoadManager.ManageType.Battle).GetComponent<TrialStartUI>().Init(this));
		if (PlayData.TSavedata.Timer != 600f)
		{
			PlayData.TSavedata.Timer = SetTimer();
		}
		if (PlayData.TSavedata.TrialofTimeDifficulty == 1)
		{
			PlayData.TSavedata.Timer *= 0.8f;
		}
		if (SaveManager.Difficalty == 0)
		{
			PlayData.TSavedata.Timer *= 1.3f;
		}
		TimeDelta = PlayData.TSavedata.Timer;
		PlayData.TSavedata.Timer.ToString("mm:ss:ff");
		TimeSpan timeSpan = TimeSpan.FromSeconds(PlayData.TSavedata.Timer);
		LoadUI();
		if (PlayData.TSavedata.Timer > 0f)
		{
			MyText.text = $"{timeSpan.Minutes:00}:{timeSpan.Seconds:00}:{timeSpan.Milliseconds / 10:00}";
		}
		else
		{
			MyText.text = "00:00:00";
		}
	}

	private void LoadUI()
	{
		MyUI = UnityEngine.Object.Instantiate(Resources.Load("Prefebs/TrialOfTime") as GameObject, BattleSystem.instance.TrialAlign.transform);
		MyText = MyUI.GetComponentInChildren<Text>();
	}

	public void BattleEnd()
	{
		BattleSystem.DelayInput(TrialEnd());
	}

	private IEnumerator TrialEnd()
	{
		yield return new WaitForSeconds(1f);
		if (TimeDelta > 0f)
		{
			if (PlayData.TSavedata.TrialofTimeDifficulty == 0)
			{
				InventoryManager.Reward(ItemBase.GetItem(PlayData.TSavedata.TrialofTimetier2reward));
			}
			else if (PlayData.TSavedata.TrialofTimeDifficulty == 1)
			{
				InventoryManager.Reward(ItemBase.GetItem(PlayData.TSavedata.TrialofTimetier1reward));
			}
		}
		yield return new WaitForSeconds(0.1f);
		PlayData.TSavedata.TrialofTimeDifficulty = -1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (PlayData.TSavedata.TrialofTimeDifficulty != -1 && BattleSystem.instance.Particles.Count == 0 && !PauseWindow.IsOn && !BattleSystem.instance.BattleEndBool && MyText != null && (!BattleSystem.instance.EnemyCheck || UIManager.NowActiveUI != null) && (!(UIManager.NowActiveUI == null) || BattleSystem.instance.ActWindow.CanAnyMove))
		{
			PlayData.TSavedata.Timer -= Time.deltaTime;
			TimeDelta = PlayData.TSavedata.Timer;
			PlayData.TSavedata.Timer.ToString("mm:ss:ff");
			TimeSpan timeSpan = TimeSpan.FromSeconds(PlayData.TSavedata.Timer);
			if (PlayData.TSavedata.Timer > 0f)
			{
				MyText.text = $"{timeSpan.Minutes:00}:{timeSpan.Seconds:00}:{timeSpan.Milliseconds / 10:00}";
			}
			else
			{
				MyText.text = "00:00:00";
			}
		}
	}

	private float SetTimer()
	{
		float result = 601f;
		if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Garden_Midboss)
		{
			result = 30f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_MBoss_0)
		{
			result = 40f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_Witch)
		{
			result = 100f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_Golem)
		{
			result = 95f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_DorchiX)
		{
			result = 190f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_Joker)
		{
			result = 85f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_MBoss2_0)
		{
			result = 75f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Shiranui_Queue)
		{
			result = 190f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Casino_Queue)
		{
			result = 190f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_MainBoss_Luby)
		{
			result = 140f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_BombClown)
		{
			result = 140f;
		}
		else if (BattleSystem.instance.MainQueueData.Key == GDEItemKeys.EnemyQueue_Queue_S2_TimeEater)
		{
			result = 140f;
		}
		return result;
	}
}
