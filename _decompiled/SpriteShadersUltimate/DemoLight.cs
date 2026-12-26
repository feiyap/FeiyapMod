using UnityEngine;

namespace SpriteShadersUltimate;

public class DemoLight : MonoBehaviour
{
	[Header("Automatic Movement:")]
	public Vector3 positionA;

	public Vector3 positionB;

	public float frequency = 1f;

	private float currentTime;

	private float isAutomatic;

	private bool mouseOver;

	private bool isDragging;

	private float shaderHighlight;

	private SpriteRenderer sprite;

	private Material mat;

	private void Awake()
	{
		mouseOver = false;
		isAutomatic = 1f;
	}

	private void Start()
	{
		sprite = GetComponent<SpriteRenderer>();
		mat = sprite.material;
		shaderHighlight = 0f;
		UpdateVisuals();
	}

	private void OnMouseEnter()
	{
		mouseOver = true;
	}

	private void OnMouseExit()
	{
		mouseOver = false;
	}

	private void LateUpdate()
	{
		float num = shaderHighlight;
		if (mouseOver || isDragging)
		{
			isAutomatic += (0f - isAutomatic) * Time.deltaTime * 3f;
			if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
			{
				isDragging = true;
				isAutomatic = 0f;
			}
			else
			{
				if (isDragging)
				{
					isAutomatic = 1f;
				}
				isDragging = false;
			}
			if (isDragging)
			{
				Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				position.z = 0f;
				base.transform.position = position;
				shaderHighlight = 1f;
			}
			else
			{
				shaderHighlight = 0.5f;
			}
		}
		else
		{
			isAutomatic += Time.deltaTime * 2f;
			shaderHighlight = 0f;
		}
		isAutomatic = Mathf.Clamp01(isAutomatic);
		base.transform.localScale = Vector3.one * (0.5f - isAutomatic * 0.1f);
		currentTime += Time.deltaTime * frequency * isAutomatic;
		Vector3 b = Vector3.Lerp(positionA, positionB, (1f + Mathf.Sin(currentTime)) / 2f);
		b.y -= Mathf.Abs((1f + Mathf.Sin(currentTime)) / 2f - 0.5f) * 6f;
		base.transform.position = Vector3.Lerp(base.transform.position, b, Time.deltaTime * isAutomatic * 2.5f);
		if (shaderHighlight != num)
		{
			UpdateVisuals();
		}
	}

	private void UpdateVisuals()
	{
		mat.SetFloat("_OutlineFade", shaderHighlight);
		sprite.color = new Color(1f, 1f, 1f, 0.25f + 0.75f * shaderHighlight);
	}
}
