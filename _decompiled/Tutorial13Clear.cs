using UnityEngine;

public class Tutorial13Clear : MonoBehaviour
{
	public Animator MyAni;

	private void Update()
	{
		if (FieldSystem.instance.FieldTarget)
		{
			MyAni.Play("Tutorial_Off");
		}
	}
}
