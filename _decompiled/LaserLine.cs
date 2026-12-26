using UnityEngine;

public class LaserLine : MonoBehaviour
{
	public float maxLength = 1f;

	public AnimationCurve shaderProgressCurve;

	public AnimationCurve lineWidthCurve;

	public float globalProgressSpeed = 0.1f;

	public GameObject explosionPrefab;

	public ParticleSystem psEmbers;

	public int trailParticleCount = 5;

	public float moveHitToSource = 0.5f;

	private float AnimationProgress;

	private float HitLength;

	private LineRenderer lr;

	private Vector3 positionForExplosion;

	private bool spawnExplosion;

	private Vector3[] particleSpawnPositions;

	private Vector3 endPoint;

	private float globalProgress;

	private void DrawLine()
	{
		float value = shaderProgressCurve.Evaluate(globalProgress);
		lr.material.SetFloat("_Progress", value);
		float widthMultiplier = lineWidthCurve.Evaluate(globalProgress);
		lr.widthMultiplier = widthMultiplier;
	}

	private void CastLaserRay()
	{
		if (Physics.Raycast(base.transform.position, base.transform.forward, out var hitInfo, maxLength))
		{
			HitLength = hitInfo.distance;
			positionForExplosion = Vector3.MoveTowards(hitInfo.point, base.transform.position, moveHitToSource);
			spawnExplosion = true;
			particleSpawnPositions = new Vector3[Mathf.RoundToInt(hitInfo.distance * 2f)];
			endPoint = hitInfo.point;
		}
		lr.SetPosition(0, base.transform.position);
		if (HitLength != 0f)
		{
			lr.SetPosition(1, base.transform.position + base.transform.forward * HitLength);
		}
		else
		{
			lr.SetPosition(1, base.transform.position + base.transform.forward * maxLength);
		}
	}

	private void Start()
	{
		spawnExplosion = false;
		lr = GetComponent<LineRenderer>();
		HitLength = 0f;
		CastLaserRay();
		DrawLine();
		if (spawnExplosion)
		{
			Object.Instantiate(explosionPrefab, positionForExplosion, new Quaternion(0f, 0f, 0f, 0f));
		}
		float num = 0f;
		for (int i = 0; i < particleSpawnPositions.Length; i++)
		{
			particleSpawnPositions[i] = Vector3.Lerp(base.transform.position, endPoint, num);
			psEmbers.transform.position = particleSpawnPositions[i];
			psEmbers.Emit(trailParticleCount);
			num += 1f / (float)particleSpawnPositions.Length;
		}
	}

	private void Update()
	{
		if (globalProgress < 1f)
		{
			globalProgress += Time.deltaTime * globalProgressSpeed;
		}
		DrawLine();
	}
}
