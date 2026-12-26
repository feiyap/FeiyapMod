using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AlignItem : MonoBehaviour
{
	public Image MyImage;

	public TextMeshProUGUI MyText;

	public Sprite NormalBG;

	public Sprite OverBG;

	public Sprite ClickBG;

	public int Index;

	public RecordWindow Main;

	public void OnPointerClick()
	{
		MyImage.sprite = ClickBG;
		MyText.color = Color.black;
		if (GamepadManager.IsPad)
		{
			Main.ItemClick(Index);
			Main.DropDownOff();
		}
		else
		{
			Main.ItemClick();
		}
	}

	public void OnPointerEnter()
	{
		MyImage.sprite = OverBG;
		MyText.color = Color.black;
	}

	public void OnPointerExit()
	{
		MyImage.sprite = NormalBG;
		MyText.color = Color.white;
	}
}
