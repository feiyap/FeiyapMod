using System.Collections.Generic;
using UnityEngine;

namespace LOS;

[RequireComponent(typeof(Camera))]
public class LOSCamera : LOSObjectBase
{
	public class ViewBoxLine
	{
		public Vector2 start { get; set; }

		public Vector2 end { get; set; }

		public void SetStartEnd(Vector2 start, Vector2 end)
		{
			this.start = start;
			this.end = end;
		}
	}

	[HideInInspector]
	public Vector2 halfViewboxSize;

	private List<ViewBoxLine> _viewbox;

	private Camera _camera;

	public List<ViewBoxLine> viewbox
	{
		get
		{
			if (_viewbox == null)
			{
				_viewbox = new List<ViewBoxLine>();
				for (int i = 0; i < 4; i++)
				{
					_viewbox.Add(new ViewBoxLine());
				}
				UpdateViewingBox();
			}
			return _viewbox;
		}
	}

	public List<Vector3> viewboxCorners
	{
		get
		{
			List<Vector3> list = new List<Vector3>();
			foreach (ViewBoxLine item in viewbox)
			{
				list.Add(item.end);
			}
			return list;
		}
	}

	public Camera unityCamera
	{
		get
		{
			if (_camera == null)
			{
				_camera = GetComponent<Camera>();
			}
			return _camera;
		}
	}

	public void UpdateViewingBox()
	{
		Vector2 screenSizeInWorld = SHelper.GetScreenSizeInWorld(unityCamera);
		halfViewboxSize = screenSizeInWorld / 2f * LOSManager.instance.viewboxExtension;
		Vector2 vector = new Vector2(halfViewboxSize.x, halfViewboxSize.y) + SMath.Vec3ToVec2(_trans.position);
		Vector2 vector2 = new Vector2(0f - halfViewboxSize.x, halfViewboxSize.y) + SMath.Vec3ToVec2(_trans.position);
		Vector2 vector3 = new Vector2(0f - halfViewboxSize.x, 0f - halfViewboxSize.y) + SMath.Vec3ToVec2(_trans.position);
		Vector2 vector4 = new Vector2(halfViewboxSize.x, 0f - halfViewboxSize.y) + SMath.Vec3ToVec2(_trans.position);
		viewbox[0].SetStartEnd(vector4, vector);
		viewbox[1].SetStartEnd(vector, vector2);
		viewbox[2].SetStartEnd(vector2, vector3);
		viewbox[3].SetStartEnd(vector3, vector4);
	}

	public Vector3 GetCollisionPointWithViewBox(Vector3 origin, Vector3 direction)
	{
		Vector3 result = Vector3.zero;
		foreach (ViewBoxLine item in viewbox)
		{
			Vector2 start = item.start;
			Vector2 vector = item.end - item.start;
			Vector2 vector2 = SMath.Vec3ToVec2(origin);
			Vector2 vector3 = SMath.Vec3ToVec2(direction);
			float num = SMath.CrossProduct2D(vector3, vector);
			float num2 = SMath.CrossProduct2D(start - vector2, vector);
			float num3 = SMath.CrossProduct2D(start - vector2, vector3);
			if (num != 0f)
			{
				float num4 = num2 / num;
				float num5 = num3 / num;
				if (0f <= num5 && num5 <= 1f && 0f <= num4)
				{
					result = start + num5 * vector;
					break;
				}
			}
		}
		return result;
	}

	public List<Vector3> GetViewboxCornersBetweenPoints(Vector3 pointA, Vector3 pointB, Vector3 origin, bool give4CornersWhenAEqualB)
	{
		pointA.z = 0f;
		pointB.z = 0f;
		origin.z = 0f;
		float num = SMath.VectorToDegree(pointA - origin);
		float num2 = SMath.VectorToDegree(pointB - origin);
		if (num == 360f)
		{
			num = 0f;
		}
		if (num > num2 + 0.0005f || (num >= num2 && num <= num2 + 0.0005f && give4CornersWhenAEqualB))
		{
			num -= 360f;
		}
		Dictionary<float, Vector3> dictionary = new Dictionary<float, Vector3>();
		foreach (ViewBoxLine item in viewbox)
		{
			Vector3 vector = item.end;
			float num3 = 0f;
			float num4 = SMath.VectorToDegree(vector - origin);
			if (((num3 = num4 - num) > 0f && num4 < num2) || ((num3 = num4 - 360f - num) > 0f && num4 - 360f < num2) || ((num3 = num4 + 360f - num) > 0f && num4 + 360f < num2))
			{
				dictionary.Add(num3, vector);
			}
		}
		List<float> list = new List<float>();
		foreach (float key in dictionary.Keys)
		{
			list.Add(key);
		}
		list.Sort();
		List<Vector3> list2 = new List<Vector3>();
		foreach (float item2 in list)
		{
			list2.Add(dictionary[item2]);
		}
		return list2;
	}

	public bool CheckPointWithinViewingBox(Vector2 point, float distance)
	{
		if (!(point.x <= 0f - halfViewboxSize.x + _trans.position.x - distance) && !(point.x >= halfViewboxSize.x + _trans.position.x + distance) && !(point.y <= 0f - halfViewboxSize.y + _trans.position.y - distance))
		{
			return !(point.y >= halfViewboxSize.y + _trans.position.y + distance);
		}
		return false;
	}
}
