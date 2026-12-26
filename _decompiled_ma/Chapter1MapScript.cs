using UnityEngine;

public class Chapter1MapScript : MonoBehaviour
{
	private void Start()
	{
		FieldSystem.instance.LucyM.gameObject.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
	}

	private void Update()
	{
	}
}
