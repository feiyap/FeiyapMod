using UnityEngine;

public class ObjectAngle : MonoBehaviour
{
	public static Transform CamTr;

	private Transform TransformSave;

	public static Quaternion NowAngle;

	public Quaternion BeforeAngle;

	private void Start()
	{
		TransformSave = base.transform;
		if (FieldSystem.instance != null)
		{
			CamTr = FieldSystem.instance.MainCamera.transform;
		}
	}

	private void OnBecameInvisible()
	{
		base.enabled = false;
	}

	private void OnBecameVisible()
	{
		base.enabled = true;
	}

	public void Update()
	{
		if (NowAngle != BeforeAngle)
		{
			TransformSave.localRotation = NowAngle;
			BeforeAngle = NowAngle;
		}
	}
}
