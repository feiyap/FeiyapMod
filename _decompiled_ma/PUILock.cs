using UnityEngine;

public class PUILock : MonoBehaviour
{
	private void Start()
	{
	}

	private void LateUpdate()
	{
		RectTransform[] componentsInChildren = base.transform.GetComponentsInChildren<RectTransform>();
		foreach (RectTransform rectTransform in componentsInChildren)
		{
			rectTransform.transform.localPosition = new Vector3(rectTransform.transform.localPosition.x, rectTransform.transform.localPosition.y, 0f);
		}
	}
}
