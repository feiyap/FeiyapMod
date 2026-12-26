using UnityEngine;

public class AzarOpningSceneCameraCopy : MonoBehaviour
{
	private Vector3 MainPosition;

	private void Start()
	{
	}

	public void Setting()
	{
		base.transform.localPosition = Vector3.zero;
		MainPosition = FieldSystem.instance.MainCamera.transform.localPosition;
	}

	private void Update()
	{
		base.transform.localPosition = FieldSystem.instance.MainCamera.transform.localPosition + MainPosition;
	}
}
