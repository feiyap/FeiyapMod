using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHighliteV2 : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	public TextMeshProUGUI Desc;

	public GameObject SelectEffect;

	[Tooltip("마우스를 올렸을 때 텍스트의 크기")]
	public int OverFontSize;

	[Tooltip("원본 텍스트 크기")]
	public int NormalFontSize;

	[Tooltip("마우스 올렸을 때 텍스트 볼드 쓸것인지")]
	public bool IsBold;

	[Tooltip("마우스 동작시 이미지를 원본크기로 설정할것인지")]
	public bool IsSetNative;

	[Tooltip("버튼 컴포넌트가 아닌 이 스크립트를 통해서 이미지를 변경할것인지")]
	public bool IsUseMyImage;

	public Button MyButton;

	public Sprite NormalSprite;

	public Sprite OverSprite;

	public Sprite ClickSprite;

	public Sprite NonClickSprite;

	private bool flag;

	[ColorUsage(true)]
	public Color Text_MouseExitColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

	public void OnPointerDown(PointerEventData eventData)
	{
		if (MyButton.interactable && IsUseMyImage)
		{
			MyButton.GetComponent<Image>().sprite = ClickSprite;
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (MyButton.interactable && IsUseMyImage)
		{
			MyButton.GetComponent<Image>().sprite = OverSprite;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!MyButton.interactable)
		{
			return;
		}
		if (Desc != null)
		{
			Desc.fontSize = OverFontSize;
			Desc.color = new Color(1f, 1f, 1f, 1f);
			if (IsBold)
			{
				Desc.fontStyle = FontStyles.Bold;
			}
		}
		if (IsUseMyImage)
		{
			MyButton.GetComponent<Image>().sprite = OverSprite;
		}
		if (SelectEffect != null)
		{
			if (SelectEffect.GetComponent<Image>() != null)
			{
				SelectEffect.GetComponent<Image>().enabled = true;
			}
			else
			{
				SelectEffect.SetActive(value: true);
			}
		}
		if (IsSetNative)
		{
			MyButton.GetComponent<Image>().SetNativeSize();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!MyButton.interactable)
		{
			return;
		}
		if (Desc != null)
		{
			Desc.fontSize = NormalFontSize;
			Desc.color = Text_MouseExitColor;
			Desc.fontStyle = FontStyles.Normal;
		}
		if (IsUseMyImage)
		{
			MyButton.GetComponent<Image>().sprite = NormalSprite;
		}
		if (SelectEffect != null)
		{
			if (SelectEffect.GetComponent<Image>() != null)
			{
				SelectEffect.GetComponent<Image>().enabled = false;
			}
			else
			{
				SelectEffect.SetActive(value: false);
			}
		}
		if (IsSetNative)
		{
			MyButton.GetComponent<Image>().SetNativeSize();
		}
	}

	private void Start()
	{
		if (MyButton == null)
		{
			MyButton = GetComponent<Button>();
		}
		if (!MyButton.interactable)
		{
			return;
		}
		if (Desc != null)
		{
			Desc.fontSize = NormalFontSize;
			Desc.color = Text_MouseExitColor;
			Desc.fontStyle = FontStyles.Normal;
		}
		if (IsUseMyImage)
		{
			MyButton.GetComponent<Image>().sprite = NormalSprite;
		}
		if (SelectEffect != null)
		{
			if (SelectEffect.GetComponent<Image>() != null)
			{
				SelectEffect.GetComponent<Image>().enabled = false;
			}
			else
			{
				SelectEffect.SetActive(value: false);
			}
		}
		if (IsSetNative)
		{
			MyButton.GetComponent<Image>().SetNativeSize();
		}
	}

	private void Update()
	{
		if (!MyButton.interactable)
		{
			flag = false;
			if (IsUseMyImage)
			{
				MyButton.GetComponent<Image>().sprite = NonClickSprite;
				if (Desc != null)
				{
					Desc.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
				}
			}
			else if (Desc != null)
			{
				Desc.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			}
		}
		else
		{
			if (flag)
			{
				return;
			}
			flag = true;
			if (IsUseMyImage)
			{
				MyButton.GetComponent<Image>().sprite = NormalSprite;
				if (Desc != null)
				{
					Desc.color = new Color(1f, 1f, 1f, 1f);
				}
			}
			else if (Desc != null)
			{
				Desc.color = new Color(1f, 1f, 1f, 1f);
			}
		}
	}
}
