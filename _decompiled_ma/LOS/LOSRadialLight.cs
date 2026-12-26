using System.Collections.Generic;
using UnityEngine;

namespace LOS;

public class LOSRadialLight : LOSLightBase
{
	public float radius = 5f;

	private float _previousRadius;

	private float _radius;

	[Tooltip("How frequent the light flashes. Measured by times / second. Should be positive")]
	public int flashFrequency;

	[Tooltip("How much will the light change by during flash. Should be positive")]
	public float flashOffset;

	private float _timeFromLastFlash;

	private bool _withinScreen;

	public bool IsPlayerLight;

	private int NonPlayerTime;

	public float timeFromLastFlash
	{
		get
		{
			return _timeFromLastFlash;
		}
		set
		{
			if (!Application.isPlaying)
			{
				_timeFromLastFlash = value;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		_radius = radius;
	}

	public void PlayerLight()
	{
		IsPlayerLight = true;
		degreeStep = 10f;
	}

	private void Update()
	{
		if (flashFrequency > 0 && flashOffset > 0f)
		{
			_timeFromLastFlash += Time.deltaTime;
			if (_timeFromLastFlash > 1f / (float)flashFrequency)
			{
				_timeFromLastFlash = 0f;
				_radius = Random.Range(radius - flashOffset, radius + flashOffset);
			}
		}
	}

	public override bool CheckDirty()
	{
		bool flag = SHelper.CheckWithinScreen(base.position, _losCamera.unityCamera, _radius) || !Application.isPlaying;
		bool result = (flag && (base.CheckDirty() || _radius != _previousRadius || _radius != radius) && radius > 0f) || (flag && !_withinScreen);
		_withinScreen = flag;
		return result;
	}

	public override void UpdatePreviousInfo()
	{
		base.UpdatePreviousInfo();
		_previousRadius = _radius;
		if (flashFrequency <= 0 || flashOffset <= 0f)
		{
			_radius = radius;
		}
	}

	protected override float GetMaxLightLength()
	{
		return _radius;
	}

	protected override void ForwardDraw()
	{
		if (!IsPlayerLight)
		{
			if (NonPlayerTime != 0)
			{
				NonPlayerTime--;
				return;
			}
			NonPlayerTime = 15;
		}
		List<Vector3> list = new List<Vector3>();
		List<int> triangles = new List<int>();
		bool flag = false;
		Vector3 direction = Vector3.zero;
		Vector3 vector = Vector3.zero;
		object obj = null;
		float distance = _radius;
		int num = -1;
		int num2 = -1;
		Vector3 vector2 = Vector3.zero;
		list.Add(Vector3.zero);
		for (float num3 = _startAngle; num3 < _endAngle; num3 += degreeStep)
		{
			direction = SMath.DegreeToUnitVector(num3);
			float distance2 = (Application.isPlaying ? _radius : float.MaxValue);
			if (LOSRaycast(direction, out var hit, distance) && CheckRaycastHit(hit, distance2))
			{
				Vector3 point = hit.point;
				GameObject hitGo = hit.hitGo;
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
						list.Add(point - base.position);
						num2 = num;
						num = list.Count - 1;
						AddNewTriangle(triangles, 0, num, num2);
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
					Vector3 pointForRadius = LOSManager.instance.GetPointForRadius(base.position, direction, distance);
					list.Add(pointForRadius - base.position);
					num2 = num;
					num = list.Count - 1;
				}
				else if (obj != null)
				{
					list.Add(vector2 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
					Vector3 pointForRadius2 = LOSManager.instance.GetPointForRadius(base.position, direction, distance);
					list.Add(pointForRadius2 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, num, num2);
				}
				else
				{
					Vector3 pointForRadius3 = LOSManager.instance.GetPointForRadius(base.position, direction, distance);
					list.Add(pointForRadius3 - base.position);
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
					Vector3 pointForRadius4 = LOSManager.instance.GetPointForRadius(base.position, direction, distance);
					list.Add(pointForRadius4 - base.position);
					num2 = num;
					num = list.Count - 1;
					AddNewTriangle(triangles, 0, 1, num);
				}
				else
				{
					AddNewTriangle(triangles, 0, 1, num);
				}
			}
			else
			{
				list.Add(vector2 - base.position);
				num2 = num;
				num = list.Count - 1;
				AddNewTriangle(triangles, 0, num, num2);
				AddNewTriangle(triangles, 0, 1, num);
			}
		}
		else if (obj == null)
		{
			Vector3 pointForRadius5 = LOSManager.instance.GetPointForRadius(base.position, direction, distance);
			list.Add(pointForRadius5 - base.position);
			num2 = num;
			num = list.Count - 1;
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
		Debug.LogError("Invert mode is not available in radial light");
	}
}
