using System;
using UnityEngine;

public static class SHelper
{
	public static Vector2 GetMousePositionInWorld2D()
	{
		return SMath.Vec3ToVec2(GetMousePositionInWorld());
	}

	public static Vector3 GetMousePositionInWorld()
	{
		float z = Mathf.Abs(Camera.main.transform.position.z);
		Vector3 mousePosition = Input.mousePosition;
		return Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, z));
	}

	public static Vector3 GetTouchPositionInWorld2D(Vector2 pos)
	{
		float z = Mathf.Abs(Camera.main.transform.position.z);
		return (Vector2)Camera.main.ScreenToWorldPoint(new Vector3(pos.x, pos.y, z));
	}

	public static Rect CreateRect(Vector2 p1, Vector2 p2)
	{
		float x = ((p1.x < p2.x) ? p1.x : p2.x);
		float y = ((p1.y < p2.y) ? p1.y : p2.y);
		float width = Mathf.Abs(p1.x - p2.x);
		float height = Mathf.Abs(p1.y - p2.y);
		return new Rect(x, y, width, height);
	}

	public static void SetAnimationTrigger(Animator animator, string toState, string triggerName)
	{
		if (!animator.GetCurrentAnimatorStateInfo(0).IsName(toState))
		{
			animator.SetTrigger(triggerName);
		}
	}

	public static bool Gamble(float successRate)
	{
		if (successRate >= 100f)
		{
			return true;
		}
		if (successRate <= 0f)
		{
			return false;
		}
		return (float)UnityEngine.Random.Range(0, 100) <= successRate;
	}

	public static Vector3 LockToPixel(Vector3 point)
	{
		point = Camera.main.WorldToScreenPoint(point);
		point.x = Mathf.Round(point.x);
		point.y = Mathf.Round(point.y);
		point = Camera.main.ScreenToWorldPoint(point);
		return point;
	}

	public static void FlipX2d(Transform trans)
	{
		Vector3 localEulerAngles = trans.localEulerAngles;
		localEulerAngles.y += 180f;
		trans.localEulerAngles = localEulerAngles;
	}

	public static Vector2 GetScreenSizeInWorld(Camera cam)
	{
		float orthographicSize = cam.orthographicSize;
		if (Camera.main == null)
		{
			return Vector2.zero;
		}
		float num = orthographicSize * Camera.main.aspect;
		return new Vector2(2f * num, 2f * orthographicSize);
	}

	public static bool CheckWithinScreen(Vector2 position, Camera camera, float distance)
	{
		Vector3 vector = camera.WorldToScreenPoint(new Vector2(position.x - distance, position.y - distance));
		Vector3 vector2 = camera.WorldToScreenPoint(position);
		float num = Math.Abs(vector2.x - vector.x);
		if (!(vector2.x + num <= 0f) && !(vector2.x - num >= (float)camera.pixelWidth) && !(vector2.y + num <= 0f))
		{
			return !(vector2.y - num >= (float)camera.pixelHeight);
		}
		return false;
	}

	public static bool CheckGameObjectInLayer(GameObject go, int layerMask)
	{
		return (layerMask & (1 << go.layer)) > 0;
	}
}
