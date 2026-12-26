using UnityEngine;

public class IntroSceneManager : MonoBehaviour
{
	public Animator IntroSceneAni;

	private void Start()
	{
	}

	private void Update()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress >= 2)
		{
			IntroSceneAni.SetBool("Changed", value: true);
		}
	}
}
