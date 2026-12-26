using System.Collections.Generic;
using UnityEngine;

namespace LOS;

public abstract class LOSLightBase : LOSObjectBase
{
	protected struct LOSRaycastHit
	{
		public Vector3 point;

		public Vector3 normal;

		public float distance;

		public GameObject hitGo;
	}

	[Tooltip("The angle of the light cone. 0 means every direction.")]
	public float coneAngle;

	[Tooltip("The direction that the light is facing. Measured in degrees, counting from direction (1, 0)")]
	public float faceAngle;

	protected float _previousFaceAngle;

	protected float _previousLightAngle;

	protected float _startAngle;

	protected float _endAngle;

	[Tooltip("The precision of the light collision test. Measured in degrees.")]
	protected float degreeStep = 20f;

	[Tooltip("Draws the light in invert mode or not.")]
	public bool invertMode;

	[Tooltip("The layers that the light will interact with.")]
	public LayerMask obstacleLayer;

	protected float _raycastDistance;

	public Color color = Color.yellow;

	public Material material;

	public int orderInLayer;

	public int sortingLayer;

	public bool Draw;

	protected Color _previousColor;

	protected int _previousOrderInLayer;

	protected int _previousSortingLayer;

	protected Mesh _mesh;

	protected LayerMask _previousObstacleLayer;

	protected bool _previousInvertMode;

	protected float _previousDegreeStep;

	protected LOSCamera _losCamera;

	protected override void Awake()
	{
		base.Awake();
		coneAngle = SMath.ClampDegree0To360(coneAngle);
		faceAngle = SMath.ClampDegree0To360(faceAngle);
		MeshFilter meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		if (_mesh == null)
		{
			_mesh = new Mesh();
			meshFilter.mesh = _mesh;
		}
		_losCamera = LOSManager.instance.losCamera;
		Vector2 screenSizeInWorld = SHelper.GetScreenSizeInWorld(_losCamera.unityCamera);
		_raycastDistance = Mathf.Sqrt(screenSizeInWorld.x * screenSizeInWorld.x + screenSizeInWorld.y * screenSizeInWorld.y);
	}

	protected virtual void OnEnable()
	{
		LOSManager.instance.AddLight(this);
		if (GetComponent<Renderer>() != null)
		{
			GetComponent<Renderer>().enabled = true;
		}
	}

	protected virtual void OnDisable()
	{
		if (LOSManager.TryGetInstance() != null)
		{
			LOSManager.instance.RemoveLight(this);
		}
		if (GetComponent<Renderer>() != null)
		{
			GetComponent<Renderer>().enabled = false;
		}
	}

	private void Start()
	{
		if (GetComponent<Renderer>() == null)
		{
			base.gameObject.AddComponent<MeshRenderer>();
		}
		UpdateSortingOrder();
		UpdateSortingLayer();
		GetComponent<Renderer>().material = material;
		TryDraw();
	}

	public void ToggleOnOff(bool on)
	{
		if ((bool)GetComponent<Renderer>())
		{
			GetComponent<Renderer>().enabled = on;
		}
	}

	public void TryDraw()
	{
		if (LOSManager.instance.CheckDirty() || CheckDirty() || CheckColorDirty() || Draw)
		{
			UpdatePreviousInfo();
			DoDraw();
			Draw = false;
		}
		if (CheckColorDirty())
		{
			UpdateColor();
		}
		if (CheckSortingLayerDirty())
		{
			UpdateSortingLayer();
		}
		if (CheckRenderQueueDirty())
		{
			UpdateSortingOrder();
		}
	}

	public bool CheckDegreeWithinCone(float degree)
	{
		if (coneAngle == 0f)
		{
			return true;
		}
		float num = faceAngle - coneAngle / 2f;
		float num2 = faceAngle + coneAngle / 2f;
		if (degree > num2)
		{
			return false;
		}
		if (num < 0f)
		{
			num = SMath.ClampDegree0To360(num);
		}
		return degree > num;
	}

	protected virtual void ForwardDraw()
	{
	}

	protected virtual void InvertDraw()
	{
	}

	protected virtual float GetMaxLightLength()
	{
		return 0f;
	}

	public override void UpdatePreviousInfo()
	{
		base.UpdatePreviousInfo();
		_previousFaceAngle = SMath.ClampDegree0To360(faceAngle);
		_previousLightAngle = SMath.ClampDegree0To360(coneAngle);
		_previousColor = color;
		_previousObstacleLayer = obstacleLayer;
		_previousInvertMode = invertMode;
		_previousDegreeStep = degreeStep;
	}

	public override bool CheckDirty()
	{
		if ((isStatic || (_previousPosition.Equals(base.position) && _previousFaceAngle.Equals(faceAngle) && _previousLightAngle.Equals(coneAngle))) && (int)_previousObstacleLayer == (int)obstacleLayer && _previousInvertMode == invertMode)
		{
			return _previousDegreeStep != degreeStep;
		}
		return true;
	}

	private bool CheckColorDirty()
	{
		return _previousColor != color;
	}

	private bool CheckSortingLayerDirty()
	{
		return _previousSortingLayer != sortingLayer;
	}

	private bool CheckRenderQueueDirty()
	{
		return _previousOrderInLayer != orderInLayer;
	}

	private void DoDraw()
	{
		_startAngle = ((coneAngle == 0f) ? 0f : (faceAngle - coneAngle / 2f));
		_endAngle = ((coneAngle == 0f) ? 360f : (faceAngle + coneAngle / 2f));
		if (invertMode)
		{
			InvertDraw();
		}
		else
		{
			ForwardDraw();
		}
	}

	protected void AddNewTrianglesBetweenPoints2Corners(List<int> triangles, List<Vector3> vertices, int pointAIndex, int pointBIndex, bool give4CornersWhenAEqualsB = false)
	{
		Vector3 pointA = vertices[pointAIndex] + base.position;
		Vector3 pointB = vertices[pointBIndex] + base.position;
		List<Vector3> viewboxCornersBetweenPoints = _losCamera.GetViewboxCornersBetweenPoints(pointA, pointB, base.position, give4CornersWhenAEqualsB);
		switch (viewboxCornersBetweenPoints.Count)
		{
		case 1:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			AddNewTriangle(triangles, pointAIndex, pointBIndex, correctCornerIndex);
			break;
		}
		case 2:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			int correctCornerIndex2 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[1], 1);
			AddNewTriangle(triangles, pointAIndex, pointBIndex, correctCornerIndex2);
			AddNewTriangle(triangles, pointAIndex, correctCornerIndex2, correctCornerIndex);
			break;
		}
		default:
			Debug.LogError("LOS Light: Invalid number of corners: " + viewboxCornersBetweenPoints.Count);
			break;
		case 0:
			break;
		}
	}

	protected void AddNewTrianglesBetweenPoints4Corners(List<int> triangles, List<Vector3> vertices, int pointAIndex, int pointBIndex, int centerIndex, bool give4CornersWhenAEqualB = false)
	{
		Vector3 pointA = vertices[pointAIndex] + base.position;
		Vector3 pointB = vertices[pointBIndex] + base.position;
		List<Vector3> viewboxCornersBetweenPoints = _losCamera.GetViewboxCornersBetweenPoints(pointA, pointB, base.position, give4CornersWhenAEqualB);
		switch (viewboxCornersBetweenPoints.Count)
		{
		case 0:
			AddNewTriangle(triangles, pointAIndex, centerIndex, pointBIndex);
			break;
		case 1:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			AddNewTriangle(triangles, pointAIndex, centerIndex, pointBIndex);
			AddNewTriangle(triangles, pointAIndex, pointBIndex, correctCornerIndex);
			break;
		}
		case 2:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			int correctCornerIndex2 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[1], 1);
			AddNewTriangle(triangles, pointAIndex, centerIndex, correctCornerIndex);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex2, correctCornerIndex);
			AddNewTriangle(triangles, correctCornerIndex2, centerIndex, pointBIndex);
			break;
		}
		case 3:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			int correctCornerIndex2 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[1], 1);
			int correctCornerIndex3 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[2], 1);
			AddNewTriangle(triangles, pointAIndex, centerIndex, correctCornerIndex);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex2, correctCornerIndex);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex3, correctCornerIndex2);
			AddNewTriangle(triangles, correctCornerIndex3, centerIndex, pointBIndex);
			break;
		}
		case 4:
		{
			int correctCornerIndex = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[0], 1);
			int correctCornerIndex2 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[1], 1);
			int correctCornerIndex3 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[2], 1);
			int correctCornerIndex4 = GetCorrectCornerIndex(vertices, viewboxCornersBetweenPoints[3], 1);
			AddNewTriangle(triangles, pointAIndex, centerIndex, correctCornerIndex);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex2, correctCornerIndex);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex3, correctCornerIndex2);
			AddNewTriangle(triangles, centerIndex, correctCornerIndex4, correctCornerIndex3);
			AddNewTriangle(triangles, correctCornerIndex4, centerIndex, pointBIndex);
			break;
		}
		default:
			Debug.LogError("LOS Light: Invalid number of corners: " + viewboxCornersBetweenPoints.Count);
			break;
		}
	}

	protected float GetMinRaycastDistance()
	{
		return ((Vector3)SHelper.GetScreenSizeInWorld(_losCamera.unityCamera)).magnitude;
	}

	protected void AddNewTriangle(List<int> triangles, int v0, int v1, int v2)
	{
		triangles.Add(v0);
		triangles.Add(v1);
		triangles.Add(v2);
	}

	protected int GetCorrectCornerIndex(List<Vector3> vertices, Vector3 corner, int cornersStartIndex)
	{
		for (int i = cornersStartIndex; i < cornersStartIndex + 4; i++)
		{
			if (vertices[i] == corner - base.position)
			{
				return i;
			}
		}
		return -1;
	}

	protected void DebugDraw(List<Vector3> meshVertices, List<int> triangles, Color color, float time)
	{
		int num;
		for (num = 0; num < triangles.Count; num++)
		{
			Debug.DrawLine(meshVertices[triangles[num]], meshVertices[triangles[++num]], color, time);
			Debug.DrawLine(meshVertices[triangles[num]], meshVertices[triangles[++num]], color, time);
			Debug.DrawLine(meshVertices[triangles[num]], meshVertices[triangles[num - 2]], color, time);
		}
	}

	protected bool LOSRaycast(Vector3 direction, out LOSRaycastHit hit, float distance)
	{
		hit = default(LOSRaycastHit);
		if (LOSManager.instance.physicsOpt == LOSManager.PhysicsOpt.Physics_3D)
		{
			if (Physics.Raycast(base.position, direction, out var hitInfo, distance, obstacleLayer))
			{
				hit.point = hitInfo.point;
				hit.normal = hitInfo.normal;
				hit.distance = hitInfo.distance;
				hit.hitGo = hitInfo.collider.gameObject;
				return true;
			}
		}
		else
		{
			RaycastHit2D raycastHit2D = Physics2D.Raycast(base.position, direction, distance, obstacleLayer);
			if (raycastHit2D.collider != null)
			{
				hit.point = raycastHit2D.point;
				hit.normal = raycastHit2D.normal;
				hit.distance = raycastHit2D.distance;
				hit.hitGo = raycastHit2D.collider.gameObject;
				return true;
			}
		}
		return false;
	}

	protected bool CheckRaycastHit(LOSRaycastHit hit, float distance)
	{
		Vector3 point = hit.point;
		return _losCamera.CheckPointWithinViewingBox(point, distance);
	}

	protected void UpdateColor()
	{
		_previousColor = color;
		Color32[] array = new Color32[_mesh.vertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = color;
		}
		_mesh.colors32 = array;
	}

	protected void UpdateSortingLayer()
	{
		GetComponent<Renderer>().sortingLayerID = sortingLayer;
		_previousSortingLayer = sortingLayer;
	}

	protected void UpdateSortingOrder()
	{
		GetComponent<Renderer>().sortingOrder = orderInLayer;
		_previousOrderInLayer = orderInLayer;
	}

	protected void UpdateUVs(Vector3[] vertices)
	{
		Vector2[] array = new Vector2[vertices.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float target = vertices[i].x / GetMaxLightLength() / 2f + 0.5f;
			float target2 = vertices[i].y / GetMaxLightLength() / 2f + 0.5f;
			target = SMath.Clamp(0f, target, 1f);
			target2 = SMath.Clamp(0f, target2, 1f);
			array[i] = new Vector2(target, target2);
		}
		_mesh.uv = array;
	}

	protected void DeployMesh(List<Vector3> vertices, List<int> triangles)
	{
		_mesh.Clear();
		Vector3[] vertices2 = vertices.ToArray();
		_mesh.vertices = vertices2;
		_mesh.triangles = triangles.ToArray();
		UpdateColor();
		UpdateUVs(vertices2);
	}
}
