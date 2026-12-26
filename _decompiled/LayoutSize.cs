using UnityEngine;
using UnityEngine.UI;

public class LayoutSize : VerticalLayoutGroup
{
	public override void CalculateLayoutInputVertical()
	{
		float num = 0f;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			num += base.transform.GetChild(i).GetComponent<RectTransform>().sizeDelta.y;
		}
		GetComponent<RectTransform>().sizeDelta = new Vector2(GetComponent<RectTransform>().sizeDelta.x, num);
		base.CalculateLayoutInputVertical();
	}
}
