using UnityEngine;

public class LookAt : AutoBehaviour
{
	public Transform Target;

	private void Update()
	{
		base.transform.LookAt(Target.position);
	}
}
