using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnProjectilesScript : MonoBehaviour
{
	public bool use2D;

	public bool cameraShake;

	public Text effectName;

	public RotateToMouseScript rotateToMouse;

	public GameObject firePoint;

	public GameObject cameras;

	public List<GameObject> VFXs = new List<GameObject>();

	private int count;

	private float timeToFire;

	private GameObject effectToSpawn;

	private List<Camera> camerasList = new List<Camera>();

	private Camera singleCamera;

	private void Start()
	{
		if (cameras.transform.childCount > 0)
		{
			for (int i = 0; i < cameras.transform.childCount; i++)
			{
				camerasList.Add(cameras.transform.GetChild(i).gameObject.GetComponent<Camera>());
			}
			if (camerasList.Count == 0)
			{
				Debug.Log("Please assign one or more Cameras in inspector");
			}
		}
		else
		{
			singleCamera = cameras.GetComponent<Camera>();
			if (singleCamera != null)
			{
				camerasList.Add(singleCamera);
			}
			else
			{
				Debug.Log("Please assign one or more Cameras in inspector");
			}
		}
		if (VFXs.Count > 0)
		{
			effectToSpawn = VFXs[0];
		}
		else
		{
			Debug.Log("Please assign one or more VFXs in inspector");
		}
		if (effectName != null)
		{
			effectName.text = effectToSpawn.name;
		}
		if (camerasList.Count > 0)
		{
			rotateToMouse.SetCamera(camerasList[camerasList.Count - 1]);
			if (use2D)
			{
				rotateToMouse.Set2D(state: true);
			}
			rotateToMouse.StartUpdateRay();
		}
		else
		{
			Debug.Log("Please assign one or more Cameras in inspector");
		}
	}

	private void Update()
	{
		if ((Input.GetKey(KeyCode.Space) && Time.time >= timeToFire) || (Input.GetMouseButton(0) && Time.time >= timeToFire))
		{
			timeToFire = Time.time + 1f / effectToSpawn.GetComponent<ProjectileMoveScript>().fireRate;
			SpawnVFX();
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			Next();
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			Previous();
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			SwitchCamera();
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			CameraShake();
		}
		if (Input.GetKeyDown(KeyCode.X))
		{
			ZoomIn();
		}
		if (Input.GetKeyDown(KeyCode.Z))
		{
			ZoomOut();
		}
	}

	public void SpawnVFX()
	{
		CameraShakeSimpleScript component = cameras.GetComponent<CameraShakeSimpleScript>();
		if (cameraShake && component != null)
		{
			component.ShakeCamera();
		}
		GameObject gameObject;
		if (firePoint != null)
		{
			gameObject = Object.Instantiate(effectToSpawn, firePoint.transform.position, Quaternion.identity);
			if (rotateToMouse != null)
			{
				gameObject.transform.localRotation = rotateToMouse.GetRotation();
			}
			else
			{
				Debug.Log("No RotateToMouseScript found on firePoint.");
			}
		}
		else
		{
			gameObject = Object.Instantiate(effectToSpawn);
		}
		gameObject.GetComponent<ParticleSystem>();
		if (gameObject.transform.childCount > 0)
		{
			gameObject.transform.GetChild(0).GetComponent<ParticleSystem>();
		}
	}

	public void Next()
	{
		count++;
		if (count > VFXs.Count)
		{
			count = 0;
		}
		for (int i = 0; i < VFXs.Count; i++)
		{
			if (count == i)
			{
				effectToSpawn = VFXs[i];
			}
			if (effectName != null)
			{
				effectName.text = effectToSpawn.name;
			}
		}
	}

	public void Previous()
	{
		count--;
		if (count < 0)
		{
			count = VFXs.Count;
		}
		for (int i = 0; i < VFXs.Count; i++)
		{
			if (count == i)
			{
				effectToSpawn = VFXs[i];
			}
			if (effectName != null)
			{
				effectName.text = effectToSpawn.name;
			}
		}
	}

	public void CameraShake()
	{
		cameraShake = !cameraShake;
	}

	public void ZoomIn()
	{
		if (camerasList.Count <= 0)
		{
			return;
		}
		if (!camerasList[0].orthographic)
		{
			if (camerasList[0].fieldOfView < 101f)
			{
				for (int i = 0; i < camerasList.Count; i++)
				{
					camerasList[i].fieldOfView += 5f;
				}
			}
		}
		else if (camerasList[0].orthographicSize < 10f)
		{
			for (int j = 0; j < camerasList.Count; j++)
			{
				camerasList[j].orthographicSize += 0.5f;
			}
		}
	}

	public void ZoomOut()
	{
		if (camerasList.Count <= 0)
		{
			return;
		}
		if (!camerasList[0].orthographic)
		{
			if (camerasList[0].fieldOfView > 20f)
			{
				for (int i = 0; i < camerasList.Count; i++)
				{
					camerasList[i].fieldOfView -= 5f;
				}
			}
		}
		else if (camerasList[0].orthographicSize > 4f)
		{
			for (int j = 0; j < camerasList.Count; j++)
			{
				camerasList[j].orthographicSize -= 0.5f;
			}
		}
	}

	public void SwitchCamera()
	{
		if (camerasList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < camerasList.Count; i++)
		{
			if (camerasList[i].gameObject.activeSelf)
			{
				camerasList[i].gameObject.SetActive(value: false);
				if (i + 1 == camerasList.Count)
				{
					camerasList[0].gameObject.SetActive(value: true);
					rotateToMouse.SetCamera(camerasList[0]);
				}
				else
				{
					camerasList[i + 1].gameObject.SetActive(value: true);
					rotateToMouse.SetCamera(camerasList[i + 1]);
				}
				break;
			}
		}
	}
}
