using System;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;

public class StoryReplayV2 : UI
{
	public TextMeshProUGUI Timetext;

	private int NowOpenIndex = -1;

	public List<TextMeshProUGUI> TitleList;

	public GameObject SelectEffect;

	public List<GameObject> WindowList;

	public ArkCode ArkMap;

	public GameObject SoundGroup;

	private bool First = true;

	public override void Delete()
	{
		if (WindowList[4].GetComponent<MainStoryReplay>().IsStart || WindowList[0].GetComponent<RecordWindow>().FixIndex != -1 || WindowList[0].GetComponent<RecordWindow>().isExpend || WindowList[1].GetComponent<DictionaryWindow>().FixIndex != -1 || WindowList[4].GetComponent<MainStoryReplay>().FixIndex != -1 || WindowList[5].GetComponent<FriendShipWindow>().FixIndex != -1)
		{
			return;
		}
		List<PadLayout> list = new List<PadLayout>();
		foreach (GameObject window in WindowList)
		{
			if (!(window.GetComponent<ReplayBase>() != null))
			{
				continue;
			}
			foreach (PadLayout value in window.GetComponent<ReplayBase>().Layouts.Values)
			{
				list.Add(value);
			}
		}
		GamepadManager.Remove(list);
		ArkMap.NewAlramOff();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		FieldSystem.instance.Player.SetActive(value: true);
		FieldSystem.instance.LucyRoomInit();
		UnityEngine.Object.Destroy(SoundGroup);
		base.Delete();
	}

	private new void Start()
	{
		if (!SaveManager.NowData.IsArchiveEnter)
		{
			SaveManager.NowData.IsArchiveEnter = true;
		}
		if (SaveManager.NowData.RecordTimelineOn)
		{
			TitleList[2].text = ScriptLocalization.UI_StoryReplay.ArkTitle;
			TitleList[2].transform.GetChild(0).GetComponent<SimpleTooltip>().enabled = false;
			TitleList[4].text = ScriptLocalization.UI_StoryReplay.Replay;
			TitleList[4].transform.GetChild(0).GetComponent<SimpleTooltip>().enabled = false;
		}
		if (SaveManager.savemanager._DebugMode)
		{
			TitleList[4].gameObject.SetActive(value: true);
		}
		if (PlayData.TSavedata.IsReplay)
		{
			PlayData.TSavedata.IsReplay = false;
			WindowOpen(4);
		}
		else
		{
			WindowOpen(0);
		}
		SoundGroup.transform.SetParent(FieldSystem.instance.transform);
		if (UIManager.inst.TextDialogue.gameObject.activeSelf)
		{
			UIManager.inst.TextDialogue.gameObject.SetActive(value: false);
			UIManager.inst.TextDialogue.IsUseing = false;
		}
	}

	public void WindowOpen(int index)
	{
		if (NowOpenIndex == index || index == 1 || (!SaveManager.NowData.RecordTimelineOn && (index == 2 || index == 4)))
		{
			return;
		}
		NowOpenIndex = index;
		if (!First)
		{
			MasterAudio.PlaySound("ArkSystemTap");
		}
		First = false;
		foreach (GameObject window in WindowList)
		{
			if (!(window.GetComponent<ReplayBase>() != null) || window.GetComponent<ReplayBase>().Layouts.Count <= 0)
			{
				continue;
			}
			foreach (PadLayout value in window.GetComponent<ReplayBase>().Layouts.Values)
			{
				GamepadManager.RemoveOne(value);
			}
		}
		if (WindowList[index].GetComponent<ReplayBase>() != null)
		{
			foreach (PadLayout value2 in WindowList[index].GetComponent<ReplayBase>().Layouts.Values)
			{
				GamepadManager.Add(value2);
			}
		}
		GamepadManager.RefreshList();
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(GamepadManager.inst.GetFirstLayout(), IndexChange: true);
		}
		for (int i = 0; i < WindowList.Count; i++)
		{
			TitleList[i].color = Color.gray;
			WindowList[i].SetActive(value: false);
		}
		TitleList[index].color = Color.white;
		WindowList[index].SetActive(value: true);
		if (index == 0)
		{
			WindowList[0].GetComponent<RecordWindow>().FixIndex = -1;
		}
		if (index == 1)
		{
			WindowList[1].GetComponent<DictionaryWindow>().FixIndex = -1;
		}
		_ = 2;
		if (index == 3)
		{
			WindowList[index].GetComponent<PasswordWindow>().ResetAni();
		}
	}

	private void Update()
	{
		Timetext.text = DateTime.Now.ToString("HH:mm:ss");
		SelectEffect.transform.DOMoveX(TitleList[NowOpenIndex].transform.position.x, 0.1f);
		if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
		{
			CategoryFlipLeft();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
		{
			CategoryFlipRight();
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
	}

	public void ESC()
	{
		if (WindowList[4].GetComponent<MainStoryReplay>().IsStart)
		{
			return;
		}
		foreach (GameObject window in WindowList)
		{
			if (!(window.GetComponent<ReplayBase>() != null) || window.GetComponent<ReplayBase>().Layouts.Count <= 0)
			{
				continue;
			}
			foreach (PadLayout value in window.GetComponent<ReplayBase>().Layouts.Values)
			{
				GamepadManager.RemoveOne(value);
			}
		}
		GamepadManager.RefreshList();
		ArkMap.NewAlramOff();
		FieldSystem.instance.MainCamera.clearFlags = CameraClearFlags.Color;
		UIManager.inst.UIcameraAni.Play("UIDefult");
		FieldSystem.instance.Player.SetActive(value: true);
		FieldSystem.instance.GetComponent<PlayerStop>().enabled = false;
		FieldSystem.instance.LucyRoomInit();
		AddressableLoadManager.UnloadAddressableData(AddressableLoadManager.ManageType.StoryRecord);
		StopAllCoroutines();
		FieldSystem.instance.StartCoroutine(FieldSystem.instance.EffectDelaysCo());
		if (UIManager.inst.TextDialogue.gameObject.activeSelf)
		{
			UIManager.inst.TextDialogue.gameObject.SetActive(value: false);
			UIManager.inst.TextDialogue.IsUseing = false;
		}
		UnityEngine.Object.Destroy(SoundGroup);
		SelfDestroy();
	}

	private void CategoryFlipLeft()
	{
		int num = NowOpenIndex - 1;
		if (num < 0)
		{
			num = WindowList.Count - 1;
		}
		if (num == 1)
		{
			num--;
		}
		if (!SaveManager.NowData.RecordTimelineOn && (num == 2 || num == 4))
		{
			NowOpenIndex--;
			CategoryFlipLeft();
		}
		else
		{
			WindowOpen(num);
		}
	}

	private void CategoryFlipRight()
	{
		int num = NowOpenIndex + 1;
		if (num > WindowList.Count - 1)
		{
			num = 0;
		}
		if (num == 1)
		{
			num++;
		}
		if (!SaveManager.NowData.RecordTimelineOn && (num == 2 || num == 4))
		{
			NowOpenIndex++;
			CategoryFlipRight();
		}
		else
		{
			WindowOpen(num);
		}
	}
}
