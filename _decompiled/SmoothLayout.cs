using UnityEngine;
using UnityEngine.UI;

public class SmoothLayout : MonoBehaviour
{
	private Vector2 SaveSize;

	public Vector3 CV;

	public float smoothtime = 0.05f;

	public LayoutElement Elementt;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		if (base.transform.childCount != 0)
		{
			if (base.transform.GetChild(0).GetComponent<RectTransform>() != null)
			{
				RectTransform component = base.transform.GetChild(0).GetComponent<RectTransform>();
				SaveSize = component.sizeDelta;
			}
			else
			{
				SaveSize = Vector2.zero;
			}
		}
		else
		{
			SaveSize = Vector2.zero;
		}
		Vector2 vector = default(Vector2);
		vector.y = Elementt.minHeight;
		vector.x = Elementt.minWidth;
		Vector2 vector2 = Vector3.SmoothDamp(vector, SaveSize, ref CV, smoothtime);
		Elementt.minHeight = vector2.y;
		Elementt.minWidth = vector2.x;
	}
}
