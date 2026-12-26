using System.Collections;
using UnityEngine;

public class Story_Zero : MonoBehaviour
{
	public Dialogue mydial;

	private UI back;

	public bool End;

	public void Active(UI backwindow)
	{
		mydial.Activate();
		back = backwindow;
	}

	public void Blurstart()
	{
		UIManager.inst.StartCoroutine(_Blur());
	}

	private IEnumerator _Blur()
	{
		yield return new WaitForSecondsRealtime(2f);
		UIManager.inst.UIcameraAni.Play("UI_Story0Blur");
		yield return new WaitForSecondsRealtime(3f);
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		back.Delete();
		yield return new WaitForSecondsRealtime(4f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
		End = true;
	}
}
