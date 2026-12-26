using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class JournalImage : MonoBehaviour
{
	public RecordWindow Main;

	private bool IsESC;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !IsESC)
		{
			IsESC = true;
			SelfDestroy();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY) && !IsESC)
		{
			IsESC = true;
			SelfDestroy();
			GamepadManager.LayoutStop = false;
			Main._IsOnPlaybtn = false;
			GamepadManager.IsLayoutMode = true;
		}
	}

	public void SelfDestroy()
	{
		StartCoroutine(DelayCo());
	}

	private IEnumerator DelayCo()
	{
		MasterAudio.PlaySound("ArkSystemTap");
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		StartCoroutine(UIManager.inst.FadeBlack_In());
		Main.TimelineTr.SetActive(SaveManager.NowData.RecordTimelineOn);
		Main._IsRecordImageOn = false;
		Main.IsRecordOn = false;
		if (base.gameObject != null)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
