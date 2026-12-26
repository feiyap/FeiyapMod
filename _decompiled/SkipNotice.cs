using System.Collections;
using DG.Tweening;
using UnityEngine;

public class SkipNotice : MonoBehaviour
{
	public CanvasGroup alpha;

	private void Start()
	{
		StartCoroutine(Co_Start());
	}

	private IEnumerator Co_Start()
	{
		PlayData.IsSkip = true;
		yield return new WaitForSeconds(1f);
		alpha.DOFade(0f, 1f).OnComplete(delegate
		{
			Object.Destroy(base.gameObject);
		}).SetLoops(10, LoopType.Yoyo);
	}
}
