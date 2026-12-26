using System.Collections;
using UnityEngine;

public class CameraShakeSimpleScript : MonoBehaviour
{
	private bool isRunning;

	private Animation anim;

	private void Start()
	{
		anim = GetComponent<Animation>();
	}

	public void ShakeCamera()
	{
		if (anim != null)
		{
			anim.Play(anim.clip.name);
		}
		else
		{
			ShakeCaller(0.25f, 0.1f);
		}
	}

	public void ShakeCaller(float amount, float duration)
	{
		StartCoroutine(Shake(amount, duration));
	}

	private IEnumerator Shake(float amount, float duration)
	{
		isRunning = true;
		Vector3 originalPos = base.transform.localPosition;
		int counter = 0;
		while (duration > 0.01f)
		{
			counter++;
			float num = Random.Range(-1f, 1f) * (amount / (float)counter);
			float num2 = Random.Range(-1f, 1f) * (amount / (float)counter);
			base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, new Vector3(originalPos.x + num, originalPos.y + num2, originalPos.z), 0.5f);
			duration -= Time.deltaTime;
			yield return new WaitForSeconds(0.1f);
		}
		base.transform.localPosition = originalPos;
		isRunning = false;
	}
}
