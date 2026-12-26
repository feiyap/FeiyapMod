using DG.Tweening;
using UnityEngine;

public class PositionFix : MonoBehaviour
{
	private Vector3 MyPos;

	private RectTransform MyRect;

	private int delay;

	private void Start()
	{
		MyRect = GetComponent<RectTransform>();
		MyPos = MyRect.localPosition;
	}

	private void Update()
	{
		delay++;
		if (delay >= 120)
		{
			if (BattleSystem.instance != null && BattleSystem.instance.ActWindow.On)
			{
				MyRect.DOAnchorPos(MyPos, 0.2f);
			}
			delay = 0;
		}
	}
}
