using Dialogical;
using UnityEngine;

public class DialogueMap_AzarRoom : DialogueMap
{
	public DialogueInterplay Switch;

	public DialogueInterplay Door;

	public DialogueInterplay Bed;

	public DialogueInterplay Table;

	public DialogueInterplay Toilet;

	public DialogueInterplay BookShelf;

	public GameObject IDCard;

	public bool IsGetIDCard;

	public bool IsTutoEnd;

	public Dialogue DoorEnd;

	public DialogueTree GetIDCardDoor;

	public GameObject areaLight;

	public GameObject ToiletLight;

	public GameObject DoorLight;

	public GameObject ViewLight;

	public GameObject ViewLight2;

	public GameObject ViewLight3;

	public GameObject BeforeMap;

	public GameObject AfterMap;

	public GameObject AfterCamera;

	public Tutorial tuto;

	public GameObject map;

	public override void Start()
	{
		DialogueSceneMain.Inst.IsClick = true;
		FocusIndex = 0;
		ClickDelay = false;
		Vector3 position = BeforeMap.transform.position;
		CameraOffsetUp = (int)position.y + 1;
		CameraOffsetDown = (int)position.y;
		CameraOffsetLeft = (int)position.x + -1;
		CameraOffsetRight = (int)position.x + 4;
		CameraMoveSpeed = 0.2f;
		base.Start();
		PlayData.StoryPart = true;
		PlayData.NowStoryPart = NowSkipStoryPart.DISK0_1;
	}

	public void TutoOn()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TutorialUI, AddressableLoadManager.ManageType.StoryRecord).GetComponent<TutorialObject>().Init(tuto);
		TutoboolChange();
	}

	public void TutoboolChange()
	{
		IsTutoEnd = !IsTutoEnd;
	}

	private void Update()
	{
		Input.GetKeyDown(KeyCode.F4);
		if (IsGetIDCard)
		{
			DoorEnd.tree = GetIDCardDoor;
			IsGetIDCard = false;
		}
		if (IsTutoEnd && UIManager.inst.InvenUPUI.transform.childCount == 0)
		{
			IsTutoEnd = false;
			DialogueSceneMain.Inst.IsClick = false;
			ObjectsEnableOn();
		}
		if (Input.GetKey(KeyCode.Z))
		{
			if (ClickDelay)
			{
				return;
			}
			PreviousObjectFocus();
		}
		if (Input.GetKey(KeyCode.X))
		{
			if (ClickDelay)
			{
				return;
			}
			NextObjectFocus();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			InterplayObjects[FocusIndex].CustomTr.GetComponent<Animator>().Play("MouseExit");
			FocusIndex = 0;
			for (int i = 0; i < InterplayObjects.Count; i++)
			{
				InterplayObjects[i].GetComponent<Collider>().enabled = true;
				InterplayObjects[i].IsFocus = false;
				DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: false);
				DialogueSceneMain.Inst.TitleText.text = "";
			}
		}
		if (Input.GetKeyDown(KeyCode.E) && InterplayObjects[FocusIndex].IsFocus)
		{
			StartCoroutine(InterplayObjects[FocusIndex].DialogueOnCo());
			ClickDelay = true;
			for (int j = 0; j < InterplayObjects.Count; j++)
			{
				InterplayObjects[j].GetComponent<Collider>().enabled = true;
				InterplayObjects[j].IsFocus = false;
			}
		}
	}

	public void DoorOn()
	{
		ObjectsEnableOff();
		InterplayObjects.Clear();
		InterplayObjects.Add(Door);
		Vector3 position = AfterMap.transform.position;
		CameraOffsetUp = (int)position.y + 1;
		CameraOffsetDown = (int)position.y;
		CameraOffsetLeft = (int)position.x + -1;
		CameraOffsetRight = (int)position.x + 4;
		ObjectsEnableOn();
	}

	public void OtherObjectOn()
	{
		InterplayObjects.Insert(0, Table);
		InterplayObjects.Add(Toilet);
		InterplayObjects.Add(BookShelf);
		InterplayObjects.Add(Bed);
		ObjectsEnableOn();
	}

	public void AllObjectEnd()
	{
		ObjectsEnableOff();
		InterplayObjects.Clear();
		InterplayObjects.Add(Door);
		ObjectsEnableOn();
	}

	public void MapChange()
	{
	}

	public void MapEnableChange()
	{
		BeforeMap.SetActive(value: false);
		AfterMap.SetActive(value: true);
		DialogueCameraObject = AfterCamera;
		SetCamera();
		MainSystemLoad();
		DialogueSceneMain.Inst.CamOriginPos = AfterCamera.transform.position;
		Switch.transform.SetParent(AfterMap.transform);
		Switch.CustomTr.gameObject.SetActive(value: false);
		ToiletLight.SetActive(value: true);
		DoorLight.SetActive(value: true);
		ViewLight.SetActive(value: true);
		ViewLight2.SetActive(value: true);
		ViewLight3.SetActive(value: true);
	}

	public void TableOff()
	{
		Door.ReturnCam();
		Table.gameObject.SetActive(value: false);
		Table.CustomTr.gameObject.SetActive(value: false);
	}
}
