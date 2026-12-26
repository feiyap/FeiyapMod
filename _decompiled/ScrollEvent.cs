using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollEvent : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
	public ScrollRect SR;

	public void OnBeginDrag(PointerEventData e)
	{
		SR.OnBeginDrag(e);
	}

	public void OnDrag(PointerEventData e)
	{
		SR.OnDrag(e);
	}

	public void OnEndDrag(PointerEventData e)
	{
		SR.OnEndDrag(e);
	}

	public void OnScroll(PointerEventData e)
	{
		SR.OnScroll(e);
	}
}
