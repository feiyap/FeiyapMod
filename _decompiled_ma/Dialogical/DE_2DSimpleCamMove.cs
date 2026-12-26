using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Dialogical;

[Serializable]
public class DE_2DSimpleCamMove : DialogueEvent
{
	[SerializeField]
	public int CamTransformNum;

	[SerializeField]
	public float Duration;

	[SerializeField]
	public bool SettingAutoAngle;

	[SerializeField]
	public float CloseUPZPosition;

	[SerializeField]
	public bool PlayerNomalCam;

	[SerializeField]
	public Ease CamEaseMove;

	public override string returnName()
	{
		if (PlayerNomalCam)
		{
			return "(2D) 카메라 이동 : 플레이어 카메라 원위치";
		}
		return "(2D) 카메라 이동 : " + CamTransformNum;
	}

	public override IEnumerator EventOn()
	{
		try
		{
			FieldSystem.instance.MainCamera.GetComponent<SmoothMove>().enabled = false;
			if (PlayerNomalCam)
			{
				Vector3 endValue = FieldSystem.instance.CamClamp();
				FieldSystem.instance.MainCamera.transform.DOMove(endValue, Duration).SetEase(CamEaseMove);
				FieldSystem.instance.MainCamera.transform.DORotate(FieldSystem.instance.CameraAngle, Duration);
			}
			else if (SettingAutoAngle)
			{
				FieldSystem.instance.MainCamera.transform.DOMove(Vector3.Lerp(Dialogue.Instance.CutSceneCameraPos[CamTransformNum].position - FieldSystem.instance.CameraPos, Dialogue.Instance.CutSceneCameraPos[CamTransformNum].position, CloseUPZPosition), Duration).SetEase(CamEaseMove);
				FieldSystem.instance.MainCamera.transform.DORotate(FieldSystem.instance.CameraAngle, Duration);
			}
			else
			{
				FieldSystem.instance.MainCamera.transform.DOMove(Dialogue.Instance.CutSceneCameraPos[CamTransformNum].position, Duration).SetEase(CamEaseMove);
				FieldSystem.instance.MainCamera.transform.DORotateQuaternion(Dialogue.Instance.CutSceneCameraPos[CamTransformNum].rotation, Duration);
			}
		}
		catch
		{
			Debug.Log("카메라 이동 오류. 카메라 위치 설정이 되어있는지 확인하세요");
		}
		yield return new WaitForSecondsRealtime(Duration);
		if (PlayerNomalCam)
		{
			FieldSystem.instance.MainCamera.GetComponent<SmoothMove>().enabled = true;
		}
	}
}
