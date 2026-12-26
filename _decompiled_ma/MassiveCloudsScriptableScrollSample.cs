using System.Collections.Generic;
using System.Linq;
using Mewlist;
using UnityEngine;

public class MassiveCloudsScriptableScrollSample : MonoBehaviour
{
	[SerializeField]
	private MassiveClouds massiveClouds;

	[SerializeField]
	private float velocity = 500f;

	[SerializeField]
	private Vector3 direction = Vector3.forward;

	[Range(0f, 1f)]
	[SerializeField]
	private List<float> densities = new List<float>();

	private Vector3 currentOffset = Vector3.zero;

	private List<MassiveCloudsParameter> parameters;

	private bool initialized;

	private void OnEnable()
	{
		parameters = massiveClouds.Parameters;
		densities = parameters.Select((MassiveCloudsParameter x) => x.Density).ToList();
		initialized = true;
	}

	private void Update()
	{
		float num = 1000f * velocity / 60f / 60f;
		currentOffset += Time.deltaTime * num * -direction.normalized;
		massiveClouds.SetOffset(currentOffset);
	}

	private void OnValidate()
	{
		if (initialized)
		{
			for (int i = 0; i < parameters.Count(); i++)
			{
				MassiveCloudsParameter value = parameters[i];
				value.Density = densities[i];
				value.ScrollVelocity = Vector3.zero;
				parameters[i] = value;
			}
			massiveClouds.SetParameters(parameters);
		}
	}
}
