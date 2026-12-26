using System.Collections;
using UnityEngine;

public class AzarOpningTalkEffect : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void GlitchEffect1()
	{
		StartCoroutine(_GlitchEffect1());
	}

	public IEnumerator _GlitchEffect1()
	{
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.1f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
	}

	public void FirstGlitch()
	{
		StartCoroutine(_FirstGlitch());
	}

	public IEnumerator _FirstGlitch()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.4f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
	}

	public void AzarOpeningBlur()
	{
		StartCoroutine(_AzarOpeningBlur());
	}

	public IEnumerator _AzarOpeningBlur()
	{
		FieldSystem.instance.CamStop = true;
		FieldSystem.instance.MainCameraAni.Play("BlurStateNone");
		yield return new WaitForFixedUpdate();
		FieldSystem.instance.MainCameraAni.Play("AzarOpeningBlur");
		yield return new WaitForSecondsRealtime(4f);
		FieldSystem.instance.MainCameraAni.Play("BlurOff");
		FieldSystem.instance.CamStop = false;
	}
}
