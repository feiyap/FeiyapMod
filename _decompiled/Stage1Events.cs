using System;
using GameDataEditor;
using UnityEngine;

public class Stage1Events : BaseEventObject
{
	public Animator TimeShadeAni;

	public GameObject BossFogObject;

	public bool BossClear
	{
		get
		{
			if (Save == null)
			{
				return false;
			}
			return Save.BossClear;
		}
		set
		{
			Save.BossClear = value;
		}
	}

	public bool GetedTimeShade
	{
		get
		{
			if (Save == null)
			{
				return false;
			}
			return Save.GetedTimeShade;
		}
		set
		{
			Save.GetedTimeShade = value;
		}
	}

	public Boss_TimeShadeObjectSave Save
	{
		get
		{
			return MainSaveData as Boss_TimeShadeObjectSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void GetTImeShadeOff()
	{
		TimeShadeAni.enabled = false;
	}

	public void Boss()
	{
		FieldSystem instance = FieldSystem.instance;
		instance.BattleAfterDelegate = (FieldSystem.BattleAfterDel)Delegate.Combine(instance.BattleAfterDelegate, new FieldSystem.BattleAfterDel(BossAfter));
		StageSystem.instance.BossEnterFunc();
	}

	public void BossAfter()
	{
		BossFogObject.SetActive(value: false);
		BossClear = true;
	}

	public void Reward()
	{
		InventoryManager.Reward(GDEItemKeys.Reward_Ancient_Chest0);
		MyEventObj.Useless();
	}

	public void GetTimeShade()
	{
		GetedTimeShade = true;
		TimeShadeAni.SetBool("Off", value: true);
	}

	public void FixedUpdate()
	{
		if (BossClear)
		{
			BossFogObject.SetActive(value: false);
		}
		if (GetedTimeShade)
		{
			TimeShadeAni.SetBool("Off", value: true);
		}
	}

	public override void Init()
	{
		Save = new Boss_TimeShadeObjectSave();
		base.Init();
	}

	public void Clearboss()
	{
		StageSystem.instance.CanNextStage = true;
	}

	public void BossTutorial()
	{
		TutorialSystem.TutorialFlag(20);
	}
}
