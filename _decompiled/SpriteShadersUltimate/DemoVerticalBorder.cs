using UnityEngine;

namespace SpriteShadersUltimate;

public class DemoVerticalBorder : MonoBehaviour
{
	private RectTransform rect;

	public Transform shaders;

	private void Start()
	{
		rect = GetComponent<RectTransform>();
	}

	private void Update()
	{
		if (!(shaders == null))
		{
			float b = 0f - shaders.GetChild(shaders.childCount - 1).GetComponent<RectTransform>().anchoredPosition.y + 27f;
			rect.sizeDelta = new Vector2(rect.sizeDelta.x, Mathf.Lerp(rect.sizeDelta.y, b, Time.deltaTime * 10f));
		}
	}
}
