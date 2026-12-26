using UnityEngine;

public class AzarOpningCameraSetting : MonoBehaviour
{
	public GameObject Cam;

	private void Start()
	{
		Cam.transform.SetParent(FieldSystem.instance.MainCamera.transform);
		Cam.transform.localPosition = Vector3.zero;
		Cam.transform.localRotation = Quaternion.identity;
		UIManager.inst.CallSkipNotice(1f);
	}

	private void Update()
	{
	}

	public void End()
	{
		if (PlayData.IsSkip)
		{
			FieldSystem.instance.TutorialStart();
		}
	}

	private void OnDestroy()
	{
		Object.Destroy(Cam);
	}
}
