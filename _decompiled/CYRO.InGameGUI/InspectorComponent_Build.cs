using System;
using UnityEngine;

namespace CYRO.InGameGUI;

public class InspectorComponent_Build
{
	private static bool _enabled;

	public static void Init(Rect rect, Component component, InGameGUI_BuildVersion build)
	{
		Type type = component.GetType();
		GUI.Box(rect, "");
		GUI.Label(new Rect(rect.x + 10f + 30f, rect.y + 10f, 200f, 20f), type.Name);
	}

	public static void Init(Rect rect, MonoBehaviour component, InGameGUI_BuildVersion build)
	{
		Type type = component.GetType();
		GUI.Box(rect, "");
		_enabled = component.enabled;
		_enabled = GUI.Toggle(new Rect(rect.x + 10f, rect.y + 10f, 20f, 20f), _enabled, "");
		if (component.enabled != _enabled)
		{
			component.enabled = _enabled;
			build.SetTransforms();
		}
		GUI.Label(new Rect(rect.x + 10f + 30f, rect.y + 10f, 200f, 20f), type.Name);
	}
}
