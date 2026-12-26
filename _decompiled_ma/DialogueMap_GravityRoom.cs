using System.Collections;
using Dialogical;
using UnityEngine;

public class DialogueMap_GravityRoom : DialogueMap
{
	public DialogueTree DialogueEnd;

	public bool IsDoorEnd;

	public bool IsColumnEnd;

	public bool IsWallEnd;

	public bool End;

	public override void Start()
	{
		DialogueSceneMain.Inst.MainMap = this;
		DialogueSceneMain.Inst.IsClick = true;
		CameraOffsetUp = 17f;
		CameraOffsetDown = 11f;
		CameraOffsetLeft = -8.5f;
		CameraOffsetRight = 6.5f;
		CameraMoveSpeed = 0.4f;
		base.Start();
	}

	private void Update()
	{
		if (IsDoorEnd && IsColumnEnd && IsWallEnd && !End)
		{
			End = true;
			DialogueSceneMain.Inst.IsClick = true;
			ObjectsEnableOff();
			ObjectsColliderOff();
			StartCoroutine(DialogueEndCo());
		}
	}

	private IEnumerator DialogueEndCo()
	{
		yield return new WaitForSeconds(1f);
		GetComponent<Dialogue>().tree = DialogueEnd;
		GetComponent<Dialogue>().Activate();
		if (DialogueSceneMain.Inst.MainMap.StandingPositions.Count == 0)
		{
			yield break;
		}
		foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
		{
			standingPosition.GetComponentInChildren<DialogueStandingObject>().Standing1.sprite = null;
			standingPosition.GetComponentInChildren<DialogueStandingObject>().Standing1Back.sprite = null;
		}
		foreach (Transform standingPosition2 in DialogueSceneMain.Inst.MainMap.StandingPositions)
		{
			standingPosition2.gameObject.SetActive(value: true);
		}
	}

	public void ObjectsEnable()
	{
		ObjectsEnableOn();
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(CamStartTr.position);
		if (DialogueSceneMain.Inst.MainMap.StandingPositions.Count != 0)
		{
			foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
			{
				standingPosition.gameObject.SetActive(value: false);
			}
		}
		StartCoroutine(DelayClickCo());
	}

	private IEnumerator DelayClickCo()
	{
		yield return new WaitForSeconds(1f);
		DialogueSceneMain.Inst.IsClick = false;
	}

	public void DoorEnd()
	{
		IsDoorEnd = true;
	}

	public void ColumnEnd()
	{
		IsColumnEnd = true;
	}

	public void WallEnd()
	{
		IsWallEnd = true;
	}
}
