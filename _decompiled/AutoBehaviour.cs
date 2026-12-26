using UnityEngine;

public class AutoBehaviour : MonoBehaviour
{
	private Transform _transform;

	protected new Transform transform => _transform ?? (_transform = GetComponent<Transform>());
}
