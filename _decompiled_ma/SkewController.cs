using UnityEngine;

public class SkewController : MonoBehaviour
{
	[SerializeField]
	private static Material skewMaterial;

	[SerializeField]
	private SpriteRenderer spriteRenderer;

	[SerializeField]
	private float horizontalPerspective;

	[SerializeField]
	private float verticalPerspective;

	[SerializeField]
	private float horizontalSkew;

	[SerializeField]
	private float verticalSkew;

	[SerializeField]
	private MaterialPropertyBlock mb;

	public Animator MyAni;

	public bool EditorTestMode;

	private SkewController()
	{
		if (spriteRenderer != null)
		{
			spriteRenderer.GetPropertyBlock(mb);
			mb.SetFloat("_XPerspective", horizontalPerspective);
			mb.SetFloat("_YPerspective", verticalPerspective);
			mb.SetFloat("_HorizontalSkew", horizontalSkew);
			mb.SetFloat("_VerticalSkew", verticalSkew);
			spriteRenderer.SetPropertyBlock(mb);
		}
	}

	private void OnValidate()
	{
		if (skewMaterial == null)
		{
			skewMaterial = new Material(Shader.Find("Sprites/SpriteSkewShader"));
		}
		if (mb == null)
		{
			mb = new MaterialPropertyBlock();
			if (spriteRenderer != null)
			{
				spriteRenderer.material = skewMaterial;
			}
		}
		if (spriteRenderer == null)
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
			spriteRenderer.material = skewMaterial;
		}
		if (spriteRenderer.sharedMaterial == null)
		{
			spriteRenderer.sharedMaterial = skewMaterial;
		}
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_XPerspective", horizontalPerspective);
		mb.SetFloat("_YPerspective", verticalPerspective);
		mb.SetFloat("_HorizontalSkew", horizontalSkew);
		mb.SetFloat("_VerticalSkew", verticalSkew);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public void Update()
	{
		if (spriteRenderer != null)
		{
			OnValidate();
		}
	}

	private void OnBecameInvisible()
	{
		if (MyAni != null)
		{
			MyAni.enabled = false;
		}
		base.enabled = false;
	}

	private void OnBecameVisible()
	{
		if (MyAni != null)
		{
			MyAni.enabled = true;
		}
		base.enabled = true;
	}

	public void OneUpdate()
	{
		if (mb == null)
		{
			mb = new MaterialPropertyBlock();
		}
		if (spriteRenderer != null)
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
			spriteRenderer.material = new Material(Shader.Find("Sprites/SpriteSkewShader"));
		}
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_XPerspective", horizontalPerspective);
		mb.SetFloat("_YPerspective", verticalPerspective);
		mb.SetFloat("_HorizontalSkew", horizontalSkew);
		mb.SetFloat("_VerticalSkew", verticalSkew);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public void SetHorizontalPerspective()
	{
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_XPerspective", horizontalPerspective);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public void SetVerticalPerspective()
	{
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_YPerspective", verticalPerspective);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public void SetHorizontalSkew()
	{
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_HorizontalSkew", horizontalSkew);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public void SetVerticalSkew()
	{
		spriteRenderer.GetPropertyBlock(mb);
		mb.SetFloat("_VerticalSkew", verticalSkew);
		spriteRenderer.SetPropertyBlock(mb);
	}

	public float GetHorizontalPerspective()
	{
		spriteRenderer.GetPropertyBlock(mb);
		return mb.GetFloat("_XPerspective");
	}

	public float GetVerticalPerspective()
	{
		spriteRenderer.GetPropertyBlock(mb);
		return mb.GetFloat("_YPerspective");
	}

	public float GetHorizontalSkew()
	{
		spriteRenderer.GetPropertyBlock(mb);
		return mb.GetFloat("_HorizontalSkew");
	}

	public float GetVerticalSkew()
	{
		spriteRenderer.GetPropertyBlock(mb);
		return mb.GetFloat("_VerticalSkew");
	}
}
