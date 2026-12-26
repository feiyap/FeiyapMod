using System;
using System.Collections;
using GameDataEditor;
using UnityEngine;

public class MiniBossObject : BaseEventObject
{
	public GameObject BossFogObject;

	public GameObject Mainspriteob;

	private bool crimson;

	public bool BossClear
	{
		get
		{
			return Save.BossClear;
		}
		set
		{
			Save.BossClear = value;
		}
	}

	public MiniBoss_TimeShadeObjectSave Save
	{
		get
		{
			return MainSaveData as MiniBoss_TimeShadeObjectSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void Boss()
	{
		FieldSystem instance = FieldSystem.instance;
		instance.BattleAfterDelegate = (FieldSystem.BattleAfterDel)Delegate.Combine(instance.BattleAfterDelegate, new FieldSystem.BattleAfterDel(BossAfter));
		StageSystem.instance.BossEnterFunc();
	}

	public void BossAfter()
	{
		BossClear = true;
		BossFogObject.SetActive(value: false);
	}

	public void GoCamp()
	{
		FieldSystem.instance.StartCoroutine(_Camp());
	}

	public IEnumerator _Camp()
	{
		yield return UIManager.inst.FadeBlack_Out();
		FieldSystem.instance.NextStage();
		yield return UIManager.inst.FadeBlack_In();
		yield return null;
	}

	public void BossTuto()
	{
		TutorialSystem.TutorialFlag(20);
	}

	public void Update()
	{
		if (BossClear)
		{
			BossFogObject.SetActive(value: false);
		}
		if (!crimson && Mainspriteob != null && StageSystem.instance != null && StageSystem.instance.Map != null && StageSystem.instance.Map.StageData != null && StageSystem.instance.Map.StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
		{
			Mainspriteob.SetActive(value: false);
			crimson = true;
		}
		float num = Vector3.Distance(FieldSystem.instance.Player.transform.position, base.transform.position);
		if (num <= 9.4f)
		{
			FieldSystem.instance.MapCamUpdateStop = false;
			FieldSystem.instance.NowMap.Pos = Vector3.Lerp(new Vector3(0f, 5.16f, -2.5f), new Vector3(0f, 2f, 0f), num / 9.4f);
			FieldSystem.instance.NowMap.Angle = Vector3.Lerp(new Vector3(-45f, 0f, 0f), new Vector3(-15f, 0f, 0f), num / 9.4f);
		}
	}

	public override void Init()
	{
		Save = new MiniBoss_TimeShadeObjectSave();
		if (!crimson && Mainspriteob != null && StageSystem.instance != null && StageSystem.instance.Map != null && StageSystem.instance.Map.StageData != null && StageSystem.instance.Map.StageData.Key == GDEItemKeys.Stage_Stage_Crimson)
		{
			crimson = true;
		}
		if (crimson && PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is Story_AzarSolo)
		{
			BossClear = true;
		}
		base.Init();
	}
}
