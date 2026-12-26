using UnityEngine;

public class FinalBossCameraPov : MonoBehaviour
{
	public Camera BattleCam;

	public float POV;

	private void Start()
	{
	}

	private void Update()
	{
		if (BattleCam == null)
		{
			BattleCam = BattleSystem.instance.battlecamera.mainCam;
		}
		else
		{
			BattleCam.fieldOfView = POV;
		}
	}
}
