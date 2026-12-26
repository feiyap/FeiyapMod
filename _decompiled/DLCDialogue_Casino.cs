using UnityEngine;

public class DLCDialogue_Casino : MonoBehaviour
{
	public void DestroyObj()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			Object.Destroy(GameObject.Find("narhanObj").gameObject);
		}
	}
}
