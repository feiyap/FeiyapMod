using UnityEngine;

public class EnemyLookCam : MonoBehaviour
{
	public static GameObject MCamera;

	public BattleEnemy MYBattle;

	private void Start()
	{
	}

	private void Update()
	{
		if (MCamera == null)
		{
			MCamera = Camera.main.gameObject;
		}
		base.transform.LookAt(base.transform.position + MCamera.transform.rotation * Vector3.forward, MCamera.transform.rotation * Vector3.up);
		base.transform.localRotation = Quaternion.Euler(0f, base.transform.localRotation.eulerAngles.y, base.transform.localRotation.eulerAngles.z);
	}
}
