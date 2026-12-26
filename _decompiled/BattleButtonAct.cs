using UnityEngine;

public class BattleButtonAct : MonoBehaviour
{
	private CanvasGroup MyGroup;

	private void Start()
	{
		MyGroup = GetComponent<CanvasGroup>();
	}

	private void Update()
	{
		if (BattleSystem.instance != null)
		{
			MyGroup.interactable = BattleSystem.instance.ActWindow.On;
			MyGroup.blocksRaycasts = BattleSystem.instance.ActWindow.On;
		}
	}
}
