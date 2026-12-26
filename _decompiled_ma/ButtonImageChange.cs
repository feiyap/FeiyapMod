using UnityEngine;
using UnityEngine.UI;

public class ButtonImageChange : MonoBehaviour
{
	public Sprite OriginImage;

	public Sprite OverImage;

	public Sprite ClickImage;

	public Sprite NonClickImage;

	private Image MyImage;

	private void Start()
	{
		MyImage = GetComponent<Image>();
	}

	private void Update()
	{
		if (!GetComponent<Button>().interactable)
		{
			MyImage.sprite = NonClickImage;
			MyImage.color = new Color(0.6f, 0.6f, 0.6f, 1f);
		}
	}

	public void Over()
	{
		if (GetComponent<Button>().interactable)
		{
			MyImage.sprite = OverImage;
		}
	}

	public void Click()
	{
		if (GetComponent<Button>().interactable)
		{
			MyImage.sprite = ClickImage;
		}
	}

	public void Exit()
	{
		if (GetComponent<Button>().interactable)
		{
			MyImage.sprite = OriginImage;
		}
	}
}
