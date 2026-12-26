using UnityEngine;

public class CampAnvilUI : UI
{
	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(UIManager.GetKeyValue(KeyCode.Escape)) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESCEvent.Invoke();
		}
	}
}
