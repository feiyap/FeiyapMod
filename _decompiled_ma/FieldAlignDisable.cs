using UnityEngine;

public class FieldAlignDisable : MonoBehaviour
{
	public static bool IsUsing;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		if (FieldSystem.instance != null)
		{
			FieldSystem.instance.FieldAllyAlignAni.SetBool("On", value: false);
		}
	}

	private void Update()
	{
		IsUsing = true;
	}
}
