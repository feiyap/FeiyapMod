using System.Collections.Generic;
using UnityEngine;

public class Standing3D : MonoBehaviour
{
	public static Standing3D Inst;

	public List<DialogueStandingObject> Standings = new List<DialogueStandingObject>();

	public SmoothMoveWorld MainCameraPerantObject_SMove;

	public GameObject MainCameraPerantObject;

	public DialogueStandingObject NowCloseStandingObject;

	public List<Transform> StandingPositions = new List<Transform>();

	public GameObject StandingObject;

	public Vector3 CamOriginPos;

	public Quaternion CamOriginRot;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		CamOriginPos = MainCameraPerantObject.GetComponentInChildren<Camera>().transform.position;
		CamOriginRot = MainCameraPerantObject.GetComponentInChildren<Camera>().transform.rotation;
		MainCameraPerantObject_SMove.SavePos = CamOriginPos;
		MainCameraPerantObject_SMove.SaveQuater = CamOriginRot;
		StandingInit();
	}

	public void StandingInit()
	{
		Standings.Clear();
		foreach (Transform standingPosition in StandingPositions)
		{
			Standings.Add(Object.Instantiate(StandingObject, standingPosition.transform).GetComponent<DialogueStandingObject>());
		}
	}
}
