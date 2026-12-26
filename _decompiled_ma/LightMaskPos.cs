using UnityEngine;

public class LightMaskPos : MonoBehaviour
{
	public Transform PlayerPos;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.position = PlayerPos.position;
	}
}
