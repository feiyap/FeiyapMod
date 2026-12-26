using UnityEngine;
using UnityEngine.UI;

public class CharSelectShow : MonoBehaviour
{
	[HideInInspector]
	public CharSelectMainUIV2 Main;

	public Image MyIcon;

	public CanvasGroup MyAlpha;

	public Sprite OverSprite;

	public Sprite NormalSprite;

	public void MouseOver()
	{
		MyIcon.sprite = OverSprite;
		MyAlpha.alpha = 1f;
	}

	public void MouseExit()
	{
		MyIcon.sprite = NormalSprite;
		MyAlpha.alpha = 0.2f;
	}

	public void MouseClick()
	{
		MyIcon.sprite = OverSprite;
		MyAlpha.alpha = 1f;
	}
}
