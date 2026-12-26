using UnityEngine;

public class GameobjectTracker : MonoBehaviour
{
	public GameObject TrackObject;

	private void Start()
	{
	}

	private void Update()
	{
		if (TrackObject != null)
		{
			base.transform.position = TrackObject.transform.position;
		}
	}
}
