using System.Collections.Generic;
using UnityEngine;

public class UIControllerSine : MonoBehaviour
{
	public Transform prefabHolder;

	public float openSpeed = 1f;

	public bool openAnimation = true;

	public AnimationCurve openCurve;

	private Transform[] prefabs;

	private List<Transform> lt;

	private int activeNumber;

	private ForceFieldController ffc;

	private float openCloseValue;

	private float openCloseCurve;

	private GameObject activeGameObject;

	private void Start()
	{
		lt = new List<Transform>();
		prefabs = prefabHolder.GetComponentsInChildren<Transform>(includeInactive: true);
		Transform[] array = prefabs;
		foreach (Transform transform in array)
		{
			if (transform.parent == prefabHolder)
			{
				lt.Add(transform);
			}
		}
		prefabs = lt.ToArray();
		EnableActive();
	}

	public void EnableActive()
	{
		for (int i = 0; i < prefabs.Length; i++)
		{
			if (i == activeNumber)
			{
				prefabs[i].gameObject.SetActive(value: true);
				activeGameObject = prefabs[i].gameObject;
			}
			else
			{
				prefabs[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void ChangeEffect(bool bo)
	{
		activeGameObject.GetComponent<ForceFieldController>().SetOpenCloseValue(0f);
		if (bo)
		{
			activeNumber++;
			if (activeNumber == prefabs.Length)
			{
				activeNumber = 0;
			}
		}
		else
		{
			activeNumber--;
			if (activeNumber == -1)
			{
				activeNumber = prefabs.Length - 1;
			}
		}
		EnableActive();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
		{
			ChangeEffect(bo: true);
		}
		if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
		{
			ChangeEffect(bo: false);
		}
	}
}
