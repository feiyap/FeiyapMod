using UnityEngine;
using UnityEngine.UI;

public class CustomImage : Image
{
	public Color BColor = Color.black;

	public Material MyMat;

	public float FlashTime;

	public virtual void init()
	{
		MyMat = new Material(Resources.Load<Shader>("Materials/TextShader"));
		GetComponent<Image>().material = MyMat;
		BColor.a = 0f;
	}

	public void FixedUpdate()
	{
		if (MyMat != null)
		{
			MyMat.SetColor("_tintColor", BColor);
		}
	}

	public void FlashOn()
	{
		if (MyMat != null)
		{
			MyMat.SetFloat("_Flash", 1f);
		}
	}

	public void FlashOff()
	{
		if (MyMat != null)
		{
			MyMat.SetFloat("_Flash", 0f);
		}
	}

	public void HitFlash()
	{
		FlashOn();
	}

	public override Material GetModifiedMaterial(Material baseMaterial)
	{
		return base.GetModifiedMaterial(baseMaterial);
	}
}
