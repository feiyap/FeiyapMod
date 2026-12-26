using UnityEngine;
using UnityEngine.UI;

public class CharShader : MonoBehaviour
{
	public Color BColor = Color.black;

	public Material MyMat;

	public float FlashTime;

	private void Start()
	{
	}

	public virtual void init()
	{
		MyMat = new Material(Resources.Load<Shader>("Materials/TextShader"));
		GetComponent<Image>().material = MyMat;
		BColor.a = 0f;
	}

	public virtual void FixedUpdate()
	{
		if (MyMat != null)
		{
			MyMat.SetColor("_tintColor", BColor);
		}
	}

	public virtual void FlashOn()
	{
		if (MyMat != null)
		{
			MyMat.SetFloat("_Flash", 1f);
		}
	}

	public virtual void FlashOff()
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
}
