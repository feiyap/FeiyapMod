using UnityEngine;
using UnityEngine.UI;

public class SelectAnvilType : MonoBehaviour
{
	public Image CombineHighlightImage;

	public Image ConvertHighlightImage;

	public Sprite SelectEffect;

	public Sprite HighlightSprite;

	public Sprite Non_HighlightSprite;

	public GameObject CombineBtn;

	public GameObject ConvertBtn;

	public GameObject CombineHelp;

	public GameObject ConvertHelp;

	public RectTransform SelectPos;

	public RectTransform Align;

	public AnvilEvent AnvilEvent;

	public GameObject CombineSelect;

	public GameObject ConvertSelect;

	private void Start()
	{
		ChangeToCombine();
	}

	public void ChangeToConvert()
	{
		AnvilEvent.ChangeType();
		AnvilEvent.IsCombine = false;
		AnvilEvent.IsConvert = true;
		CombineHelp.SetActive(value: false);
		ConvertHelp.SetActive(value: true);
		CombineHighlightImage.sprite = Non_HighlightSprite;
		ConvertHighlightImage.sprite = HighlightSprite;
		CombineHighlightImage.SetNativeSize();
		ConvertHighlightImage.SetNativeSize();
		CombineBtn.SetActive(value: false);
		ConvertBtn.SetActive(value: true);
		Align.GetChild(1).gameObject.SetActive(value: false);
		Align.sizeDelta = new Vector2(100f, 100f);
		SelectPos.localPosition = new Vector2(ConvertSelect.transform.localPosition.x, SelectPos.localPosition.y);
	}

	public void ChangeToCombine()
	{
		AnvilEvent.ChangeType();
		AnvilEvent.IsCombine = true;
		AnvilEvent.IsConvert = false;
		CombineHelp.SetActive(value: true);
		ConvertHelp.SetActive(value: false);
		CombineHighlightImage.sprite = HighlightSprite;
		ConvertHighlightImage.sprite = Non_HighlightSprite;
		CombineHighlightImage.SetNativeSize();
		ConvertHighlightImage.SetNativeSize();
		CombineBtn.SetActive(value: true);
		ConvertBtn.SetActive(value: false);
		Align.GetChild(1).gameObject.SetActive(value: true);
		Align.sizeDelta = new Vector2(230f, 100f);
		SelectPos.localPosition = new Vector2(CombineSelect.transform.localPosition.x, SelectPos.localPosition.y);
	}
}
