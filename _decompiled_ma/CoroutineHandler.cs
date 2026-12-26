using System.Collections;
using UnityEngine;

public class CoroutineHandler : MonoBehaviour
{
	private IEnumerator co;

	private void Coroutine(IEnumerator coro)
	{
		co = coro;
		StartCoroutine(coro);
	}

	private void Update()
	{
		if (co != null && co.Current == null)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void Stop()
	{
		StopCoroutine(co.ToString());
		Object.Destroy(base.gameObject);
	}

	public static CoroutineHandler Start_Coroutine(IEnumerator coro)
	{
		CoroutineHandler coroutineHandler = new GameObject("CoroutineHandler").AddComponent<CoroutineHandler>();
		if ((bool)coroutineHandler)
		{
			coroutineHandler.Coroutine(coro);
		}
		return coroutineHandler;
	}
}
