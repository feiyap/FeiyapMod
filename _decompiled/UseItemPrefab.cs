using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UseItemPrefab : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Image MyImage;

	public CanvasGroup alpha;

	public TextMeshProUGUI ItemCount;

	public void OnPointerEnter(PointerEventData eventData)
	{
		alpha.alpha = 1f;
		base.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		alpha.alpha = 0.5f;
		base.transform.localScale = Vector3.one;
	}
}
