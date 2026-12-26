using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PageNum : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Button MyButton;

	public int Index;

	public TextMeshProUGUI MyText;

	public GameObject Line;

	public CollectionBase Main;

	public void Init()
	{
		MyText.text = (Index + 1).ToString();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Main.NowPageNum != Index)
		{
			base.transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Main.NowPageNum != Index)
		{
			base.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public void Click()
	{
		Line.SetActive(value: true);
		base.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		MyText.fontStyle = FontStyles.Bold;
	}

	public void NonClick()
	{
		Line.SetActive(value: false);
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		MyText.fontStyle = FontStyles.Normal;
	}
}
