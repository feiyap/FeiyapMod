using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class HS_ArcherInput : MonoBehaviour
{
	public float velocity = 9f;

	[Space]
	public float InputX;

	public float InputZ;

	public Vector3 desiredMoveDirection;

	public bool blockRotationPlayer;

	public float desiredRotationSpeed = 0.1f;

	public Animator anim;

	public float Speed;

	public float allowPlayerRotation = 0.1f;

	public Camera cam;

	public CharacterController controller;

	public bool isGrounded;

	private float secondLayerWeight;

	[Space]
	[Header("Animation Smoothing")]
	[Range(0f, 1f)]
	public float HorizontalAnimSmoothTime = 0.2f;

	[Range(0f, 1f)]
	public float VerticalAnimTime = 0.2f;

	[Range(0f, 1f)]
	public float StartAnimTime = 0.3f;

	[Range(0f, 1f)]
	public float StopAnimTime = 0.15f;

	private float verticalVel;

	private Vector3 moveVector;

	public bool aimMoving;

	private float aimTimer;

	public bool canMove;

	[Space]
	[Header("Effects")]
	public GameObject TargetMarker;

	public GameObject TargetMarker2;

	public GameObject[] Prefabs;

	public GameObject[] PrefabsCast;

	public float[] castingTime;

	private bool casting;

	public LayerMask collidingLayer = -1;

	private Transform parentObject;

	[Space]
	[Header("Canvas")]
	public Image aim;

	public Vector2 uiOffset;

	public List<Transform> screenTargets = new List<Transform>();

	private Transform target;

	private bool activeTarger;

	public Transform FirePoint;

	public float fireRate = 0.1f;

	private float fireCountdown;

	private bool rotateState;

	private AudioSource soundComponent;

	private AudioClip clip;

	private AudioSource soundComponentCast;

	[Space]
	[Header("Camera Shaker script")]
	public HS_CameraShaker cameraShaker;

	private void Start()
	{
		anim = GetComponent<Animator>();
		cam = Camera.main;
		controller = GetComponent<CharacterController>();
		target = screenTargets[targetIndex()];
	}

	private void Update()
	{
		UserInterface();
		if (aimTimer > 0f)
		{
			aimTimer -= Time.deltaTime;
			aimMoving = true;
		}
		else
		{
			if (aimMoving)
			{
				InputMagnitude();
			}
			aimMoving = false;
		}
		if (anim.layerCount > 1)
		{
			anim.SetLayerWeight(1, secondLayerWeight);
		}
		if (!canMove)
		{
			return;
		}
		target = screenTargets[targetIndex()];
		if (Input.GetMouseButton(0) && aim.enabled)
		{
			aimTimer = 2f;
			if (activeTarger && fireCountdown <= 0f)
			{
				if (!rotateState)
				{
					StartCoroutine(RotateToTarget(fireRate, target.position));
					Vector3 forward = target.position - base.transform.position;
					forward.y = 0f;
					Quaternion b = Quaternion.LookRotation(forward);
					if (Quaternion.Angle(base.transform.rotation, b) > 20f)
					{
						anim.SetFloat("InputX", 0.3f);
					}
				}
				anim.SetTrigger("MaskAttack1");
				secondLayerWeight = Mathf.Lerp(secondLayerWeight, 0.5f, Time.deltaTime * 60f);
				PrefabsCast[8].GetComponent<ParticleSystem>().Play();
				Object.Instantiate(Prefabs[5], FirePoint.position, FirePoint.rotation).GetComponent<TargetProjectile>().UpdateTarget(target, uiOffset);
				StartCoroutine(cameraShaker.Shake(0.1f, 2f, 0.2f, 0f));
				fireCountdown = 0f;
				fireCountdown += fireRate;
			}
		}
		else if (aimTimer < 1f)
		{
			secondLayerWeight = Mathf.Lerp(secondLayerWeight, 0f, Time.deltaTime * 2f);
		}
		fireCountdown -= Time.deltaTime;
		if (Input.GetMouseButtonDown(1) && aim.enabled && activeTarger)
		{
			if (!rotateState)
			{
				StartCoroutine(RotateToTarget(fireRate, target.position));
			}
			PrefabsCast[7].GetComponent<ParticleSystem>().Play();
			StartCoroutine(Attack(4));
			if ((bool)PrefabsCast[7].GetComponent<AudioSource>())
			{
				soundComponentCast = PrefabsCast[7].GetComponent<AudioSource>();
				clip = soundComponentCast.clip;
				soundComponentCast.PlayOneShot(clip);
			}
		}
		if (Input.GetKeyDown("1") && aim.enabled && activeTarger)
		{
			if (!rotateState)
			{
				StartCoroutine(RotateToTarget(fireRate, target.position));
			}
			for (int i = 0; i < 3; i++)
			{
				PrefabsCast[i].GetComponent<ParticleSystem>().Play();
			}
			if ((bool)PrefabsCast[0].GetComponent<AudioSource>())
			{
				soundComponentCast = PrefabsCast[0].GetComponent<AudioSource>();
				clip = soundComponentCast.clip;
				soundComponentCast.PlayOneShot(clip);
			}
			StartCoroutine(Attack(0));
		}
		if (Input.GetMouseButtonDown(1) && casting)
		{
			casting = false;
		}
		if (Input.GetKeyDown("2"))
		{
			StartCoroutine(Attack(1));
			PrefabsCast[3].GetComponent<ParticleSystem>().Play();
			if ((bool)PrefabsCast[3].GetComponent<AudioSource>())
			{
				soundComponentCast = PrefabsCast[3].GetComponent<AudioSource>();
				clip = soundComponentCast.clip;
				soundComponentCast.PlayOneShot(clip);
			}
		}
		if (Input.GetKeyDown("3"))
		{
			StartCoroutine(FrontAttack(2));
		}
		if (Input.GetKeyDown("4"))
		{
			StartCoroutine(PreCast(3));
		}
		if (Input.GetKeyDown("z") && aim.enabled)
		{
			aimTimer = 2f;
			if (activeTarger)
			{
				if (fireCountdown <= 0f)
				{
					if (!rotateState)
					{
						StartCoroutine(RotateToTarget(fireRate, target.position));
						Vector3 forward2 = target.position - base.transform.position;
						forward2.y = 0f;
						Quaternion b2 = Quaternion.LookRotation(forward2);
						if (Quaternion.Angle(base.transform.rotation, b2) > 20f)
						{
							anim.SetFloat("InputX", 0.3f);
						}
					}
					StartCoroutine(cameraShaker.Shake(0.4f, 3f, 0.3f, 0.9f));
					fireCountdown = 0f;
					fireCountdown += fireRate;
				}
				PrefabsCast[9].GetComponent<ParticleSystem>().Play();
				PrefabsCast[10].GetComponent<ParticleSystem>().Play();
				if ((bool)PrefabsCast[10].GetComponent<AudioSource>())
				{
					soundComponentCast = PrefabsCast[10].GetComponent<AudioSource>();
					clip = soundComponentCast.clip;
					soundComponentCast.PlayOneShot(clip);
				}
				StartCoroutine(Attack(6));
			}
		}
		if (Input.GetKeyDown("x") && aim.enabled)
		{
			StartCoroutine(PreCast(7));
		}
		if (Input.GetKeyDown("c") && !casting)
		{
			StartCoroutine(FrontAttack(8));
		}
		if (Input.GetKeyDown("v") && !casting)
		{
			StartCoroutine(Attack(9));
		}
		InputMagnitude();
		isGrounded = controller.isGrounded;
		if (isGrounded)
		{
			verticalVel = 0f;
		}
		else
		{
			verticalVel -= 1f * Time.deltaTime;
		}
		moveVector = new Vector3(0f, verticalVel, 0f);
		controller.Move(moveVector);
	}

	public IEnumerator Attack(int EffectNumber)
	{
		if (EffectNumber != 6)
		{
			canMove = false;
		}
		SetAnimZero();
		if (EffectNumber == 0)
		{
			anim.SetTrigger("Attack1");
			yield return new WaitForSeconds(castingTime[EffectNumber]);
			StartCoroutine(cameraShaker.Shake(0.4f, 7f, 0.45f, 0f));
			Object.Instantiate(Prefabs[0], FirePoint.position, FirePoint.rotation).GetComponent<TargetProjectile>().UpdateTarget(target, uiOffset);
			yield return new WaitForSeconds(0.2f);
		}
		if (EffectNumber == 1)
		{
			anim.SetTrigger("AoE");
			yield return new WaitForSeconds(castingTime[EffectNumber]);
			parentObject = Prefabs[EffectNumber].transform.parent;
			Prefabs[EffectNumber].transform.parent = null;
			Prefabs[EffectNumber].GetComponent<ParticleSystem>().Play();
			StartCoroutine(cameraShaker.Shake(0.4f, 7f, 0.6f, 0f));
			yield return new WaitForSeconds(castingTime[EffectNumber]);
		}
		if (EffectNumber == 4)
		{
			anim.SetTrigger("Attack2");
			if ((bool)PrefabsCast[7].GetComponent<AudioSource>())
			{
				soundComponentCast = PrefabsCast[7].GetComponent<AudioSource>();
				clip = soundComponentCast.clip;
				soundComponentCast.PlayOneShot(clip);
			}
			yield return new WaitForSeconds(castingTime[EffectNumber]);
			StartCoroutine(cameraShaker.Shake(0.4f, 8f, 0.45f, 0f));
			Object.Instantiate(Prefabs[4], FirePoint.position, FirePoint.rotation).GetComponent<TargetProjectile>().UpdateTarget(target, uiOffset);
			yield return new WaitForSeconds(0.3f);
		}
		if (EffectNumber == 6)
		{
			anim.SetTrigger("MaskAttack2");
			secondLayerWeight = Mathf.Lerp(secondLayerWeight, 1f, Time.deltaTime * 60f);
			yield return new WaitForSeconds(castingTime[EffectNumber]);
			parentObject = Prefabs[EffectNumber].transform.parent;
			Prefabs[EffectNumber].transform.parent = null;
			Prefabs[EffectNumber].transform.position = target.position;
			Prefabs[EffectNumber].GetComponent<ParticleSystem>().Play();
			if ((bool)Prefabs[EffectNumber].GetComponent<AudioSource>())
			{
				soundComponent = Prefabs[EffectNumber].GetComponent<AudioSource>();
				clip = soundComponent.clip;
				soundComponent.PlayOneShot(clip);
			}
			StartCoroutine(cameraShaker.Shake(0.3f, 8f, 1.1f, 0.2f));
			yield return new WaitForSeconds(1.5f);
		}
		canMove = true;
		if (EffectNumber == 1 || EffectNumber == 6)
		{
			yield return new WaitForSeconds(0.5f);
			Prefabs[EffectNumber].transform.parent = parentObject;
			Prefabs[EffectNumber].transform.localPosition = new Vector3(0f, 0f, 0f);
			Prefabs[EffectNumber].transform.localRotation = Quaternion.identity;
		}
		if (EffectNumber == 9)
		{
			Prefabs[EffectNumber].GetComponent<ParticleSystem>().Play();
			if ((bool)Prefabs[EffectNumber].GetComponent<AudioSource>())
			{
				soundComponent = Prefabs[EffectNumber].GetComponent<AudioSource>();
				clip = soundComponent.clip;
				soundComponent.PlayOneShot(clip);
			}
		}
	}

	public IEnumerator FrontAttack(int EffectNumber)
	{
		if (!TargetMarker2 || casting)
		{
			yield break;
		}
		aim.enabled = false;
		TargetMarker2.SetActive(value: true);
		while (true)
		{
			Vector3 forwardCamera = Camera.main.transform.forward;
			forwardCamera.y = 0f;
			TargetMarker2.transform.rotation = Quaternion.LookRotation(forwardCamera);
			Vector3 targetPoint = base.transform.position + forwardCamera * 4f;
			if (Input.GetMouseButtonDown(0) && !casting)
			{
				casting = true;
				canMove = false;
				SetAnimZero();
				TargetMarker2.SetActive(value: false);
				if (!rotateState)
				{
					StartCoroutine(RotateToTarget(0.5f, targetPoint));
				}
				anim.SetTrigger("Attack2");
				if (EffectNumber == 2)
				{
					PrefabsCast[4].GetComponent<ParticleSystem>().Play();
					soundComponentCast = PrefabsCast[4].GetComponent<AudioSource>();
					clip = soundComponentCast.clip;
					soundComponentCast.PlayOneShot(clip);
				}
				if (EffectNumber == 8)
				{
					if ((bool)PrefabsCast[13].GetComponent<AudioSource>())
					{
						soundComponentCast = PrefabsCast[13].GetComponent<AudioSource>();
						clip = soundComponentCast.clip;
						soundComponentCast.PlayOneShot(clip);
					}
					PrefabsCast[13].GetComponent<ParticleSystem>().Play();
					yield return new WaitForSeconds(castingTime[EffectNumber]);
				}
				if (Prefabs[EffectNumber].GetComponent<FrontAttack>() != null)
				{
					StartCoroutine(cameraShaker.Shake(0.5f, 6f, 1.3f, 0f));
					parentObject = Prefabs[EffectNumber].transform.parent;
					Prefabs[EffectNumber].transform.parent = null;
					FrontAttack[] componentsInChildren = Prefabs[EffectNumber].GetComponentsInChildren<FrontAttack>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].playMeshEffect = true;
					}
					yield return new WaitForSeconds(0.2f);
					aim.enabled = true;
					canMove = true;
					yield return new WaitForSeconds(0.8f);
					Prefabs[EffectNumber].transform.parent = parentObject;
					Prefabs[EffectNumber].transform.localPosition = new Vector3(0f, 0f, 0f);
					Prefabs[EffectNumber].transform.localRotation = Quaternion.identity;
				}
				else
				{
					parentObject = Prefabs[EffectNumber].transform.parent;
					Prefabs[EffectNumber].transform.parent = null;
					Prefabs[EffectNumber].transform.rotation = Quaternion.LookRotation(forwardCamera);
					Prefabs[EffectNumber].GetComponent<ParticleSystem>().Play();
					StartCoroutine(cameraShaker.Shake(0.5f, 7f, 0.6f, 0.26f));
					yield return new WaitForSeconds(castingTime[EffectNumber]);
					aim.enabled = true;
					canMove = true;
					yield return new WaitForSeconds(0.5f);
					Prefabs[EffectNumber].transform.parent = parentObject;
					Prefabs[EffectNumber].transform.localPosition = new Vector3(0f, 1f, 0f);
					Prefabs[EffectNumber].transform.localRotation = Quaternion.identity;
				}
				casting = false;
				yield break;
			}
			if (Input.GetMouseButtonDown(1))
			{
				break;
			}
			yield return null;
		}
		TargetMarker2.SetActive(value: false);
		aim.enabled = true;
	}

	public IEnumerator PreCast(int EffectNumber)
	{
		if (!PrefabsCast[EffectNumber] || !TargetMarker || casting)
		{
			yield break;
		}
		aim.enabled = false;
		TargetMarker.SetActive(value: true);
		while (true)
		{
			Vector3 forwardCamera = Camera.main.transform.forward;
			forwardCamera.y = 0f;
			if (Physics.Raycast(new Ray(Camera.main.transform.position + new Vector3(0f, 2f, 0f), Camera.main.transform.forward), out var hit, float.PositiveInfinity, collidingLayer))
			{
				TargetMarker.transform.position = hit.point;
				TargetMarker.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * Quaternion.LookRotation(forwardCamera);
			}
			else
			{
				aim.enabled = true;
				TargetMarker.SetActive(value: false);
			}
			if (Input.GetMouseButtonDown(0) && !casting)
			{
				canMove = false;
				casting = true;
				aim.enabled = true;
				TargetMarker.SetActive(value: false);
				if (!rotateState)
				{
					StartCoroutine(RotateToTarget(0.5f, hit.point));
				}
				if (EffectNumber == 3)
				{
					anim.SetTrigger("UpAttack");
					if ((bool)PrefabsCast[5].GetComponent<AudioSource>())
					{
						soundComponentCast = PrefabsCast[5].GetComponent<AudioSource>();
						clip = soundComponentCast.clip;
						soundComponentCast.PlayOneShot(clip);
					}
					StartCoroutine(cameraShaker.Shake(0.4f, 9f, 0.4f, 0.2f));
					for (int i = 5; i <= 6; i++)
					{
						PrefabsCast[i].GetComponent<ParticleSystem>().Play();
					}
					yield return new WaitForSeconds(castingTime[EffectNumber]);
					StartCoroutine(cameraShaker.Shake(0.5f, 7f, 1.4f, 0f));
					parentObject = Prefabs[3].transform.parent;
					Prefabs[3].transform.position = hit.point;
					Prefabs[3].transform.rotation = Quaternion.LookRotation(forwardCamera);
					Prefabs[3].transform.parent = null;
					Prefabs[3].GetComponent<ParticleSystem>().Play();
					if ((bool)PrefabsCast[3].GetComponent<AudioSource>())
					{
						soundComponent = Prefabs[3].GetComponent<AudioSource>();
						clip = soundComponent.clip;
						soundComponent.PlayOneShot(clip);
					}
				}
				if (EffectNumber == 7)
				{
					anim.SetTrigger("UpAttack2");
					StartCoroutine(cameraShaker.Shake(0.4f, 8f, 0.4f, 0.2f));
					PrefabsCast[11].GetComponent<ParticleSystem>().Play();
					if ((bool)PrefabsCast[11].GetComponent<AudioSource>())
					{
						soundComponentCast = PrefabsCast[11].GetComponent<AudioSource>();
						clip = soundComponentCast.clip;
						soundComponentCast.PlayOneShot(clip);
					}
					PrefabsCast[12].GetComponent<ParticleSystem>().Play();
					yield return new WaitForSeconds(castingTime[EffectNumber]);
					StartCoroutine(cameraShaker.Shake(0.3f, 7f, 0.4f, 0f));
					parentObject = Prefabs[7].transform.parent;
					Prefabs[7].transform.position = hit.point;
					Prefabs[7].transform.rotation = Quaternion.LookRotation(forwardCamera);
					Prefabs[7].transform.parent = null;
					Prefabs[7].GetComponent<ParticleSystem>().Play();
					if ((bool)Prefabs[7].GetComponent<AudioSource>())
					{
						soundComponent = Prefabs[7].GetComponent<AudioSource>();
						clip = soundComponent.clip;
						soundComponent.PlayOneShot(clip);
					}
				}
				canMove = true;
				if (EffectNumber == 3 && EffectNumber == 7)
				{
					yield return new WaitForSeconds(2f);
					Prefabs[EffectNumber].transform.parent = parentObject;
					Prefabs[EffectNumber].transform.localPosition = new Vector3(0f, 1f, 0f);
					Prefabs[EffectNumber].transform.localRotation = Quaternion.identity;
				}
				casting = false;
				yield break;
			}
			if (Input.GetMouseButtonDown(1))
			{
				break;
			}
			yield return null;
			hit = default(RaycastHit);
		}
		TargetMarker.SetActive(value: false);
		aim.enabled = true;
	}

	public void StopCasting(int EffectNumber)
	{
		Prefabs[EffectNumber].transform.parent = parentObject;
		Prefabs[EffectNumber].transform.localPosition = new Vector3(0f, 0f, 0f);
		casting = false;
		canMove = true;
	}

	private void SetAnimZero()
	{
		anim.SetFloat("InputMagnitude", 0f);
		anim.SetFloat("InputZ", 0f);
		anim.SetFloat("InputX", 0f);
	}

	public IEnumerator RotateToTarget(float rotatingTime, Vector3 targetPoint)
	{
		rotateState = true;
		float delay = rotatingTime;
		Vector3 forward = targetPoint - base.transform.position;
		forward.y = 0f;
		Quaternion rotation = Quaternion.LookRotation(forward);
		while (true)
		{
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, rotation, Time.deltaTime * 20f);
			delay -= Time.deltaTime;
			if (delay <= 0f || base.transform.rotation == rotation)
			{
				break;
			}
			yield return null;
		}
		rotateState = false;
	}

	private void PlayerMoveAndRotation()
	{
		InputX = Input.GetAxis("Horizontal");
		InputZ = Input.GetAxis("Vertical");
		_ = Camera.main;
		Vector3 forward = cam.transform.forward;
		Vector3 right = cam.transform.right;
		forward.y = 0f;
		right.y = 0f;
		forward.Normalize();
		right.Normalize();
		desiredMoveDirection = forward * InputZ + right * InputX;
		desiredMoveDirection.Normalize();
		if (blockRotationPlayer)
		{
			return;
		}
		if (aimMoving)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(forward), desiredRotationSpeed);
			if ((double)InputZ < -0.3)
			{
				controller.Move(desiredMoveDirection * Time.deltaTime * (velocity / 2.4f));
			}
			else if ((double)InputX < -0.1 || (double)InputX > 0.1)
			{
				controller.Move(desiredMoveDirection * Time.deltaTime * (velocity / 2.2f));
			}
			else
			{
				controller.Move(desiredMoveDirection * Time.deltaTime * velocity / 1.8f);
			}
		}
		else
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(desiredMoveDirection), desiredRotationSpeed);
			controller.Move(desiredMoveDirection * Time.deltaTime * velocity);
		}
	}

	private void InputMagnitude()
	{
		InputX = Input.GetAxis("Horizontal");
		InputZ = Input.GetAxis("Vertical");
		anim.SetFloat("InputZ", InputZ, VerticalAnimTime, Time.deltaTime * 2f);
		anim.SetFloat("InputX", InputX, HorizontalAnimSmoothTime, Time.deltaTime * 2f);
		Speed = new Vector2(InputX, InputZ).sqrMagnitude;
		anim.SetBool("AimMoving", aimMoving);
		if (Speed > allowPlayerRotation)
		{
			anim.SetFloat("InputMagnitude", Speed, StartAnimTime, Time.deltaTime);
			PlayerMoveAndRotation();
		}
		else if (Speed < allowPlayerRotation)
		{
			anim.SetFloat("InputMagnitude", Speed, StopAnimTime, Time.deltaTime);
		}
	}

	private void UserInterface()
	{
		Vector3 vector = new Vector3(Screen.width, Screen.height, 0f) / 2f;
		Vector3 vector2 = Camera.main.WorldToScreenPoint(target.position + (Vector3)uiOffset);
		Vector3 vector3 = vector2 - vector;
		Vector3 vector4 = new Vector3(Mathf.Abs(vector3.x), Mathf.Abs(vector3.y), Mathf.Abs(vector3.z));
		if (vector4.x < vector.x / 3f && vector4.y < vector.y / 3f && vector2.x > 0f && vector2.y > 0f && vector2.z > 0f && !Physics.Linecast(base.transform.position + (Vector3)uiOffset, target.position + (Vector3)uiOffset * 2f, collidingLayer))
		{
			aim.transform.position = Vector3.MoveTowards(aim.transform.position, vector2, Time.deltaTime * 3000f);
			if (!activeTarger)
			{
				activeTarger = true;
			}
		}
		else
		{
			aim.transform.position = Vector3.MoveTowards(aim.transform.position, vector, Time.deltaTime * 3000f);
			if (activeTarger)
			{
				activeTarger = false;
			}
		}
	}

	public int targetIndex()
	{
		float[] array = new float[screenTargets.Count];
		for (int i = 0; i < screenTargets.Count; i++)
		{
			array[i] = Vector2.Distance(Camera.main.WorldToScreenPoint(screenTargets[i].position), new Vector2(Screen.width / 2, Screen.height / 2));
		}
		float num = Mathf.Min(array);
		int result = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (num == array[j])
			{
				result = j;
			}
		}
		return result;
	}
}
