using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueMap : MonoBehaviour
{
	public List<DialogueInterplay> InterplayObjects;

	public List<Transform> StandingPositions = new List<Transform>();

	public List<Transform> CloseUpPositions = new List<Transform>();

	public Dialogue MainDialogue;

	public Transform CamStartTr;

	public bool ClickDelay;

	public int FocusIndex;

	public float CameraOffsetUp;

	public float CameraOffsetDown;

	public float CameraOffsetLeft;

	public float CameraOffsetRight;

	public float CameraMoveSpeed;

	public static DialogueMap MainMap;

	public GameObject DialogueCameraObject;

	[HideInInspector]
	public Camera MainCamera;

	[HideInInspector]
	public Transform MainCamera_Tr;

	[HideInInspector]
	public GameObject MainCameraPerantObject;

	[HideInInspector]
	public SmoothMoveWorld MainCameraPerantObject_SMove;

	private void Awake()
	{
		MainMap = this;
		SetCamera();
	}

	public void SetCamera()
	{
		MainCameraPerantObject_SMove = DialogueCameraObject.GetComponent<SmoothMoveWorld>();
		MainCameraPerantObject = MainCameraPerantObject_SMove.gameObject;
		MainCamera = MainCameraPerantObject.GetComponentInChildren<Camera>();
		MainCamera_Tr = MainCamera.transform;
	}

	public virtual void Start()
	{
	}

	public void MainSystemLoad()
	{
		DialogueSceneMain.Inst.MainCamera = MainCamera;
		DialogueSceneMain.Inst.MainCamera_Tr = MainCamera_Tr;
		DialogueSceneMain.Inst.MainCameraPerantObject = MainCameraPerantObject;
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove = MainCameraPerantObject_SMove;
	}

	private void Update()
	{
	}

	public void ObjectsEnableOn()
	{
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			InterplayObjects[i].CustomTrOn();
		}
	}

	public void ObjectsEnableOff()
	{
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			InterplayObjects[i].CustomTrOff();
		}
	}

	public void ObjectsColliderOn()
	{
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			InterplayObjects[i].GetComponent<Collider>().enabled = true;
		}
	}

	public void ObjectsColliderOff()
	{
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			InterplayObjects[i].GetComponent<Collider>().enabled = false;
		}
	}

	public void NextObjectFocus()
	{
		if (InterplayObjects.Count != 1 && InterplayObjects.Count > 1)
		{
			FocusIndex++;
			if (FocusIndex >= InterplayObjects.Count)
			{
				FocusIndex = InterplayObjects.Count - 1;
				return;
			}
		}
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			if (i != FocusIndex)
			{
				InterplayObjects[i].IsFocus = false;
				InterplayObjects[i].GetComponent<Collider>().enabled = false;
			}
		}
		ClickDelay = true;
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(InterplayObjects[FocusIndex].CamTr.position);
		InterplayObjects[FocusIndex].IsFocus = true;
		DialogueSceneMain.Inst.TitleText.text = InterplayObjects[FocusIndex].Name;
		DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: true);
		InterplayObjects[FocusIndex].CustomTr.GetComponent<Animator>().Play("MouseOver");
		InterplayObjects[FocusIndex - 1].CustomTr.GetComponent<Animator>().Play("MouseExit");
		StartCoroutine(ClickDelayCo());
	}

	private IEnumerator ClickDelayCo()
	{
		yield return new WaitForSeconds(0.3f);
		ClickDelay = false;
	}

	public void PreviousObjectFocus()
	{
		if (InterplayObjects.Count != 1 && InterplayObjects.Count > 1)
		{
			FocusIndex--;
			if (FocusIndex < 0)
			{
				FocusIndex = 0;
				return;
			}
		}
		for (int i = 0; i < InterplayObjects.Count; i++)
		{
			if (i != FocusIndex)
			{
				InterplayObjects[i].IsFocus = false;
				InterplayObjects[i].GetComponent<Collider>().enabled = false;
			}
		}
		ClickDelay = true;
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(InterplayObjects[FocusIndex].CamTr.position);
		InterplayObjects[FocusIndex].IsFocus = true;
		DialogueSceneMain.Inst.TitleText.text = InterplayObjects[FocusIndex].Name;
		DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: true);
		InterplayObjects[FocusIndex].CustomTr.GetComponent<Animator>().Play("MouseOver");
		InterplayObjects[FocusIndex + 1].CustomTr.GetComponent<Animator>().Play("MouseExit");
		StartCoroutine(ClickDelayCo());
	}
}
