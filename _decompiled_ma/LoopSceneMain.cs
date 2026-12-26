using UnityEngine;

public class LoopSceneMain : MonoBehaviour
{
	private void Start()
	{
		RenderSettings.fogDensity = 0.01f;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
	}
}
