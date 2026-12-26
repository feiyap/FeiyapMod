using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalBossBattleFog : MonoBehaviour
{
	public Color Fogcolor;

	public float Density;

	public bool Field;

	private IEnumerator Start()
	{
		if (!Field)
		{
			while (!(SceneManager.GetActiveScene().name == "Battle"))
			{
				yield return new WaitForSecondsRealtime(0.2f);
			}
		}
		RenderSettings.fog = true;
		RenderSettings.fogMode = FogMode.ExponentialSquared;
		RenderSettings.fogDensity = Density;
		RenderSettings.fogColor = Fogcolor;
		Debug.Log("fog");
	}

	private void Update()
	{
	}
}
