using System;
using UnityEngine;

public static class SMath
{
	public static Vector2 Vec3ToVec2(Vector3 origin)
	{
		return new Vector2(origin.x, origin.y);
	}

	public static Vector3 Vec2ToVec3(Vector2 origin, float z)
	{
		return new Vector3(origin.x, origin.y, z);
	}

	public static Vector3 Vec2ToVec3(Vector2 origin)
	{
		return new Vector3(origin.x, origin.y, 0f);
	}

	public static float Clamp(float min, float target, float max)
	{
		target = Mathf.Max(min, target);
		target = Mathf.Min(max, target);
		return target;
	}

	public static float GetManhattanDistance(Vector2 pos1, Vector2 pos2)
	{
		return Mathf.Abs(pos1.x - pos2.x) + Mathf.Abs(pos1.y - pos2.y);
	}

	public static Vector2 GetBezierPoint2(float ratio, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
	{
		float num = 1f - ratio;
		float num2 = ratio * ratio;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * ratio;
		return num4 * p0 + 3f * num3 * ratio * p1 + 3f * num * num2 * p2 + num5 * p3;
	}

	public static Vector2 GetBezierPoint2(float ratio, Vector2 p0, Vector2 p1, Vector2 p2)
	{
		return (1f - ratio) * (1f - ratio) * p0 + 2f * (1f - ratio) * ratio * p1 + ratio * ratio * p2;
	}

	public static Vector3 GetBezierPoint3(float ratio, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		return (1f - ratio) * (1f - ratio) * p0 + 2f * (1f - ratio) * ratio * p1 + ratio * ratio * p2;
	}

	public static float GetBezierPoint2Angle(float t, Vector2 p0, Vector2 p1, Vector2 p2)
	{
		Vector2 vector = new Vector2((1f - t) * p0.x + t * p1.x, (1f - t) * p0.y + t * p1.y);
		Vector2 vector2 = new Vector2((1f - t) * p1.x + t * p2.x, (1f - t) * p1.y + t * p2.y);
		float num = Mathf.Atan2(x: vector2.x - vector.x, y: vector2.y - vector.y);
		return 57.29578f * num;
	}

	public static PositionSituation GetPositionSituation(Vector2 a, Vector2 b, float tolerance)
	{
		Vector2 vector = a - b;
		if (vector.x > tolerance && vector.y > tolerance)
		{
			return PositionSituation.UpRight;
		}
		if (vector.x > tolerance && vector.y < 0f - tolerance)
		{
			return PositionSituation.DownRight;
		}
		if (vector.x < 0f - tolerance && vector.y > tolerance)
		{
			return PositionSituation.UpLeft;
		}
		if (vector.x < 0f - tolerance && vector.y < 0f - tolerance)
		{
			return PositionSituation.DownLeft;
		}
		if (vector.x > tolerance)
		{
			return PositionSituation.Up;
		}
		if (vector.x < 0f - tolerance)
		{
			return PositionSituation.Down;
		}
		if (vector.y > tolerance)
		{
			return PositionSituation.Right;
		}
		if (vector.y < 0f - tolerance)
		{
			return PositionSituation.Left;
		}
		return PositionSituation.Center;
	}

	public static Vector2 PositionSituationToVector(PositionSituation situation)
	{
		Vector2 result = Vector2.zero;
		switch (situation)
		{
		case PositionSituation.Up:
			result = new Vector2(0f, 1f);
			break;
		case PositionSituation.UpRight:
			result = new Vector2(0.75f, 0.75f);
			break;
		case PositionSituation.Right:
			result = new Vector2(1f, 0f);
			break;
		case PositionSituation.DownRight:
			result = new Vector2(0.75f, -0.75f);
			break;
		case PositionSituation.Down:
			result = new Vector2(0f, -1f);
			break;
		case PositionSituation.DownLeft:
			result = new Vector2(-0.75f, -0.75f);
			break;
		case PositionSituation.Left:
			result = new Vector2(-1f, 0f);
			break;
		case PositionSituation.UpLeft:
			result = new Vector2(-0.75f, 0.75f);
			break;
		}
		return result;
	}

	public static float GetDegreeBetweenIndexVector(Vector2 origin, Vector2 target)
	{
		float f = Mathf.Acos(origin.x * target.x + origin.y * target.y) * 57.29578f;
		Vector2 perpendicular = GetPerpendicular2(origin, isLeft: true);
		if (perpendicular.x * target.x + perpendicular.y * target.y > 0f)
		{
			return 0f - Mathf.Abs(f);
		}
		return Mathf.Abs(f);
	}

	public static Vector2 GetPerpendicular2(Vector2 origin, bool isLeft)
	{
		Vector2 zero = Vector2.zero;
		int quadrant = GetQuadrant(origin);
		if (isLeft)
		{
			switch (quadrant)
			{
			case 0:
				if (origin.y == 0f)
				{
					if (origin.x > 0f)
					{
						zero.y = 1f;
					}
					else
					{
						zero.y = -1f;
					}
				}
				else if (origin.y > 0f)
				{
					zero.x = -1f;
				}
				else
				{
					zero.x = 1f;
				}
				break;
			case 1:
			case 2:
				zero.x = -1f;
				zero.y = origin.x / origin.y;
				break;
			case 3:
			case 4:
				zero.x = 1f;
				zero.y = (0f - origin.x) / origin.y;
				break;
			}
		}
		else
		{
			switch (quadrant)
			{
			case 0:
				if (origin.y == 0f)
				{
					if (origin.x > 0f)
					{
						zero.y = -1f;
					}
					else
					{
						zero.y = 1f;
					}
				}
				else if (origin.y > 0f)
				{
					zero.x = 1f;
				}
				else
				{
					zero.x = -1f;
				}
				break;
			case 1:
			case 2:
				zero.x = 1f;
				zero.y = (0f - origin.x) / origin.y;
				break;
			case 3:
			case 4:
				zero.x = -1f;
				zero.y = origin.x / origin.y;
				break;
			}
		}
		return zero;
	}

	public static int GetQuadrant(Vector2 point)
	{
		if (point.x > 0f)
		{
			if (point.y > 0f)
			{
				return 1;
			}
			if (point.y == 0f)
			{
				return 0;
			}
			return 4;
		}
		if (point.x == 0f)
		{
			return 0;
		}
		if (point.y > 0f)
		{
			return 2;
		}
		if (point.y == 0f)
		{
			return 0;
		}
		return 3;
	}

	public static LineSituation IsBetween(Vector2 left, Vector2 target, Vector2 right)
	{
		if (Vector2.Dot(GetPerpendicular2(left, isLeft: true), target) < 0f)
		{
			if (Vector2.Dot(GetPerpendicular2(right, isLeft: true), target) > 0f)
			{
				return LineSituation.Between;
			}
			return LineSituation.OutRight;
		}
		return LineSituation.OutLeft;
	}

	public static float VectorToDegree(Vector2 v)
	{
		return ClampDegree0To360(Mathf.Atan2(v.y, v.x) * 57.29578f);
	}

	public static Vector2 DegreeToUnitVector(float degree)
	{
		float f = degree * ((float)Math.PI / 180f);
		return new Vector2(Mathf.Cos(f), Mathf.Sin(f));
	}

	public static float ClampDegree0To360(float degree)
	{
		while (degree >= 360f)
		{
			degree -= 360f;
		}
		while (degree < 0f)
		{
			degree += 360f;
		}
		return degree;
	}

	public static bool CheckSamePoint(Vector2 p1, Vector2 p2, float tolerance)
	{
		return CheckSamePoint(Vec2ToVec3(p1), Vec2ToVec3(p2), tolerance);
	}

	public static bool CheckSamePoint(Vector3 p1, Vector3 p2, float tolerance)
	{
		return (p1 - p2).sqrMagnitude <= tolerance * tolerance;
	}

	public static float CrossProduct2D(Vector2 p, Vector2 q)
	{
		return p.x * q.y - p.y * q.x;
	}

	public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles)
	{
		Vector3 vector = point - pivot;
		vector = Quaternion.Euler(angles) * vector;
		point = vector + pivot;
		return point;
	}
}
