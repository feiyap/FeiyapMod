using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveObject : MonoBehaviour
{
	public EventObject MyEventObj;

	public PlayerStop Stop;

	public Dialogue Stage1;

	public Dialogue Save;

	public void Start()
	{
		if (PlayData.TSavedata.StageNum == 0)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void SaveAndQuit()
	{
		StartCoroutine(Saveandquit());
	}

	public IEnumerator Saveandquit()
	{
		Stop.enabled = true;
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		UIManager.DestroyAllUI();
		Object.Destroy(UIManager.inst.gameObject);
		MasterAudio.StopEverything();
		SaveManager.savemanager.ProgressOneSave();
		SceneManager.LoadScene("Main");
		PlayData.TSavedata = new TempSaveData();
	}

	public void Savedial()
	{
		Save.Activate();
	}
}
