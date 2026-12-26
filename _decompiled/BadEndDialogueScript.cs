using System.Collections;
using UnityEngine;

public class BadEndDialogueScript : MonoBehaviour
{
	public GameObject EndingCraditObject;

	public GameObject EndingCraditob_inst;

	public Dialogue EndingDialougue;

	private IEnumerator Start()
	{
		StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		yield return new WaitForSecondsRealtime(0.5f);
		UIManager.inst.CallSkipNotice(1f);
		EndingDialougue.Activate();
	}

	public void CraditOn()
	{
		EndingCraditob_inst = Object.Instantiate(EndingCraditObject, UIManager.inst.FadeUp.transform);
		EndingCraditob_inst.GetComponent<MovingCutScene>().StartCut(0.1f);
		StartCoroutine(Co_DelayDestroy());
	}

	private IEnumerator Co_DelayDestroy()
	{
		yield return new WaitUntil(() => EndingCraditob_inst == null);
		Object.Destroy(base.gameObject);
	}
}
