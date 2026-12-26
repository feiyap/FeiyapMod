using UnityEngine;

public class LucyStory5Ark : MonoBehaviour
{
	public GameObject ArkAzarObj;

	public GameObject ArkPhoenixObj;

	public GameObject PhoenixObj;

	public GameObject ReturnCol;

	public ArkCode Main;

	private void Start()
	{
		ArkPhoenixObj.SetActive(value: false);
		ArkAzarObj.SetActive(value: false);
	}

	public void PhoenixOn()
	{
		PhoenixObj.SetActive(value: true);
	}

	public void End()
	{
		SaveManager.NowData.storydata.IsStory5Init = true;
		UIManager.inst.StartCoroutine(Main._Goark());
		PhoenixObj.SetActive(value: false);
	}
}
