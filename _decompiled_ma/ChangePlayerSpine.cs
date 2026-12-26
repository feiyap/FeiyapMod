using System.Collections;
using UnityEngine;

public class ChangePlayerSpine : MonoBehaviour
{
	public bool AzarMain;

	public bool AzarRogue;

	public bool Lucy;

	private IEnumerator Start()
	{
		yield return new WaitForFixedUpdate();
		if (AzarMain)
		{
			FieldSystem.instance.Playercontrol.AzarPartSpine(Rogue: false);
			PlayData.UIStateChange(Story: true, Azar: true);
		}
		else if (AzarRogue)
		{
			FieldSystem.instance.Playercontrol.AzarPartSpine(Rogue: true);
			PlayData.UIStateChange(Story: true, Azar: true);
		}
		else if (Lucy)
		{
			FieldSystem.instance.Playercontrol.RoguelikePartSpine();
		}
	}

	private void Update()
	{
	}
}
