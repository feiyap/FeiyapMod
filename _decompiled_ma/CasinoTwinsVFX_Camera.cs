using UnityEngine;

public class CasinoTwinsVFX_Camera : MonoBehaviour
{
	public void CameraMove()
	{
		BattleSystem.instance.battlecamera.transform.position = new Vector3(0f, 5f, 13f);
	}
}
