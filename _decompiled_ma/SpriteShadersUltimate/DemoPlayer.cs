using System.Collections.Generic;
using UnityEngine;

namespace SpriteShadersUltimate;

public class DemoPlayer : MonoBehaviour
{
	[Header("Settings:")]
	public float speed = 5f;

	public float acceleration = 8f;

	public float jumpStrength = 5f;

	[Header("Sprite Sheets:")]
	public List<Sprite> idle;

	public List<Sprite> run;

	public List<Sprite> jump;

	public List<Sprite> land;

	public List<Sprite> hurt;

	private SpriteRenderer sprite;

	private Rigidbody2D rig;

	private CapsuleCollider2D cc;

	private List<Sprite> currentAnimation;

	private bool isGrounded;

	private float lastJumpTime;

	private float lastAirTime;

	private int currentIndex;

	private float horizontal;

	private void Awake()
	{
		sprite = base.transform.Find("Sprite").GetComponent<SpriteRenderer>();
		rig = GetComponent<Rigidbody2D>();
		cc = GetComponent<CapsuleCollider2D>();
		IncreaseIndex();
	}

	private void IncreaseIndex()
	{
		if (currentAnimation == idle || currentAnimation == jump)
		{
			Invoke("IncreaseIndex", 0.07f);
		}
		else if (currentAnimation == land)
		{
			Invoke("IncreaseIndex", 0.09f);
		}
		else
		{
			Invoke("IncreaseIndex", 0.042f);
		}
		if (currentAnimation == null)
		{
			currentIndex = 0;
			return;
		}
		currentIndex++;
		if (currentIndex > currentAnimation.Count - 1)
		{
			if (currentAnimation == land)
			{
				currentAnimation = idle;
			}
			if (currentAnimation == jump)
			{
				currentIndex = currentAnimation.Count - 1;
			}
			else
			{
				currentIndex = 0;
			}
		}
		sprite.sprite = currentAnimation[currentIndex];
	}

	private void Update()
	{
		HandleMovement();
	}

	private void FixedUpdate()
	{
		CheckGrounded();
	}

	private void LateUpdate()
	{
		HandleAnimations();
	}

	private void HandleMovement()
	{
		horizontal = 0f;
		if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
		{
			horizontal -= 1f;
		}
		if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
		{
			horizontal += 1f;
		}
		if (currentAnimation == land)
		{
			horizontal = 0f;
		}
		Vector2 vector = new Vector2(horizontal * speed, rig.velocity.y);
		rig.velocity = Vector3.Lerp(rig.velocity, vector, Time.deltaTime * acceleration);
		if (horizontal > 0f)
		{
			base.transform.eulerAngles = new Vector3(0f, 0f, 0f);
		}
		else if (horizontal < 0f)
		{
			base.transform.eulerAngles = new Vector3(0f, 180f, 0f);
		}
		if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && Time.time > lastJumpTime + 0.2f && Time.time > lastAirTime + 0.1f)
		{
			lastJumpTime = Time.time;
			rig.velocity = new Vector2(rig.velocity.x, jumpStrength);
			currentAnimation = jump;
			currentIndex = 0;
		}
	}

	private void CheckGrounded()
	{
		Vector2 vector = base.transform.position;
		base.gameObject.layer = 2;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector + Vector2.down * cc.size.y * 0.49f, Vector2.down, 0.04f);
		base.gameObject.layer = 0;
		if (raycastHit2D.collider != null)
		{
			isGrounded = true;
			return;
		}
		isGrounded = false;
		lastAirTime = Time.time;
	}

	private void HandleAnimations()
	{
		List<Sprite> list = null;
		if (isGrounded)
		{
			if (currentAnimation == jump && Time.time > lastJumpTime + 0.3f)
			{
				list = land;
			}
			else if (currentAnimation != land && Time.time > lastJumpTime + 0.2f)
			{
				list = ((horizontal != 0f) ? run : idle);
			}
		}
		if (list != currentAnimation && list != null)
		{
			currentAnimation = list;
			currentIndex = 0;
		}
	}
}
