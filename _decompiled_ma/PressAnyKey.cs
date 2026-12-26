using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class PressAnyKey : MonoBehaviour
{
	public CanvasGroup Alpha;

	public UnityEvent Event;

	private bool down;

	private void Start()
	{
		Alpha.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
	}

	private void Update()
	{
		if (!down)
		{
			bool flag = Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY) || Input.GetKeyDown(GamepadManager.XBOX_X_KEY) || Input.GetKeyDown(GamepadManager.XBOX_Y_KEY);
			if (Input.anyKeyDown || flag)
			{
				down = true;
				Event?.Invoke();
				Object.Destroy(base.gameObject);
			}
		}
	}
}
