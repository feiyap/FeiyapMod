using UnityEngine;

public class MouseTarget : MonoBehaviour
{
	public Transform ms;

	public float speed = 1f;

	public ParticleSystem startWavePS;

	public ParticleSystem startParticles;

	public ParticleSystem smallMissiles;

	public int smallMissilesCount = 100;

	public ParticleSystem bigMissileOne;

	public ParticleSystem bigMissileTwo;

	public ParticleSystem bigMissileThree;

	public int bigMissileThreeCount = 6;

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
			startParticles.Emit(smallMissilesCount);
		}
		if (Input.GetMouseButton(0))
		{
			ParticleSystem.EmissionModule emission = smallMissiles.emission;
			emission.enabled = true;
			anim.SetBool("Fire", value: true);
		}
		else
		{
			ParticleSystem.EmissionModule emission2 = smallMissiles.emission;
			emission2.enabled = false;
			anim.SetBool("Fire", value: false);
		}
		if (Input.GetMouseButtonDown(1))
		{
			anim.SetBool("Fire", value: true);
			bigMissileOne.Emit(1);
			if ((bool)bigMissileTwo)
			{
				bigMissileTwo.Emit(1);
			}
			if ((bool)bigMissileThree)
			{
				bigMissileThree.Emit(bigMissileThreeCount);
			}
			startWavePS.Emit(1);
			startParticles.Emit(smallMissilesCount);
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
		ms.position = mouseWorldPosition;
	}
}
