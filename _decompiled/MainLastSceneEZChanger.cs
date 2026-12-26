using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class MainLastSceneEZChanger : MonoBehaviour
{
	public bool GlitchEnable;

	public List<GameObject> GlitchMap;

	public List<GameObject> NomalMap;

	public Bloom bloom;

	private void Start()
	{
	}

	private void Update()
	{
		if (GlitchEnable)
		{
			bloom.enabled = false;
			foreach (GameObject item in GlitchMap)
			{
				item.SetActive(value: true);
			}
			{
				foreach (GameObject item2 in NomalMap)
				{
					item2.SetActive(value: false);
				}
				return;
			}
		}
		bloom.enabled = true;
		foreach (GameObject item3 in GlitchMap)
		{
			item3.SetActive(value: false);
		}
		foreach (GameObject item4 in NomalMap)
		{
			item4.SetActive(value: true);
		}
	}
}
