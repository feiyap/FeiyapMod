using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_OrthographicSize : DialogueEvent
{
	[SerializeField]
	public float Size = 5f;

	[SerializeField]
	public float Time;

	[SerializeField]
	public bool NoWait;

	public override string returnName()
	{
		return "2D 평면 카메라 시야각 : " + Size + "속도," + Time;
	}

	public override IEnumerator EventOn()
	{
		DOTween.To(() => FieldSystem.instance.NowMap.OrthographicSize, delegate(float x)
		{
			FieldSystem.instance.NowMap.OrthographicSize = x;
		}, Size, Time);
		DOTween.To(() => FieldSystem.instance.MainCamera.orthographicSize, delegate(float x)
		{
			FieldSystem.instance.MainCamera.orthographicSize = x;
		}, Size, Time);
		if (!NoWait)
		{
			yield return new WaitForSecondsRealtime(Time);
		}
	}
}
