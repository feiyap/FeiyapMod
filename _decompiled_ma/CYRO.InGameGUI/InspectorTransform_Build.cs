using UnityEngine;

namespace CYRO.InGameGUI;

public class InspectorTransform_Build
{
	private static string x = "";

	private static string y = "";

	private static string z = "";

	private static string xR = "";

	private static string yR = "";

	private static string zR = "";

	private static string xS = "";

	private static string yS = "";

	private static string zS = "";

	private static bool resetToDefault = true;

	private static Transform lastMe;

	public static void Init(Rect rect, Transform transform, InGameGUI_BuildVersion build)
	{
		GUI.Box(rect, "");
		if (lastMe != transform)
		{
			lastMe = transform;
			resetToDefault = true;
		}
		if (resetToDefault)
		{
			resetToDefault = false;
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			Vector3 localScale = transform.localScale;
			x = position.x.ToString();
			y = position.y.ToString();
			z = position.z.ToString();
			xR = rotation.eulerAngles.x.ToString();
			yR = rotation.eulerAngles.y.ToString();
			zR = rotation.eulerAngles.z.ToString();
			xS = localScale.x.ToString();
			yS = localScale.y.ToString();
			zS = localScale.z.ToString();
		}
		GUI.Label(new Rect(rect.width / 2f - rect.width / 7f, rect.y, rect.width, 20f), "Transform");
		GUI.Label(new Rect(rect.x + 5f, rect.y + 22.5f, 80f, 20f), "Position");
		x = GUI.TextField(new Rect(rect.x + 80f, rect.y + 25f, 30f, 20f), x);
		y = GUI.TextField(new Rect(rect.x + 120f, rect.y + 25f, 30f, 20f), y);
		z = GUI.TextField(new Rect(rect.x + 160f, rect.y + 25f, 30f, 20f), z);
		GUI.Label(new Rect(rect.x + 5f, rect.y + 47.5f, 80f, 20f), "Rotation");
		xR = GUI.TextField(new Rect(rect.x + 80f, rect.y + 50f, 30f, 20f), xR);
		yR = GUI.TextField(new Rect(rect.x + 120f, rect.y + 50f, 30f, 20f), yR);
		zR = GUI.TextField(new Rect(rect.x + 160f, rect.y + 50f, 30f, 20f), zR);
		GUI.Label(new Rect(rect.x + 5f, rect.y + 72.5f, 80f, 20f), "Scale");
		xS = GUI.TextField(new Rect(rect.x + 80f, rect.y + 75f, 30f, 20f), xS);
		yS = GUI.TextField(new Rect(rect.x + 120f, rect.y + 75f, 30f, 20f), yS);
		zS = GUI.TextField(new Rect(rect.x + 160f, rect.y + 75f, 30f, 20f), zS);
		if (GUI.Button(new Rect(rect.x + 5f, rect.y + 100f, rect.width - 10f, 20f), "Update Values"))
		{
			if (x == "")
			{
				x = "0";
			}
			if (y == "")
			{
				y = "0";
			}
			if (z == "")
			{
				z = "0";
			}
			if (xR == "")
			{
				xR = "0";
			}
			if (yR == "")
			{
				yR = "0";
			}
			if (zR == "")
			{
				zR = "0";
			}
			if (xS == "")
			{
				xS = "0";
			}
			if (yS == "")
			{
				yS = "0";
			}
			if (zS == "")
			{
				zS = "0";
			}
			Vector3 position2 = new Vector3(float.Parse(x), float.Parse(y), float.Parse(z));
			Quaternion rotation2 = Quaternion.Euler(new Vector3(float.Parse(xR), float.Parse(yR), float.Parse(zR)));
			Vector3 localScale2 = new Vector3(float.Parse(xS), float.Parse(yS), float.Parse(zS));
			transform.position = position2;
			transform.rotation = rotation2;
			transform.localScale = localScale2;
			build.SetTransforms();
			resetToDefault = true;
		}
	}
}
