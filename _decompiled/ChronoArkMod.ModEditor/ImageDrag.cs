using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ChronoArkMod.ModEditor;

public class ImageDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
	private Vector2 m_position;

	private Vector2 m_pivot;

	public RectTransform m_rt;

	public UnityAction<Vector2, Vector2, Vector2> onValueChange;

	public bool CantChangeSize;

	private void Magnify()
	{
		m_rt.sizeDelta *= (Vector2)new Vector3(1.1f, 1.1f, 1.1f);
	}

	private void Shrink()
	{
		m_rt.sizeDelta /= (Vector2)new Vector3(1.1f, 1.1f, 1.1f);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rt, eventData.position, eventData.pressEventCamera, out m_position);
		m_pivot = m_rt.pivot;
		SetDraggedPosition(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		SetDraggedPosition(eventData);
		ValueChange();
	}

	private void SetDraggedPosition(PointerEventData eventData)
	{
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rt, eventData.position, eventData.pressEventCamera, out var localPoint))
		{
			Vector2 vector = localPoint - m_position;
			m_rt.pivot = m_pivot - vector / m_rt.sizeDelta;
			Debug.Log(m_rt.pivot);
		}
	}

	public void OnScroll(PointerEventData eventData)
	{
		if (!CantChangeSize)
		{
			float y = eventData.scrollDelta.y;
			if (y > 0f)
			{
				Magnify();
			}
			else if (y < 0f)
			{
				Shrink();
			}
			ValueChange();
		}
	}

	private void ValueChange()
	{
		if (onValueChange != null)
		{
			onValueChange(m_rt.offsetMax, m_rt.offsetMin, m_rt.pivot);
		}
	}
}
