using System.Collections;
using UnityEngine;

public class Story4Script : MonoBehaviour
{
	public int StoryP;

	public GameObject Story_0;

	public GameObject Root;

	public GameObject Story_1;

	public GameObject Story_2;

	public GameObject Story_3;

	public MapChange Story_4_1Map;

	private void Start()
	{
		UIManager.inst.CallSkipNotice(2f);
	}

	private void Update()
	{
		if (StoryP == 1)
		{
			Story_0.SetActive(value: false);
			Story_1.SetActive(value: false);
			Story_2.SetActive(value: true);
			Story_3.SetActive(value: false);
		}
		else if (StoryP == 2)
		{
			Story_1.SetActive(value: false);
			Story_3.SetActive(value: true);
		}
		else if (StoryP == 3)
		{
			Story_0.SetActive(value: false);
			Story_1.SetActive(value: false);
			Story_2.SetActive(value: false);
			Story_3.SetActive(value: false);
		}
	}

	public void StoryPPlus()
	{
		StoryP++;
	}

	public void StoryEnd()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			UIManager.inst.StartCoroutine(StoryEndLoop());
		}
	}

	public IEnumerator StoryEndLoop()
	{
		PlayData.IsSkip = false;
		UIManager.FieldUIOff();
		yield return new WaitForSecondsRealtime(4f);
		base.gameObject.SetActive(value: false);
		SaveManager.DeleteOneSave();
		PlayData.TSavedata = new TempSaveData();
		SaveManager.savemanager.TempSave = new TempSaveData();
		UIManager.DestroyAllUI();
		UIManager.InstantiateActive(UIManager.inst.GameOverUI).GetComponent<LoopScript>().EndingRestart_FirstKingDown();
		PlayData.GameEndInit(SaveDelete: false);
		UIManager.inst.ForceFadeIn();
	}
}
