using UnityEngine;
using UnityEngine.UI;

namespace Mewlist;

[RequireComponent(typeof(MassiveCloudsEnvironment))]
public class MassiveCloudsEnvironmentController : MonoBehaviour
{
	[SerializeField]
	private MassiveCloudsEnvironment environment;

	[SerializeField]
	private Slider time;

	[SerializeField]
	private float timeChangeVelocity = 1f;

	[SerializeField]
	private Text hourText;

	private float currentHour;

	private float Hour => time.value * 24f;

	private void OnEnable()
	{
		if (time != null)
		{
			currentHour = Hour;
			ChangeTime(currentHour);
		}
		else
		{
			DynamicGI.UpdateEnvironment();
		}
	}

	private void OnDisable()
	{
		if (time != null)
		{
			time.onValueChanged.RemoveListener(ChangeTime);
		}
	}

	private void Update()
	{
		if (currentHour > Hour)
		{
			currentHour = Mathf.Max(Hour, currentHour - timeChangeVelocity * Time.deltaTime);
			ChangeTime(currentHour);
		}
		else if (currentHour < Hour)
		{
			currentHour = Mathf.Min(Hour, currentHour + timeChangeVelocity * Time.deltaTime);
			ChangeTime(currentHour);
		}
	}

	private void ChangeTime(float t)
	{
		environment.ChangeTime(t);
		int num = Mathf.FloorToInt(t);
		int num2 = Mathf.FloorToInt(t % 1f * 60f);
		hourText.text = num.ToString().PadLeft(2) + ":" + num2.ToString("00");
	}
}
