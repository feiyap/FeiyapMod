using UnityEngine;

public class WaveCanvas : MonoBehaviour
{
	private void Start()
	{
		GetComponent<Canvas>().sortingLayerName = "UI";
	}
}
