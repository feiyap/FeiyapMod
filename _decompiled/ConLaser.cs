using UnityEngine;

public class ConLaser : MonoBehaviour
{
	public float maxLength = 16f;

	public GameObject hitEffect;

	public Renderer meshRenderer1;

	public Renderer meshRenderer2;

	public ParticleSystem[] hitPsArray;

	public int segmentCount = 32;

	public float globalProgressSpeed = 1f;

	public AnimationCurve shaderProgressCurve;

	public AnimationCurve lineWidthCurve;

	public Light pl;

	public float moveHitToSource;

	private LineRenderer lr;

	private Vector3[] resultVectors;

	private float dist;

	private float globalProgress;

	private Vector3 hitPosition;

	private Vector3 currentPosition;

	private void Start()
	{
		globalProgress = 1f;
		lr = GetComponent<LineRenderer>();
		lr.positionCount = segmentCount;
		resultVectors = new Vector3[segmentCount + 1];
		for (int i = 0; i < segmentCount + 1; i++)
		{
			resultVectors[i] = base.transform.forward;
		}
	}

	private void Update()
	{
		for (int num = segmentCount - 1; num > 0; num--)
		{
			resultVectors[num] = resultVectors[num - 1];
		}
		resultVectors[0] = base.transform.forward;
		resultVectors[segmentCount] = resultVectors[segmentCount - 1];
		float num2 = maxLength / (float)segmentCount;
		currentPosition = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < segmentCount; i++)
		{
			currentPosition = base.transform.position;
			for (int j = 0; j < i; j++)
			{
				currentPosition += resultVectors[j] * num2;
			}
			lr.SetPosition(i, currentPosition);
		}
		for (int k = 0; k < segmentCount; k++)
		{
			currentPosition = base.transform.position;
			for (int l = 0; l < k; l++)
			{
				currentPosition += resultVectors[l] * num2;
			}
			if (Physics.Raycast(currentPosition, resultVectors[k], out var hitInfo, num2))
			{
				hitPosition = currentPosition + resultVectors[k] * hitInfo.distance;
				hitPosition = Vector3.MoveTowards(hitPosition, base.transform.position, moveHitToSource);
				if ((bool)hitEffect)
				{
					hitEffect.transform.position = hitPosition;
				}
				dist = Vector3.Distance(hitPosition, base.transform.position);
				break;
			}
		}
		if ((bool)hitEffect)
		{
			if (globalProgress < 0.75f)
			{
				ParticleSystem[] array = hitPsArray;
				foreach (ParticleSystem obj in array)
				{
					pl.enabled = true;
					ParticleSystem.EmissionModule emission = obj.emission;
					emission.enabled = true;
				}
			}
			else
			{
				ParticleSystem[] array = hitPsArray;
				foreach (ParticleSystem obj2 in array)
				{
					pl.enabled = false;
					ParticleSystem.EmissionModule emission2 = obj2.emission;
					emission2.enabled = false;
				}
			}
		}
		GetComponent<Renderer>().material.SetFloat("_Distance", dist);
		GetComponent<Renderer>().material.SetVector("_Position", base.transform.position);
		if (Input.GetMouseButton(0))
		{
			globalProgress = 0f;
		}
		if (globalProgress <= 1f)
		{
			globalProgress += Time.deltaTime * globalProgressSpeed;
		}
		if ((bool)hitEffect)
		{
			pl.intensity = shaderProgressCurve.Evaluate(globalProgress) * 1.5f;
		}
		float value = shaderProgressCurve.Evaluate(globalProgress);
		GetComponent<Renderer>().material.SetFloat("_Progress", value);
		if (meshRenderer1 != null && meshRenderer2 != null)
		{
			meshRenderer1.material.SetFloat("_Progress", value);
			meshRenderer2.material.SetFloat("_Progress", value);
		}
		float widthMultiplier = lineWidthCurve.Evaluate(globalProgress);
		lr.widthMultiplier = widthMultiplier;
		if (Input.GetMouseButtonDown(0) && (bool)hitEffect)
		{
			hitPsArray[1].Emit(100);
		}
	}
}
