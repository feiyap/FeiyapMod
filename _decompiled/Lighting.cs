using System.Collections;
using UnityEngine;

public class Lighting : MonoBehaviour
{
	public float lighting = 10f;

	public Light lightPower;

	public bool flashFlg;

	public float flashTimer = 0.2f;

	private bool lightKeepFlg;

	public float revOnTime;

	public float keepOnTime;

	public float keepTime;

	public bool flashingFlg;

	public float minLight;

	public float maxLight = 1f;

	private bool lightOffFlg;

	public float flashingOff;

	public float flashingOffPower;

	public float flashingOffIntensity = 1f;

	private void Start()
	{
		lightPower = GetComponent<Light>();
		flash();
		setRev();
		keepOn();
		setFlashingOff();
	}

	private void Update()
	{
		if (flashingFlg)
		{
			if (lightOffFlg)
			{
				lightPower.intensity -= lighting * Time.deltaTime;
				if (lightPower.intensity <= minLight)
				{
					lightOffFlg = false;
				}
			}
			else
			{
				lightPower.intensity += lighting * Time.deltaTime;
				if (lightPower.intensity > maxLight)
				{
					lightOffFlg = true;
				}
			}
		}
		else if (lightPower.intensity > 0f && lightPower.enabled && !lightKeepFlg)
		{
			lightPower.intensity -= lighting * Time.deltaTime;
		}
		if (lightKeepFlg && keepTime > 0f)
		{
			keepTime -= Time.deltaTime;
			if (keepTime <= 0f)
			{
				lightKeepFlg = false;
			}
		}
	}

	private IEnumerator flash()
	{
		if (flashFlg)
		{
			lightPower.enabled = false;
			yield return new WaitForSeconds(flashTimer);
			lightPower.enabled = true;
		}
	}

	private IEnumerator setRev()
	{
		if (revOnTime > 0f)
		{
			yield return new WaitForSeconds(revOnTime);
			lighting *= -1f;
		}
	}

	private IEnumerator keepOn()
	{
		if (keepOnTime > 0f)
		{
			yield return new WaitForSeconds(keepOnTime);
			lightKeepFlg = true;
		}
	}

	private IEnumerator setFlashingOff()
	{
		if (flashingOff > 0f)
		{
			yield return new WaitForSeconds(flashingOff);
			flashingFlg = false;
			if (flashingOffPower > 0f)
			{
				lightPower.intensity = flashingOffIntensity;
				lighting = flashingOffPower;
			}
		}
	}
}
