using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_Shake : DialogueEvent
{
	public int ShakeX;

	public int ShakeY;

	public bool IsToggle;

	public bool IsCutScene;

	public float Time;

	public bool IsWait;

	public bool IsOff;

	public override string returnName()
	{
		if (IsOff)
		{
			return "화면 흔들기 : 종료";
		}
		if (IsToggle)
		{
			return "화면 흔들기 : 무한";
		}
		return "화면 흔들기 : " + Time + "초";
	}

	public override IEnumerator EventOn()
	{
		if (IsOff)
		{
			if (IsCutScene)
			{
				UIManager.inst.TextDialogue.BG.transform.DOKill();
			}
			if (DialogueSceneMain.Inst != null)
			{
				DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Shake>().Stop();
			}
			else
			{
				Camera.main.GetComponent<Shake>().Stop();
			}
		}
		else if (IsToggle)
		{
			if (IsCutScene)
			{
				UIManager.inst.TextDialogue.BG.transform.DOShakePosition(99999f, ShakeX, ShakeY, 90f, snapping: false, fadeOut: false);
			}
			else if (DialogueSceneMain.Inst != null)
			{
				DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Shake>().ShakeEndbled(ShakeX, ShakeY);
			}
			else
			{
				Camera.main.GetComponent<Shake>().ShakeEndbled(ShakeX, ShakeY);
			}
		}
		else
		{
			if (IsCutScene)
			{
				UIManager.inst.TextDialogue.BG.transform.DOShakePosition(Time, ShakeX, ShakeY, 90f, snapping: false, fadeOut: false);
			}
			else if (DialogueSceneMain.Inst != null)
			{
				DialogueSceneMain.Inst.MainCameraPerantObject.GetComponent<Shake>().ShakeEndbled(ShakeX, ShakeY, Time);
			}
			else if (Camera.main != null)
			{
				Camera.main.GetComponent<Shake>().ShakeEndbled(ShakeX, ShakeY, Time);
			}
			if (IsWait)
			{
				yield return new WaitForSecondsRealtime(Time);
			}
		}
		yield return null;
	}
}
