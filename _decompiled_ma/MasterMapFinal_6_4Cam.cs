using System.Collections;
using GameDataEditor;
using UnityEngine;

public class MasterMapFinal_6_4Cam : MonoBehaviour
{
	public Transform CameraMove;

	public Animator MainAni;

	public bool CameraOn;

	public GameObject MainCamPos;

	[HideInInspector]
	public SmoothMove CamMainSM;

	public Dialogue Lucy_6_4;

	private void Start()
	{
		FieldSystem.instance.Player.SetActive(value: false);
		StartEnterScene();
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

	public void StartEnterScene()
	{
		StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		MainAni.Play("MasterMapFinal_Enter");
		CameraOn = true;
		FieldSystem.instance.CamStop = true;
	}

	public void EndEnterScene()
	{
		CameraOn = false;
		Lucy_6_4.Activate();
		FieldSystem.instance.CamStop = false;
	}

	public void StartMasterScene()
	{
		MainAni.Play("MasterMapFinal_P1_BattleCutScene");
	}

	public void NextMasterScene()
	{
		MainAni.Play("MasterMapFinal_P1_BattleCutScene3");
	}

	public void EndAndBattleStart()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_1), GDEItemKeys.BattleMaps_BattleMap_LastBattle, NomalBattle: false, Curse: false, "Noreward");
	}

	public void FadeOut()
	{
		StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
	}

	public void FadeOut2()
	{
		StartCoroutine(StartDialogue());
	}

	public IEnumerator StartDialogue()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		EndEnterScene();
	}
}
