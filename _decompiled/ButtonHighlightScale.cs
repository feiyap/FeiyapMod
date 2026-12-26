using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class ButtonHighlightScale : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public UnityEvent ClickAction;

	private RectTransform tr;

	public float Scale = 1.05f;

	private void Start()
	{
		tr = GetComponent<RectTransform>();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		tr.localScale = new Vector3(Scale, Scale, Scale);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		tr.localScale = Vector3.one;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		ClickAction?.Invoke();
	}
}
