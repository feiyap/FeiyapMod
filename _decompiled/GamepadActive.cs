using System.Collections.Generic;
using UnityEngine;

public class GamepadActive : MonoBehaviour
{
	public List<GameObject> ActiveObjects;

	public List<GameObject> KeyActiveObjects;

	private void Update()
	{
		if (ActiveObjects != null && ActiveObjects.Count > 0)
		{
			foreach (GameObject activeObject in ActiveObjects)
			{
				activeObject.SetActive(GamepadManager.IsPad);
			}
		}
		if (KeyActiveObjects == null || KeyActiveObjects.Count <= 0)
		{
			return;
		}
		foreach (GameObject keyActiveObject in KeyActiveObjects)
		{
			keyActiveObject.SetActive(!GamepadManager.IsPad);
		}
	}
}
