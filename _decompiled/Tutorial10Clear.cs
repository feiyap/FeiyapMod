using UnityEngine;

public class Tutorial10Clear : MonoBehaviour
{
	public Animator MyAni;

	private void Update()
	{
		if (PlayData.TSavedata.Party[0].BasicSkill != null)
		{
			MyAni.Play("Tutorial_Off");
		}
	}
}
