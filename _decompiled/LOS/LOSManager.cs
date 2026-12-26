using System.Collections.Generic;
using UnityEngine;

namespace LOS;

[ExecuteInEditMode]
public class LOSManager : MonoBehaviour
{
	public enum PhysicsOpt
	{
		Physics_3D,
		Physics_2D
	}

	public PhysicsOpt physicsOpt;

	public float viewboxExtension = 1.01f;

	public bool debugMode;

	private static LOSManager _instance;

	private List<LOSObstacle> _obstacles;

	private List<LOSLightBase> _lights;

	private Transform _losCameraTrans;

	private LOSCamera _losCamera;

	private bool _isDirty;

	[HideInInspector]
	public Vector2 halfViewboxSize => losCamera.halfViewboxSize;

	[HideInInspector]
	public bool is2D => physicsOpt == PhysicsOpt.Physics_2D;

	public static LOSManager instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType<LOSManager>();
				if (_instance == null)
				{
					GameObject obj = new GameObject
					{
						name = "LOSManager"
					};
					_instance = obj.AddComponent<LOSManager>();
					Object.DontDestroyOnLoad(obj);
					_instance.Init();
				}
			}
			return _instance;
		}
	}

	public List<LOSObstacle> obstacles
	{
		get
		{
			if (_obstacles == null)
			{
				_obstacles = new List<LOSObstacle>();
			}
			return _obstacles;
		}
	}

	public List<LOSLightBase> lights
	{
		get
		{
			if (_lights == null)
			{
				_lights = new List<LOSLightBase>();
			}
			return _lights;
		}
	}

	private List<LOSCamera.ViewBoxLine> viewbox => losCamera.viewbox;

	public List<Vector3> viewboxCorners => losCamera.viewboxCorners;

	public LOSCamera losCamera
	{
		get
		{
			if (_losCamera == null)
			{
				LOSCamera[] array = Object.FindObjectsOfType<LOSCamera>();
				if (array.Length == 0)
				{
					Debug.LogError("No LOSCamera is found in the scene! Please remember to attach LOSCamera to the camera gameobjeect.");
				}
				else if (array.Length == 1)
				{
					_losCamera = array[0];
				}
				else if (array.Length > 1)
				{
					Debug.LogError("More than 1 LOSCamera found!");
				}
			}
			return _losCamera;
		}
	}

	public Transform losCameraTrans
	{
		get
		{
			if (_losCameraTrans == null)
			{
				_losCameraTrans = losCamera.transform;
			}
			return _losCameraTrans;
		}
	}

	public static LOSManager TryGetInstance()
	{
		return _instance;
	}

	private void Start()
	{
		Init();
	}

	private void LateUpdate()
	{
		UpdateLights();
	}

	private void OnEnable()
	{
		for (int i = 0; i < lights.Count; i++)
		{
			lights[i].ToggleOnOff(on: true);
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < lights.Count; i++)
		{
			if (lights[i] != null)
			{
				lights[i].ToggleOnOff(on: false);
			}
		}
	}

	public void UpdateLights()
	{
		if (losCamera != null && losCamera.CheckDirty())
		{
			UpdateViewingBox();
		}
		for (int i = 0; i < lights.Count; i++)
		{
			lights[i].TryDraw();
		}
		UpdatePreviousInfo();
	}

	private void UpdatePreviousInfo()
	{
		_isDirty = false;
		if (losCamera != null)
		{
			losCamera.UpdatePreviousInfo();
		}
		foreach (LOSObstacle obstacle in obstacles)
		{
			obstacle.UpdatePreviousInfo();
		}
	}

	private void Init()
	{
		_instance = this;
		UpdateViewingBox();
	}

	private void UpdateViewingBox()
	{
		if (losCamera != null)
		{
			losCamera.UpdateViewingBox();
		}
	}

	public void AddObstacle(LOSObstacle obstacle)
	{
		if (!obstacles.Contains(obstacle))
		{
			_isDirty = true;
			obstacles.Add(obstacle);
		}
	}

	public void RemoveObstacle(LOSObstacle obstacle)
	{
		obstacles.Remove(obstacle);
		_isDirty = true;
	}

	public void AddLight(LOSLightBase light)
	{
		if (!lights.Contains(light))
		{
			lights.Add(light);
		}
	}

	public void RemoveLight(LOSLightBase light)
	{
		lights.Remove(light);
	}

	public bool CheckDirty()
	{
		if (_isDirty)
		{
			return true;
		}
		bool result = false;
		foreach (LOSObstacle obstacle in obstacles)
		{
			if (!obstacle.isStatic && obstacle.CheckDirty())
			{
				result = true;
			}
		}
		if (!Application.isPlaying)
		{
			UpdatePreviousInfo();
		}
		return result;
	}

	public Vector3 GetPointForRadius(Vector3 origin, Vector3 direction, float radius)
	{
		float magnitude = direction.magnitude;
		float x = radius * direction.x / magnitude + origin.x;
		float y = radius * direction.y / magnitude + origin.y;
		return new Vector3(x, y, 0f);
	}
}
