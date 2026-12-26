using System.Collections;
using UnityEngine;

public class Cutscene_Future : MonoBehaviour
{
	public GameObject FinObj;

	private bool On;

	private void Start()
	{
		base.transform.SetParent(UIManager.inst.FadeUp.transform);
		StartCoroutine(Co_EndCutScene());
		UIManager.inst.CallSkipNotice(1f);
	}

	private IEnumerator Co_EndCutScene()
	{
		yield return new WaitUntil(() => FinObj.activeInHierarchy);
		yield return new WaitForSeconds(7f);
		On = true;
	}

	private void Update()
	{
		if (On && (Input.anyKeyDown || GamepadManager.IsPadKeyDown))
		{
			On = false;
			GoMainMenu();
		}
	}

	public void GoMainMenu()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			SaveManager.savemanager.Save();
			SaveManager.DeleteOneSave();
			PlayData.TSavedata = new TempSaveData();
			SaveManager.savemanager.TempSave = new TempSaveData();
			PauseWindow.ReturnToMainDel();
		}
		else
		{
			FieldSystem.instance.ClearMap();
			UIManager.DestroyAllUI();
			FieldSystem.instance.ReturnToReplayUI();
		}
		PlayData.IsSkip = false;
		Object.Destroy(base.gameObject);
	}
}
