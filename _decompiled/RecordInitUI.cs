using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class RecordInitUI : UI
{
	public GameObject StoryReplayV2Obj;

	private bool Once;

	private bool IsActive;

	private IEnumerator DelayCo()
	{
		yield return new WaitForSeconds(1.4f);
		UIManager.inst.UIcameraAni.Play("UI_ArkSystem");
		yield return new WaitForSeconds(0.6f);
		IsActive = true;
		UIManager.InstantiateActive(StoryReplayV2Obj);
		yield return new WaitForSeconds(0.4f);
		Object.Destroy(base.gameObject);
	}

	public override void Start()
	{
		StartCoroutine("DelayCo");
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.Player.SetActive(value: false);
		MasterAudio.FadeBusToVolume("Ambi", 1f, 0f);
		base.Start();
	}

	public void Init()
	{
		InstantiateInsp();
	}

	private void Update()
	{
		if (!Once && Input.anyKeyDown)
		{
			Once = true;
			GetComponent<CanvasGroup>().interactable = false;
			GetComponent<CanvasGroup>().blocksRaycasts = false;
			GetComponent<Animator>().speed = 0f;
			StopCoroutine("DelayCo");
			StartCoroutine("OnDelayCo");
		}
	}

	private IEnumerator OnDelayCo()
	{
		UIManager.inst.UIcameraAni.Play("UI_ArkSystem");
		if (!IsActive)
		{
			UIManager.InstantiateActive(StoryReplayV2Obj);
		}
		yield return new WaitForSeconds(0.4f);
		Object.Destroy(base.gameObject);
	}
}
