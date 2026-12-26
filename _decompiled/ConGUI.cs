using UnityEngine;

public class ConGUI : MonoBehaviour
{
	public Transform mainCamera;

	public Transform cameraTrs;

	public int rotSpeed = 20;

	public GameObject[] effectObj;

	public GameObject[] effectObProj;

	public Light lightObj;

	private int arrayNo;

	private GameObject nowEffectObj;

	private string[] cameraState = new string[2] { "Camera move", "Camera stop" };

	private int cameraRotCon;

	private float num;

	private float numBck;

	private Vector3 initPos;

	private float lightPower;

	private bool haveProFlg;

	private GameObject nonProFX;

	private Vector3 tmpPos;

	private bool visibleBt()
	{
		GameObject[] array = effectObProj;
		foreach (GameObject gameObject in array)
		{
			if (effectObj[arrayNo].name == gameObject.name)
			{
				nonProFX = gameObject;
				return true;
			}
		}
		return false;
	}

	private void Start()
	{
		tmpPos = (initPos = mainCamera.localPosition);
		lightPower = lightObj.intensity;
		haveProFlg = visibleBt();
	}

	private void Update()
	{
		if (cameraRotCon == 1)
		{
			cameraTrs.Rotate(0f, (float)rotSpeed * Time.deltaTime, 0f);
		}
		lightObj.intensity = lightPower;
		if (num > numBck)
		{
			numBck = num;
			tmpPos.y += 0.05f;
			tmpPos.z -= 0.3f;
		}
		else if (num < numBck)
		{
			numBck = num;
			tmpPos.y -= 0.05f;
			tmpPos.z += 0.3f;
		}
		else if (num == 0f)
		{
			tmpPos.y = initPos.y;
			tmpPos.z = initPos.z;
		}
		if (tmpPos.y < initPos.y)
		{
			tmpPos.y = initPos.y;
		}
		if (tmpPos.z > initPos.z)
		{
			tmpPos.z = initPos.z;
		}
		mainCamera.localPosition = tmpPos;
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(0f, 0f, Screen.width / 10, Screen.height / 10), "pre"))
		{
			arrayNo--;
			if (arrayNo < 0)
			{
				arrayNo = effectObj.Length - 1;
			}
			effectOn();
			haveProFlg = visibleBt();
		}
		if (GUI.Button(new Rect(Screen.width / 10, 0f, Screen.width / 3, Screen.height / 10), effectObj[arrayNo].name))
		{
			effectOn();
		}
		if (GUI.Button(new Rect(Screen.width / 10 + Screen.width / 3, 0f, Screen.width / 10, Screen.height / 10), "next"))
		{
			arrayNo++;
			if (arrayNo >= effectObj.Length)
			{
				arrayNo = 0;
			}
			effectOn();
			haveProFlg = visibleBt();
		}
		if (haveProFlg && GUI.Button(new Rect(50f, 30f, 300f, 70f), "+Distorsion"))
		{
			if (nowEffectObj != null)
			{
				Object.Destroy(nowEffectObj);
			}
			nowEffectObj = Object.Instantiate(nonProFX);
		}
		if (GUI.Button(new Rect(Screen.width / 4 + Screen.width / 3, 0f, Screen.width / 6, Screen.height / 10), cameraState[cameraRotCon]))
		{
			if (cameraRotCon == 1)
			{
				cameraRotCon = 0;
			}
			else
			{
				cameraRotCon = 1;
			}
		}
		num = GUI.VerticalSlider(new Rect(Screen.width / 30, Screen.height / 4, Screen.width / 30, Screen.height / 2), num, 0f, 20f);
		lightPower = GUI.VerticalSlider(new Rect(Screen.width / 30 + Screen.width / 25, Screen.height / 4, Screen.width / 30, Screen.height / 2), lightPower, 0f, 1.5f);
	}

	private void effectOn()
	{
		if (nowEffectObj != null)
		{
			Object.Destroy(nowEffectObj);
		}
		nowEffectObj = Object.Instantiate(effectObj[arrayNo]);
	}
}
