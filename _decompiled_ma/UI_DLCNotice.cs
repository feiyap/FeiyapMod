using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_DLCNotice : UI
{
	public Button ApplyBtn;

	private bool isApply;

	private new IEnumerator Start()
	{
		base.Start();
		yield return new WaitForSeconds(3f);
		ApplyBtn.interactable = true;
	}

	public void Apply()
	{
		if (!isApply)
		{
			isApply = true;
			GetComponent<CanvasGroup>().alpha = 0f;
			StartCoroutine(Co_Apply());
		}
	}

	private IEnumerator Co_Apply()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out());
		UIManager.DestroyAllUI();
		Object.Destroy(UIManager.inst.gameObject);
		MasterAudio.StopEverything();
		SaveManager.savemanager.ProgressOneSave();
		SceneManager.LoadScene("Main");
		PlayData.TSavedata = new TempSaveData();
	}

	private void Update()
	{
		if (ApplyBtn.interactable)
		{
			if (GamepadManager.IsPad)
			{
				ApplyBtn.GetComponent<ButtonHighliteV2>().OnPointerEnter(null);
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
			{
				Apply();
			}
		}
	}
}
