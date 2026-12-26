using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class LucyBed : MonoBehaviour
{
	public PlayerStop Ps;

	private void Start()
	{
		if (!SaveManager.NowData.TutorialEnd)
		{
			GetComponent<BoxCollider2D>().enabled = false;
		}
	}

	private void Update()
	{
		if (SaveManager.savemanager._DebugMode)
		{
			GetComponent<BoxCollider2D>().enabled = true;
		}
	}

	public void BedActive()
	{
		Ps.enabled = true;
		StartCoroutine(Temp());
	}

	public IEnumerator Temp()
	{
		yield return StartCoroutine(UIManager.inst.FadeBlack_Out(0.33f));
		yield return new WaitForSecondsRealtime(1f);
		Addressables.LoadAssetAsync<GameObject>("Assets/UI/StoryReplayV2/StoryReplayUIInit.prefab").WaitForCompletion().GetComponent<RecordInitUI>()
			.InstantiateInsp();
		yield return StartCoroutine(UIManager.inst.FadeBlack_In(99f));
	}
}
