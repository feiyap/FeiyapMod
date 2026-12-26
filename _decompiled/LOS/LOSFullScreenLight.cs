using System.Collections.Generic;
using UnityEngine;

namespace LOS;

public class LOSFullScreenLight : LOSLightBase
{
	public override bool CheckDirty()
	{
		if (!base.CheckDirty())
		{
			return _losCamera.CheckDirty();
		}
		return true;
	}

	protected override float GetMaxLightLength()
	{
		return LOSManager.instance.halfViewboxSize.x;
	}

	protected override void ForwardDraw()
	{
		List<Vector3> list = new List<Vector3>();
		List<int> triangles = new List<int>();
		bool flag = false;
		Vector3 direction = Vector3.zero;
		Vector3 vector = Vector3.zero;
		object obj = null;
		float minRaycastDistance = GetMinRaycastDistance();
		int num = -1;
		int num2 = -1;
		Vector3 vector2 = Vector3.zero;
		list.Add(Vector3.zero);
		foreach (Vector3 viewboxCorner in LOSManager.instance.viewboxCorners)
		{
			list.Add(viewboxCorner - base.position);
		}
		for (float num3 = _startAngle; num3 < _endAngle; num3 += degreeStep)
		{
			direction = SMath.DegreeToUnitVector(num3);
			if (LOSRaycast(direction, out var hit, minRaycastDistance) && CheckRaycastHit(hit, 0f))
			{
				Vector3 point = hit.point;
				object hitGo = hit.hitGo;
				Vector3 normal = hit.normal;
				if (num3 == _startAngle)
				{
					flag = true;
					list.Add(point - base.position);
					num2 = num;
					num = list.Count - 1;
				}
				else if (obj != hitGo)
				{
					if (obj == null)
					{
						Vector3 collisionPointWithViewBox = _losCamera.GetCollisionPointWithViewBox(base.position, direction);
						list.Add(collisionPointWithViewBox - base.position);
						num2 = num;
						num = list.Count - 1;
						AddNewTrianglesBetweenPoints4Corners(triangles, list, num2, num, 0);
						list.Add(point - base.position);
						num2 = num;
						num = list.Count - 1;
					}
					else
					{
						list.Add(vector2 - base.position);
						num2 = num;
						num = list.Count - 1;
						AddNewTriangle(triangles, 0, num, num2);
						list.Add(point - base.position);
						num2 = num;
						num = list.Count - 1;
						AddNewTriangle(triangles, 0, num, num2);
					}
				}
				else if (vector != normal)
				{
					list.Add(vector2 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
					list.Add(point - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
				}
				obj = hitGo;
				vector2 = point;
				vector = normal;
			}
			else
			{
				if (num3 == _startAngle)
				{
					Vector3 collisionPointWithViewBox2 = _losCamera.GetCollisionPointWithViewBox(base.position, direction);
					list.Add(collisionPointWithViewBox2 - base.position);
					num2 = num;
					num = list.Count - 1;
				}
				else if (obj != null)
				{
					list.Add(vector2 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
					Vector3 collisionPointWithViewBox3 = _losCamera.GetCollisionPointWithViewBox(base.position, direction);
					list.Add(collisionPointWithViewBox3 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
				}
				obj = null;
			}
		}
		if (coneAngle == 0f)
		{
			if (obj == null)
			{
				if (flag)
				{
					Vector3 collisionPointWithViewBox4 = _losCamera.GetCollisionPointWithViewBox(base.position, direction);
					list.Add(collisionPointWithViewBox4 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num2, num, 0, give4CornersWhenAEqualB: true);
				}
				else
				{
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num, 5, 0, give4CornersWhenAEqualB: true);
				}
			}
			else
			{
				list.Add(vector2 - base.position);
				num2 = num;
				num = list.Count - 1;
				AddNewTriangle(triangles, 0, num, num2);
				AddNewTriangle(triangles, 0, 5, num);
			}
		}
		else if (obj == null)
		{
			Vector3 collisionPointWithViewBox5 = _losCamera.GetCollisionPointWithViewBox(base.position, direction);
			list.Add(collisionPointWithViewBox5 - base.position);
			num2 = num;
			num = list.Count - 1;
			AddNewTrianglesBetweenPoints4Corners(triangles, list, num2, num, 0);
		}
		else
		{
			list.Add(vector2 - base.position);
			num2 = num;
			num = list.Count - 1;
			AddNewTriangle(triangles, 0, num, num2);
		}
		DeployMesh(list, triangles);
	}

	protected override void InvertDraw()
	{
		List<Vector3> list = new List<Vector3>();
		List<int> triangles = new List<int>();
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 vector3 = Vector3.zero;
		Vector3 vector4 = Vector3.zero;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		int num7 = -1;
		int num8 = 0;
		LOSRaycastHit lOSRaycastHit = default(LOSRaycastHit);
		list.Add(Vector3.zero);
		foreach (Vector3 viewboxCorner in LOSManager.instance.viewboxCorners)
		{
			list.Add(viewboxCorner - base.position);
		}
		for (float num9 = _startAngle; num9 < _endAngle; num9 += degreeStep)
		{
			Vector3 vector5 = SMath.DegreeToUnitVector(num9);
			if (num9 == _startAngle)
			{
				zero = _losCamera.GetCollisionPointWithViewBox(base.position, vector5);
				list.Add(zero - base.position);
				num = list.Count - 1;
			}
			else if (num9 + degreeStep >= _endAngle)
			{
				zero2 = _losCamera.GetCollisionPointWithViewBox(base.position, vector5);
				list.Add(zero2 - base.position);
				num2 = list.Count - 1;
			}
			if (LOSRaycast(vector5, out var hit, _raycastDistance) && CheckRaycastHit(hit, 0f))
			{
				Vector3 vector6 = hit.point;
				GameObject hitGo = hit.hitGo;
				Vector3 normal = hit.normal;
				if (num9 == _startAngle)
				{
					num3 = num;
					list.Add(vector6 - base.position);
					num6 = num5;
					num5 = list.Count - 1;
					num8++;
					if (num9 == 0f)
					{
						num7 = num5;
						gameObject3 = hitGo;
						vector2 = normal;
					}
				}
				else if (num9 + degreeStep >= _endAngle)
				{
					num4 = num3;
					num3 = num2;
					if (gameObject != hitGo && null != gameObject)
					{
						num8 = 1;
						if (_startAngle == 0f && _endAngle == 360f)
						{
							list.Add(vector3 - base.position);
							num6 = num5;
							num5 = list.Count - 1;
							if (num7 != -1)
							{
								AddNewTriangle(triangles, num5, num7, num);
							}
							AddNewTriangle(triangles, num6, num5, num);
							AddNewTrianglesBetweenPoints4Corners(triangles, list, num4, num, num6);
						}
					}
					else if (vector != normal)
					{
						list.Add(vector6 - base.position);
						num6 = num5;
						num5 = list.Count - 1;
						gameObject2 = gameObject;
					}
					else
					{
						list.Add(vector6 - base.position);
						num6 = num5;
						num5 = list.Count - 1;
						num8++;
					}
				}
				else if (null == gameObject)
				{
					Vector3 collisionPointWithViewBox = _losCamera.GetCollisionPointWithViewBox(base.position, vector4);
					list.Add(collisionPointWithViewBox - base.position);
					num4 = num3;
					num3 = list.Count - 1;
					vector6 = GetToleratedHitPointColliderInOut(vector4, hit);
					list.Add(vector6 - base.position);
					num6 = num5;
					num5 = list.Count - 1;
					num8++;
				}
				else if (gameObject != hitGo)
				{
					num8 = 1;
					Vector3 collisionPointWithViewBox2 = _losCamera.GetCollisionPointWithViewBox(base.position, vector5);
					list.Add(collisionPointWithViewBox2 - base.position);
					num4 = num3;
					num3 = list.Count - 1;
					list.Add(vector3 - base.position);
					num6 = num5;
					num5 = list.Count - 1;
					AddNewTriangle(triangles, num6, num5, num4);
					Vector3 toleratedHitPointColliderOrNormalChange = GetToleratedHitPointColliderOrNormalChange(vector4, lOSRaycastHit, vector5, hit);
					list.Add(toleratedHitPointColliderOrNormalChange - base.position);
					int v = list.Count - 1;
					list.Add(vector6 - base.position);
					num6 = num5;
					num5 = list.Count - 1;
					AddNewTriangle(triangles, num6, v, num5);
					AddNewTriangle(triangles, num6, num5, num3);
					Vector3 vector7 = list[num6] + base.position;
					Vector3 vector8 = list[num4] + base.position;
					Vector3 vector9 = collisionPointWithViewBox2 - vector7;
					if (SMath.GetDegreeBetweenIndexVector((vector8 - vector7).normalized, vector9.normalized) < 0f)
					{
						AddNewTriangle(triangles, num4, num6, num3);
						AddNewTrianglesBetweenPoints2Corners(triangles, list, num4, num3);
					}
					else
					{
						AddNewTrianglesBetweenPoints2Corners(triangles, list, num4, num6);
					}
				}
				else
				{
					if (vector != normal)
					{
						list.Add(vector3 - base.position);
						num6 = num5;
						num5 = list.Count - 1;
						AddNewTriangle(triangles, num5, num3, num6);
						int v2 = num5;
						Vector3 toleratedHitPointColliderOrNormalChange2 = GetToleratedHitPointColliderOrNormalChange(vector4, lOSRaycastHit, vector5, hit);
						list.Add(toleratedHitPointColliderOrNormalChange2 - base.position);
						num6 = num5;
						num5 = list.Count - 1;
						list.Add(vector6 - base.position);
						num6 = num5;
						num5 = list.Count - 1;
						AddNewTriangle(triangles, v2, num5, num3);
						AddNewTriangle(triangles, v2, num6, num5);
					}
					num8++;
				}
				gameObject = hitGo;
				vector3 = vector6;
				vector = normal;
			}
			else
			{
				if (null != gameObject)
				{
					num8 = 0;
					Vector3 toleratedHitPointColliderInOut = GetToleratedHitPointColliderInOut(vector5, lOSRaycastHit);
					list.Add(toleratedHitPointColliderInOut - base.position);
					num6 = num5;
					num5 = list.Count - 1;
					AddNewTriangle(triangles, num5, num3, num6);
					Vector3 collisionPointWithViewBox3 = _losCamera.GetCollisionPointWithViewBox(base.position, vector5);
					list.Add(collisionPointWithViewBox3 - base.position);
					num4 = num3;
					num3 = list.Count - 1;
					Vector3 pointA = list[num4] + base.position;
					Vector3 pointB = list[num5] + base.position;
					List<Vector3> viewboxCornersBetweenPoints = _losCamera.GetViewboxCornersBetweenPoints(pointA, pointB, base.position, give4CornersWhenAEqualB: false);
					switch (viewboxCornersBetweenPoints.Count)
					{
					case 0:
						AddNewTriangle(triangles, num5, num3, num4);
						break;
					case 1:
					{
						int correctCornerIndex = GetCorrectCornerIndex(list, viewboxCornersBetweenPoints[0], 1);
						AddNewTriangle(triangles, num5, correctCornerIndex, num4);
						AddNewTriangle(triangles, num5, num3, correctCornerIndex);
						break;
					}
					case 2:
					{
						int correctCornerIndex = GetCorrectCornerIndex(list, viewboxCornersBetweenPoints[0], 1);
						int correctCornerIndex2 = GetCorrectCornerIndex(list, viewboxCornersBetweenPoints[1], 1);
						AddNewTriangle(triangles, num5, correctCornerIndex, num4);
						AddNewTriangle(triangles, num5, correctCornerIndex2, correctCornerIndex);
						AddNewTriangle(triangles, num5, num3, correctCornerIndex2);
						break;
					}
					}
				}
				gameObject = null;
			}
			vector4 = vector5;
			lOSRaycastHit = hit;
		}
		if (_startAngle == 0f && _endAngle == 360f)
		{
			if (gameObject != null)
			{
				if (num7 == -1)
				{
					Vector3 collisionPointWithViewBox4 = _losCamera.GetCollisionPointWithViewBox(base.position, new Vector3(1f, 0f, 0f));
					list.Add(collisionPointWithViewBox4 - base.position);
					int pointBIndex = list.Count - 1;
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num4, pointBIndex, num5);
					AddNewTriangle(triangles, num6, num5, num4);
				}
				else if (num8 > 1)
				{
					AddNewTriangle(triangles, num5, num7, num);
					AddNewTriangle(triangles, num6, num5, num4);
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num4, num, num5);
				}
				else if (num7 != -1 && gameObject3 == gameObject && gameObject2 == gameObject && vector2 == vector)
				{
					AddNewTriangle(triangles, num6, num5, num4);
					AddNewTriangle(triangles, num5, num7, num);
					AddNewTriangle(triangles, num5, num, num4);
				}
			}
		}
		else
		{
			AddNewTrianglesBetweenPoints4Corners(triangles, list, num2, num, 0);
			if (gameObject != null)
			{
				if (num8 >= 2)
				{
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num4, num2, num5);
					AddNewTriangle(triangles, num6, num5, num4);
				}
				else if (num4 >= 0)
				{
					AddNewTrianglesBetweenPoints4Corners(triangles, list, num4, num2, num6);
					AddNewTriangle(triangles, num5, num2, num6);
				}
			}
		}
		DeployMesh(list, triangles);
	}

	private Vector3 GetToleratedHitPointColliderInOut(Vector3 targetDirection, LOSRaycastHit hit)
	{
		return _trans.position + hit.distance * targetDirection.normalized;
	}

	private Vector3 GetToleratedHitPointColliderOrNormalChange(Vector3 direction1, LOSRaycastHit hit1, Vector3 direction2, LOSRaycastHit hit2)
	{
		float sqrMagnitude = (hit1.point - base.position).sqrMagnitude;
		float sqrMagnitude2 = (hit2.point - base.position).sqrMagnitude;
		if (sqrMagnitude > sqrMagnitude2)
		{
			return GetToleratedHitPointColliderInOut(direction1, hit2);
		}
		return GetToleratedHitPointColliderInOut(direction2, hit1);
	}

	private Vector3 GetToleranceHitPointNormalChange(Vector3 previousNormal, Vector3 hitpoint, Vector3 previousHitpoint)
	{
		float num = Mathf.Min(Mathf.Abs(previousHitpoint.x - hitpoint.x), Mathf.Abs(previousHitpoint.y - hitpoint.y));
		return hitpoint + previousNormal.normalized * num;
	}
}
