using UnityEngine;

namespace CYRO.InGameGUI;

public class InspectorHeader_Build
{
	private static bool _enabled;

	public static void Init(Rect rect, GameObject obj, InGameGUI_BuildVersion build)
	{
		string name = obj.name;
		_enabled = obj.activeInHierarchy;
		GUI.Box(rect, "");
		_enabled = GUI.Toggle(new Rect(5f, 5f, 20f, 20f), _enabled, "");
		if (obj.activeInHierarchy != _enabled)
		{
			obj.SetActive(_enabled);
			build.SetTransforms();
		}
		GUI.Label(new Rect(25f, 5f, rect.width - 20f, 20f), name);
	}
}
