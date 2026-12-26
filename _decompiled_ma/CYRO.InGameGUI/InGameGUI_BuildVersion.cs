using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CYRO.InGameGUI;

public class InGameGUI_BuildVersion : MonoBehaviour
{
	public float _hierarchyWidth = 175f;

	public float _inspectorWidth = 175f;

	private GameObject _selectedGameObject;

	private GameObject _topArrayParentObject;

	private static string _topParentTag = "CYRO_TopParent";

	private Vector2 scrollView = Vector2.zero;

	private List<Transform> expandedObjects = new List<Transform>();

	public UpdateType _updateType;

	[HideInInspector]
	public float _updateTime = 1f;

	private bool searchingForObjects;

	private string currentSearch = "";

	private Transform[] transforms;

	private void Start()
	{
		_topArrayParentObject = GameObject.FindGameObjectWithTag(_topParentTag);
		if (_topArrayParentObject == null)
		{
			Debug.LogError("There is no Master parent object which contains every object in the scene with the tag: " + _topParentTag + ". Please assign this.");
		}
		else
		{
			SetTransforms();
		}
	}

	public Transform[] GetAllObjectsFromScene()
	{
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		List<Transform> list3 = new List<Transform>();
		list.Add(_topArrayParentObject.transform);
		int num = 0;
		while (num < 25)
		{
			foreach (Transform item in list)
			{
				if (list2.Contains(item))
				{
					continue;
				}
				int childCount = item.childCount;
				if (childCount != 0)
				{
					for (int i = 0; i < childCount; i++)
					{
						list3.Add(item.GetChild(i));
					}
					list2.Add(item);
				}
			}
			num++;
			if (list3.Count == 0)
			{
				break;
			}
			list.AddRange(list3);
			list3.Clear();
		}
		return list.ToArray();
	}

	private void OnGUI()
	{
		GUI.Box(new Rect(0f, 0f, _hierarchyWidth, Screen.height), "");
		GUILayout.BeginHorizontal("box");
		currentSearch = GUILayout.TextField(currentSearch, GUILayout.Width(_hierarchyWidth - 20f - 40f));
		GUILayout.FlexibleSpace();
		if (currentSearch != "")
		{
			searchingForObjects = true;
		}
		else
		{
			searchingForObjects = false;
		}
		if (GUILayout.Button("Clear"))
		{
			currentSearch = "";
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginArea(new Rect(0f, 30f, _hierarchyWidth, Screen.height - 20));
		GUILayout.BeginHorizontal();
		scrollView = GUILayout.BeginScrollView(scrollView);
		Transform[] array = transforms;
		foreach (Transform transform in array)
		{
			if (!searchingForObjects)
			{
				if (transform != null && transform.parent == null)
				{
					ShowObject(transform, transforms);
				}
			}
			else if (transform.name.Contains(currentSearch))
			{
				GUI.backgroundColor = (transform.gameObject.activeInHierarchy ? Color.green : Color.red);
				if (GUILayout.Button(transform.name))
				{
					_selectedGameObject = transform.gameObject;
				}
				GUI.backgroundColor = Color.white;
			}
			GUI.backgroundColor = Color.white;
		}
		GUILayout.EndScrollView();
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		GUI.Box(new Rect((float)Screen.width - _inspectorWidth, 0f, _inspectorWidth, Screen.height), "");
		if (_selectedGameObject != null)
		{
			GUI.BeginGroup(new Rect((float)Screen.width - _inspectorWidth, 0f, _inspectorWidth, Screen.height));
			InspectorHeader_Build.Init(new Rect(0f, 0f, (float)Screen.width - _inspectorWidth, 40f), _selectedGameObject, this);
			InspectorTransform_Build.Init(new Rect(5f, 40f, _inspectorWidth - 10f, 100f), _selectedGameObject.transform, this);
			Component[] array2 = ReturnComponentsWithoutMonos();
			MonoBehaviour[] components = _selectedGameObject.GetComponents<MonoBehaviour>();
			for (int j = 0; j < array2.Length; j++)
			{
				InspectorComponent_Build.Init(new Rect(10f, 220f + (float)j * 50f, _inspectorWidth - 20f, 30f), array2[j], this);
			}
			for (int k = 0; k < components.Length; k++)
			{
				InspectorComponent_Build.Init(new Rect(10f, 220f + (float)k * 50f, _inspectorWidth - 20f, 30f), components[k], this);
			}
			GUI.EndGroup();
		}
	}

	private GUIStyle GetGUIStyle(string nameOf)
	{
		GUIStyle[] customStyles = GUI.skin.customStyles;
		foreach (GUIStyle gUIStyle in customStyles)
		{
			if (gUIStyle.name == nameOf)
			{
				return gUIStyle;
			}
		}
		return null;
	}

	private int CheckForObjectsWithParent(Transform parent, Transform[] transforms)
	{
		int num = 0;
		foreach (Transform transform in transforms)
		{
			if (transform != null && transform.parent == parent.transform)
			{
				num++;
			}
		}
		return num;
	}

	private void ShowObject(Transform parent, Transform[] transforms)
	{
		if (CheckForObjectsWithParent(parent, transforms) > 0)
		{
			bool flag = false;
			GUILayout.BeginHorizontal();
			GUI.backgroundColor = Color.white;
			if (GUILayout.Button(IsEntryOpen(parent) ? "-" : "+", GUILayout.Width(20f), GUILayout.Height(20f)))
			{
				if (!expandedObjects.Contains(parent))
				{
					expandedObjects.Add(parent);
					flag = true;
				}
				if (expandedObjects.Contains(parent) && !flag)
				{
					expandedObjects.Remove(parent);
					flag = true;
				}
				transforms = GetAllObjectsFromScene();
			}
			GUI.backgroundColor = (parent.gameObject.activeInHierarchy ? Color.green : Color.red);
			if (GUILayout.Button(parent.name, GUILayout.Height(20f)))
			{
				_selectedGameObject = parent.gameObject;
			}
			GUI.backgroundColor = Color.white;
			GUILayout.EndHorizontal();
			if (!IsEntryOpen(parent))
			{
				return;
			}
			GUILayout.BeginHorizontal();
			GUILayout.Space(20f);
			GUILayout.BeginVertical();
			Transform[] array = transforms;
			foreach (Transform transform in array)
			{
				if (transform != null && transform.parent == parent.transform)
				{
					GUI.backgroundColor = (transform.gameObject.activeInHierarchy ? Color.green : Color.red);
					ShowObject(transform, transforms);
					GUI.backgroundColor = Color.white;
				}
			}
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
		}
		else
		{
			GUILayout.BeginHorizontal();
			if (GUILayout.Button(parent.name, GUILayout.Width(_hierarchyWidth / 2f)))
			{
				_selectedGameObject = parent.gameObject;
			}
			GUILayout.EndHorizontal();
		}
	}

	private bool IsEntryOpen(Transform parent)
	{
		if (expandedObjects.Contains(parent))
		{
			return true;
		}
		return false;
	}

	private IEnumerator WaitFrames()
	{
		yield return new WaitForSeconds(_updateTime);
		transforms = GetAllObjectsFromScene();
		StartCoroutine("WaitFrames");
	}

	public void SetTransforms()
	{
		StopCoroutine("WaitFrames");
		transforms = GetAllObjectsFromScene();
		StartCoroutine("WaitFrames");
	}

	public MonoBehaviour[] ReturnMonoBehaviours()
	{
		return _selectedGameObject.GetComponents<MonoBehaviour>();
	}

	public Component[] ReturnComponentsWithoutMonos()
	{
		MonoBehaviour[] array = ReturnMonoBehaviours();
		List<Component> list = new List<Component>(_selectedGameObject.GetComponents<Component>());
		MonoBehaviour[] array2 = array;
		foreach (MonoBehaviour monoBehaviour in array2)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].name == monoBehaviour.name)
				{
					list.RemoveAt(j);
				}
			}
		}
		return list.ToArray();
	}
}
