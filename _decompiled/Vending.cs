using System.IO;
using UnityEngine;

public class Vending : MonoBehaviour
{
	public ArkCode arkcode;

	public bool HopeModeExit;

	public Dialogue HopemodeExitDial;

	public Dialogue HopemodeExitDial_End;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void NeedTimeMoney()
	{
		if (SaveManager.NowData.TimeMoney < 200 || SaveManager.IsUnlock("skin_3"))
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void BuyCatCustome()
	{
		SaveManager.NowData.TimeMoney -= 200;
		SaveManager.NowData.unlockList.UnlockItems.Add("skin_3");
	}

	public void arkcodeinput()
	{
		arkcode.VendingUse();
	}

	public void HopemodeExit()
	{
		if (File.Exists(SaveManager.savemanager.DataPath2_Steam))
		{
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
		}
		HopeModeExit = true;
		if (SaveManager.NowData.storydata.MainStoryProgress >= 9)
		{
			PlayData.TSavedata.NowPlayMode = EPlayMode.FreeMode;
			arkcode.SelectFreeOrStoryModeObj.SetActive(value: true);
			arkcode.SelectToStoryObj.SetActive(value: true);
			arkcode.SelectToFreeObj.SetActive(value: false);
		}
	}

	public void HopeModeObject()
	{
		if (!HopeModeExit)
		{
			HopemodeExitDial.Activate();
		}
		else
		{
			HopemodeExitDial_End.Activate();
		}
	}
}
