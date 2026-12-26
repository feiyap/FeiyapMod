using UnityEngine;

public class MouseTargetLasers : MonoBehaviour
{
	public Transform laserShotPosition;

	public float speed = 1f;

	public ParticleSystem startWavePS;

	public ParticleSystem startParticles;

	public int startParticlesCount = 100;

	public GameObject laserShotPrefab;

	private Vector3 mouseWorldPosition;

	private Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			startWavePS.Emit(1);
			startParticles.Emit(startParticlesCount);
		}
		if (Input.GetMouseButton(0))
		{
			anim.SetBool("Fire", value: true);
		}
		else
		{
			anim.SetBool("Fire", value: false);
		}
		if (Input.GetMouseButtonDown(1))
		{
			anim.SetBool("Fire", value: true);
			startWavePS.Emit(1);
			startParticles.Emit(startParticlesCount);
			Object.Instantiate(laserShotPrefab, laserShotPosition.position, base.transform.rotation);
		}
	}

	private void FixedUpdate()
	{
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			mouseWorldPosition = hitInfo.point;
		}
		Quaternion b = Quaternion.LookRotation(mouseWorldPosition - base.transform.position);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, b, speed * Time.deltaTime);
	}
}
