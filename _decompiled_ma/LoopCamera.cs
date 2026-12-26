using UnityEngine;

public class LoopCamera : MonoBehaviour
{
	public Color Fog;

	private void Start()
	{
	}

	private void Update()
	{
		RenderSettings.fogColor = Fog;
	}
}
