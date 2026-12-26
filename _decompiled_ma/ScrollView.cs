using UnityEngine;

public class ScrollView : MonoBehaviour
{
	public void scroll()
	{
		FieldSystem.instance.CamChange(Mode: true);
	}
}
