using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public static class MouseUtils
{
	public static void SetRelativeMousePosConstrained(Point mousePosition)
	{
		Point systemMousePos = GetSystemMousePos();
		SetSystemMousePos(new Point(systemMousePos.x - (int)Input.mousePosition.x, systemMousePos.y - (Screen.height - (int)Input.mousePosition.y)) + mousePosition);
	}

	public static IEnumerator SetRelativeMousePosUnconstrained(Point mousePosition)
	{
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Confined;
		Cursor.lockState = CursorLockMode.None;
		yield return new WaitForFixedUpdate();
		SetRelativeMousePosConstrained(mousePosition);
		Cursor.visible = true;
	}

	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int X, int Y);

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(out Point pos);

	public static Point GetSystemMousePos()
	{
		Point pos = default(Point);
		GetCursorPos(out pos);
		return pos;
	}

	public static void SetSystemMousePos(Point mousePosition)
	{
		SetCursorPos(mousePosition.x, mousePosition.y);
	}
}
