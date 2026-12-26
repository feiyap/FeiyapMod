using UnityEngine;

public class FollowMainCamera : MonoBehaviour
{
	private Camera Maincam;

	private void Start()
	{
	}

	private void Update()
	{
		if (BattleSystem.instance != null)
		{
			Maincam = BattleSystem.instance.ObjectCamera;
		}
		else if (FieldSystem.instance != null)
		{
			Maincam = FieldSystem.instance.MainCamera;
		}
		if (Maincam != null)
		{
			base.transform.position = Maincam.transform.position;
		}
	}
}
