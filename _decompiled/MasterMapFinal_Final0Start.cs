using UnityEngine;

public class MasterMapFinal_Final0Start : MonoBehaviour
{
	public Transform CameraMove;

	public Animator MainAni;

	public bool CameraOn;

	public GameObject MainCamPos;

	[HideInInspector]
	public SmoothMove CamMainSM;

	private void Start()
	{
		FieldSystem.instance.Player.SetActive(value: false);
	}

	private void Update()
	{
	}

	public void FixedUpdate()
	{
		if (CameraOn && (MainCamPos == null || MainCamPos.activeInHierarchy))
		{
			if (CamMainSM == null)
			{
				CamMainSM = FieldSystem.instance.MainCamSmooth;
			}
			if (CamMainSM != null)
			{
				CamMainSM.CamSmooth = 25f;
				CamMainSM.smoothtime = 0.03f;
				CamMainSM.Move(MainCamPos.transform.position);
				CamMainSM.Rotate(MainCamPos.transform.rotation);
			}
		}
	}

	public void StartMasterScene()
	{
		CameraOn = true;
		FieldSystem.instance.CamStop = true;
		MainAni.Play("MasterMapFinal_P1_BattleCutScene");
		MainAni.Play("MasterMapFinal_P1_BattleCutScene_GlitchStart");
	}

	public void NextMasterScene()
	{
		MainAni.Play("MasterMapFinal_P1_BattleCutScene3");
	}

	public void FadeOut()
	{
		StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
	}

	private void OnDisable()
	{
		CameraOn = false;
		if (CamMainSM == null)
		{
			CamMainSM = FieldSystem.instance.MainCamSmooth;
		}
		if (CamMainSM != null)
		{
			CamMainSM.CamSmooth = 3f;
			CamMainSM.smoothtime = 0.2f;
			CamMainSM.Move(new Vector3(0f, 0f, -9f));
			CamMainSM.Rotate(new Quaternion(0f, 0f, 0f, 1f));
		}
		FieldSystem.instance.CamStop = false;
	}
}
