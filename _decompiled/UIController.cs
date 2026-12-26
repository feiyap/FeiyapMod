using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
	public Light directionalLight;

	public ReflectionProbe reflectionProbe;

	public Material daySkyboxMaterial;

	public Material nightSkyboxMaterial;

	public Transform prefabHolder;

	public Text text;

	private Transform[] prefabs;

	private List<Transform> lt;

	private int activeNumber;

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
				text.text = prefabs[i].name;
			}
			else
			{
				prefabs[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void ChangeEffect(bool bo)
	{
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

	public void SetDay()
	{
		directionalLight.enabled = true;
		reflectionProbe.RenderProbe();
		RenderSettings.skybox = daySkyboxMaterial;
	}

	public void SetNight()
	{
		directionalLight.enabled = false;
		reflectionProbe.RenderProbe();
		RenderSettings.skybox = nightSkyboxMaterial;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Q))
		{
			SetDay();
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			SetNight();
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			ChangeEffect(bo: true);
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			ChangeEffect(bo: false);
		}
	}
}
