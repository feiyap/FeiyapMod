using System.Collections;
using DG.Tweening;
using UnityEngine;

public class LastBossRetryUI : MonoBehaviour
{
	public GameObject Neck;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1.5f);
		Neck.transform.DOShakePosition(0.35f, 50f, 90);
		yield return new WaitForSeconds(2.5f);
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
	}
}
