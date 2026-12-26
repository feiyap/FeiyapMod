using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AnyKey : MonoBehaviour
{
	public Animator Ani;

	private bool flag2;

	public EventSounds es;

	private bool padFlag;

	private void Start()
	{
	}

	private void Update()
	{
		padFlag = Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton2) || Input.GetKeyDown(KeyCode.JoystickButton3);
		if (Input.anyKey || padFlag)
		{
			if (!Ani.GetBool("FirstEnd"))
			{
				Ani.SetBool("FirstEnd", value: true);
				base.enabled = false;
			}
			else if (!flag2 && SaveManager.NowData.storydata.MainStoryProgress != 2)
			{
				End();
			}
		}
	}

	public void End()
	{
		flag2 = true;
		es.enabled = false;
		StartCoroutine(StartFlag());
	}

	public IEnumerator StartFlag()
	{
		LoadManager.Ins.ScreenFade.Fade = true;
		yield return new WaitForSeconds(1f);
		StartCoroutine(LoadManager.Ins.LoadFade("Main"));
		yield return null;
	}
}
