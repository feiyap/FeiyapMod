using System.Collections;
using DarkTonic.MasterAudio;
using I2.Loc;
using UnityEngine;
using UnityEngine.Events;

public class DialogueInterplay : MonoBehaviour
{
	public Transform CustomTr;

	public Transform CamTr;

	public UnityEvent Dialogue;

	public Vector3 CustomPos;

	public Quaternion CustomRot;

	public Vector3 FocusPos;

	public bool IsFocus;

	public LocalizedString Name;

	public bool IsStanding;

	private void Start()
	{
		CustomPos = CamTr.position;
		CustomRot = CamTr.rotation;
		IsFocus = false;
		CustomTr.SetParent(base.transform.parent);
	}

	private void Update()
	{
		CustomTr.LookAt(CustomTr.position + DialogueSceneMain.Inst.MainCamera_Tr.rotation * Vector3.forward, DialogueSceneMain.Inst.MainCamera_Tr.rotation * Vector3.up);
		CustomTr.localRotation = Quaternion.Euler(0f, CustomTr.localRotation.eulerAngles.y, CustomTr.localRotation.eulerAngles.z);
		if (IsFocus)
		{
			DialogueSceneMain.Inst.TitleText.text = Name;
			DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: true);
		}
		if (Input.GetKeyDown(KeyCode.F5))
		{
			CustomTr.gameObject.SetActive(value: false);
			CustomTr.gameObject.SetActive(value: true);
		}
	}

	public IEnumerator DialogueOnCo()
	{
		MasterAudio.PlaySound("SE_Click_2");
		CustomTr.GetComponent<Animator>().Play("MouseClick");
		yield return new WaitForSeconds(0.65f);
		InterplayEvent();
		yield return new WaitForSeconds(0.2f);
		Dialogue.Invoke();
		yield return new WaitForSeconds(0.5f);
		if (DialogueSceneMain.Inst.MainMap.StandingPositions.Count != 0)
		{
			foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
			{
				standingPosition.gameObject.SetActive(value: true);
			}
		}
		IsFocus = false;
	}

	public void ReturnCam()
	{
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(DialogueSceneMain.Inst.CamOriginPos);
		DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Rotate(DialogueSceneMain.Inst.CamOriginRot);
		if (DialogueSceneMain.Inst.MainMap.StandingPositions.Count != 0)
		{
			foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
			{
				standingPosition.gameObject.SetActive(value: false);
			}
		}
		if (DialogueSceneMain.Inst.MainMap is DialogueMap_GravityRoom)
		{
			if (!DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsDoorEnd || !DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsColumnEnd || !DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsWallEnd)
			{
				DialogueSceneMain.Inst.MainMap.ClickDelay = false;
				DialogueSceneMain.Inst.MainMap.ObjectsEnableOn();
				DialogueSceneMain.Inst.MainMap.ObjectsColliderOn();
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit hitInfo = default(RaycastHit);
				if (Physics.Raycast(ray.origin, ray.direction, out hitInfo))
				{
					CustomTr.GetComponent<Animator>().Play("MouseOver");
				}
				else
				{
					CustomTr.GetComponent<Animator>().Play("MouseExit");
				}
				StartCoroutine(ClickDelay(0.5f));
			}
		}
		else
		{
			DialogueSceneMain.Inst.MainMap.ClickDelay = false;
			DialogueSceneMain.Inst.MainMap.ObjectsEnableOn();
			DialogueSceneMain.Inst.MainMap.ObjectsColliderOn();
			Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hitInfo2 = default(RaycastHit);
			if (Physics.Raycast(ray2.origin, ray2.direction, out hitInfo2))
			{
				CustomTr.GetComponent<Animator>().Play("MouseOver");
			}
			else
			{
				CustomTr.GetComponent<Animator>().Play("MouseExit");
			}
			StartCoroutine(ClickDelay(0.5f));
		}
	}

	private IEnumerator ClickDelay(float t)
	{
		yield return new WaitForSeconds(t);
		DialogueSceneMain.Inst.IsClick = false;
	}

	private void OnMouseDown()
	{
		if (!DialogueSceneMain.Inst.IsClick)
		{
			RaycastHit hitInfo = default(RaycastHit);
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray.origin, ray.direction, out hitInfo))
			{
				DialogueSceneMain.Inst.IsClick = true;
				StartCoroutine(DialogueOnCo());
			}
		}
	}

	private void OnMouseEnter()
	{
		if (DialogueSceneMain.Inst.IsClick)
		{
			return;
		}
		RaycastHit hitInfo = default(RaycastHit);
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		if (Physics.Raycast(ray.origin, ray.direction, out hitInfo))
		{
			CustomTr.GetComponent<Animator>().Play("MouseOver");
			if (!string.IsNullOrEmpty(Name))
			{
				DialogueSceneMain.Inst.TitleText.text = Name;
				DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: true);
			}
		}
	}

	private void OnMouseExit()
	{
		if (!DialogueSceneMain.Inst.IsClick)
		{
			DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: false);
			DialogueSceneMain.Inst.TitleText.text = "";
			CustomTr.GetComponent<Animator>().Play("MouseExit");
		}
	}

	public void CustomTrOn()
	{
		CustomTr.gameObject.SetActive(value: true);
		GetComponent<Collider>().enabled = true;
	}

	public void CustomTrOff()
	{
		CustomTr.gameObject.SetActive(value: false);
		GetComponent<Collider>().enabled = false;
	}

	public void SwitchOn()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().areaLight.GetComponent<Animator>().Play("On");
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().ToiletLight.GetComponent<Animator>().Play("OtherLightOn");
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().DoorLight.GetComponent<Animator>().Play("OtherLightOn");
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().ViewLight.GetComponent<Animator>().Play("ViewLightOn");
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().ViewLight2.GetComponent<Animator>().Play("ViewLightOn");
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().ViewLight3.GetComponent<Animator>().Play("ViewLightOn");
	}

	public void InterplayEvent()
	{
		DialogueSceneMain.Inst.InterplayObject();
		DialogueSceneMain.Inst.MainMap.ObjectsEnableOff();
		DialogueSceneMain.Inst.MainMap.ObjectsColliderOff();
		DialogueSceneMain.Inst.TitleText.gameObject.transform.parent.gameObject.SetActive(value: false);
		DialogueSceneMain.Inst.TitleText.text = "";
		if (!IsStanding)
		{
			DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Move(CustomPos);
			DialogueSceneMain.Inst.MainCameraPerantObject_SMove.Rotate(CustomRot);
		}
		IsFocus = false;
	}

	public void DoorOn()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().DoorOn();
	}

	public void OtherObjectsOn()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().OtherObjectOn();
	}

	public void GetIDCard()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().IsGetIDCard = true;
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().TableOff();
	}

	public void IDCardObjOff()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().IDCard.SetActive(value: false);
	}

	public void MapChange()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().MapChange();
	}

	public void MapEnableChange()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_AzarRoom>().MapEnableChange();
	}

	public void MapStandingOn()
	{
		foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
		{
			standingPosition.gameObject.SetActive(value: true);
		}
	}

	public void MapStandingOff()
	{
		foreach (Transform standingPosition in DialogueSceneMain.Inst.MainMap.StandingPositions)
		{
			standingPosition.GetComponentInChildren<DialogueStandingObject>().Standing1.sprite = null;
			standingPosition.GetComponentInChildren<DialogueStandingObject>().Standing1Back.sprite = null;
		}
	}

	public void DoorEnd()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsDoorEnd = true;
	}

	public void ColumnEnd()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsColumnEnd = true;
	}

	public void WallEnd()
	{
		DialogueSceneMain.Inst.MainMap.GetComponent<DialogueMap_GravityRoom>().IsWallEnd = true;
	}
}
