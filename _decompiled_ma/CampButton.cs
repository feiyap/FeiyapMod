using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.UI;

public class CampButton : MonoBehaviour
{
	public Image BackImage;

	public Image MyImage;

	public Sprite OverSprite;

	public Sprite NormalSprite;

	public void MouseOver()
	{
		BackImage.enabled = true;
		MyImage.sprite = OverSprite;
	}

	public void MouseExit()
	{
		BackImage.enabled = false;
		MyImage.sprite = NormalSprite;
	}

	public void OnPointerEnter()
	{
		MouseOver();
	}

	public void OnPointerExit()
	{
		MouseExit();
	}

	public void MouseClick()
	{
		MasterAudio.PlaySound("SE_ClickButton");
	}
}
