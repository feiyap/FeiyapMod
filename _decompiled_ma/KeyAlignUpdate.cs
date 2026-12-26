using UnityEngine;
using UnityEngine.UI;

public class KeyAlignUpdate : MonoBehaviour
{
	private HorizontalLayoutGroup HL;

	private VerticalLayoutGroup VL;

	private void Start()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
	}

	private void Update()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
	}
}
