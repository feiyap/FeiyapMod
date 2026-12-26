using UnityEngine;

public class MousePositionExample : MonoBehaviour
{
	private void Awake()
	{
		Application.targetFrameRate = 144;
	}

	private void Update()
	{
		if (Input.GetMouseButtonUp(0))
		{
			MouseUtils.SetSystemMousePos(new Point(Random.Range(0, Screen.width), Random.Range(0, Screen.height)));
		}
		else if (Input.GetMouseButton(1))
		{
			Point systemMousePos = MouseUtils.GetSystemMousePos();
			systemMousePos.x++;
			MouseUtils.SetSystemMousePos(systemMousePos);
		}
		if (Input.GetKeyUp(KeyCode.B))
		{
			MouseUtils.SetRelativeMousePosConstrained(new Point(100, 50));
		}
		if (Input.GetKeyUp(KeyCode.N))
		{
			StartCoroutine(MouseUtils.SetRelativeMousePosUnconstrained(new Point(Screen.width - 200, 10)));
		}
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 800f, 800f), "Click the left mouse button to move the mouse to a random point. \nHold the right mouse button to move the mouse to the right.");
		Point systemMousePos = MouseUtils.GetSystemMousePos();
		GUI.Label(new Rect(10f, 100f, 400f, 200f), "Screen X: " + systemMousePos.x + " Y: " + systemMousePos.y + "\nWindow X: " + Input.mousePosition.x + " Y: " + Input.mousePosition.y + " Z: " + Input.mousePosition.z);
	}
}
