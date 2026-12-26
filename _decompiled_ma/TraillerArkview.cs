using UnityEngine;

public class TraillerArkview : MonoBehaviour
{
	public Animator ani;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F3))
		{
			ani.Play("ArkviewAni", 0, 0f);
		}
	}
}
