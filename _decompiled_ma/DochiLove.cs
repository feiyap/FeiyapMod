using UnityEngine;

public class DochiLove : MonoBehaviour
{
	private void Update()
	{
		if (base.gameObject.activeSelf && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Joystick1Button0)))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
