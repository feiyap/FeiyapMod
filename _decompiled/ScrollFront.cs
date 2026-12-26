using UnityEngine;

public class ScrollFront : MonoBehaviour
{
	public Camera MainCam;

	private Vector3 BeforePos;

	public void OnEnable()
	{
		BeforePos = MainCam.transform.position;
	}

	private void Update()
	{
		Vector3 vector = MainCam.transform.position - BeforePos;
		base.transform.localPosition = new Vector3(-2f + (0f - vector.x * 2.3f), base.transform.localPosition.y, 9f + (0f - vector.y * 0.3f));
	}
}
