using GameDataEditor;
using UnityEngine;

public class HiddenDoorHide : MonoBehaviour
{
	public GameObject Main;

	private void Start()
	{
	}

	private void Update()
	{
		if (PlayData.TSavedata.GeneratorNum >= 2)
		{
			Main.SetActive(value: true);
		}
		else if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.Key == GDEItemKeys.SpecialRule_Story_AzarSolo)
		{
			Main.SetActive(value: true);
		}
		else
		{
			Main.SetActive(value: false);
		}
	}
}
