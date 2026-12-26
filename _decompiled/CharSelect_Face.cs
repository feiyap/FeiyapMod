using UnityEngine;

public class CharSelect_Face : MonoBehaviour
{
	public CanvasGroup Alpha;

	public Transform FaceAlign;

	public RectTransform Rt;

	public string Key;

	public void On()
	{
		Rt.sizeDelta = new Vector2(74f, 100f);
		Alpha.alpha = 1f;
	}

	public void Off()
	{
		Rt.sizeDelta = new Vector2(68f, 90f);
		Alpha.alpha = 0.5f;
	}
}
