using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueSceneMain : MonoBehaviour
{
	public static string LastDialogueSceneName;

	public DialogueMap MainMap;

	public GameObject StandingObject;

	public Transform MainMapTrans;

	public DialogueStandingObject NowCloseStandingObject;

	public TextMeshProUGUI TitleText;

	[HideInInspector]
	public bool IsClick = true;

	public List<DialogueStandingObject> Standings = new List<DialogueStandingObject>();

	public static DialogueSceneMain Inst;

	public Vector3 CamOriginPos;

	public Quaternion CamOriginRot;

	[HideInInspector]
	public GameObject MainCameraPerantObject;

	[HideInInspector]
	public SmoothMoveWorld MainCameraPerantObject_SMove;

	[HideInInspector]
	public Camera MainCamera;

	[HideInInspector]
	public Transform MainCamera_Tr;

	private void Awake()
	{
		Inst = this;
	}

	private void Start()
	{
		UIManager.inst.TimeMoney.gameObject.SetActive(value: false);
	}

	public void Init()
	{
		CamOriginPos = MainCamera_Tr.position;
		CamOriginRot = MainCamera_Tr.rotation;
		StandingInit();
	}

	private void Update()
	{
		CamMove();
	}

	private void CamMove()
	{
		if (IsClick || (!(MainMap is DialogueMap_GravityRoom) && !(MainMap is DialogueMap_AzarRoom)) || (MainMap is DialogueMap_GravityRoom && MainMap.GetComponent<DialogueMap_GravityRoom>().End))
		{
			return;
		}
		Vector3 position = MainCamera_Tr.transform.position;
		if (Input.GetKey(KeyCode.A))
		{
			if (position.x <= MainMap.CameraOffsetLeft)
			{
				position.x = MainMap.CameraOffsetLeft;
			}
			position.x -= MainMap.CameraMoveSpeed;
		}
		if (Input.GetKey(KeyCode.D))
		{
			if (position.x >= MainMap.CameraOffsetRight)
			{
				position.x = MainMap.CameraOffsetRight;
			}
			position.x += MainMap.CameraMoveSpeed;
		}
		if (Input.GetKey(KeyCode.W))
		{
			if (position.y >= MainMap.CameraOffsetUp)
			{
				position.y = MainMap.CameraOffsetUp;
			}
			position.y += MainMap.CameraMoveSpeed;
		}
		if (Input.GetKey(KeyCode.S))
		{
			if (position.y <= MainMap.CameraOffsetDown)
			{
				position.y = MainMap.CameraOffsetDown;
			}
			position.y -= MainMap.CameraMoveSpeed;
		}
		MainCameraPerantObject_SMove.Move(position);
	}

	public void StandingInit()
	{
		Standings.Clear();
		foreach (Transform standingPosition in MainMap.StandingPositions)
		{
			Standings.Add(Object.Instantiate(StandingObject, standingPosition.transform).GetComponent<DialogueStandingObject>());
		}
	}

	public void SetCamStartPos()
	{
		CamOriginPos = MainMap.CamStartTr.localPosition;
		CamOriginRot = MainMap.CamStartTr.localRotation;
		MainCameraPerantObject_SMove.Move(CamOriginPos);
		MainCameraPerantObject_SMove.Rotate(CamOriginRot);
	}

	public void InterplayObject()
	{
		CamOriginPos = MainCamera_Tr.position;
	}
}
