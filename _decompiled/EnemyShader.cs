using UnityEngine;

public class EnemyShader : CharShader
{
	public Color OriginColor;

	public Color Tint;

	public SpriteRenderer MyRenderer;

	public bool OtherEffect;

	private void Start()
	{
	}

	public override void init()
	{
		MyMat = new Material(Resources.Load<Shader>("Materials/RealTextShader"));
		GetComponent<SpriteRenderer>().material = MyMat;
		BColor.a = 0f;
		OtherEffect = false;
		OriginColor = Color.black;
	}

	public override void FixedUpdate()
	{
		if (!OtherEffect && MyMat != MyRenderer.sharedMaterial)
		{
			MyRenderer.sharedMaterial = MyMat;
		}
		if (MyMat != null)
		{
			MyMat.SetColor("_tintColor", BColor);
			MyMat.SetColor("_Color", Tint);
		}
	}

	public override void FlashOn()
	{
		BColor = Color.white;
		BColor.a = 0f;
	}

	public override void FlashOff()
	{
		BColor = OriginColor;
		BColor.a = 0f;
	}
}
