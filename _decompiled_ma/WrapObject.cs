using UnityEngine;

public class WrapObject : MonoBehaviour
{
	public GameObject MainWarpObject;

	private void Start()
	{
	}

	private void Update()
	{
		if (PlayData.TSavedata.StageArkPartOn || PlayData.TSavedata.StageNum == 5)
		{
			MainWarpObject.SetActive(value: true);
		}
		else
		{
			MainWarpObject.SetActive(value: false);
		}
	}
}
