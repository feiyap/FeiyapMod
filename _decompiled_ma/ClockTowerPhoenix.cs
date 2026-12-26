using GameDataEditor;
using UnityEngine;

public class ClockTowerPhoenix : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void GiveMoney()
	{
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, 15));
	}

	public void GameOver()
	{
		SaveManager.DeleteOneSave();
		SaveManager.savemanager.TempSave = new TempSaveData();
		PlayData.TSavedata = new TempSaveData();
		UIManager.inst.StartCoroutine(PauseWindow.ReturnArk());
	}
}
