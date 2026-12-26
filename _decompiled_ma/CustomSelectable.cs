using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CustomSelectable : Selectable
{
	public Vector2 size;

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		GetComponent<EventTrigger>()?.OnPointerEnter(null);
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		GetComponent<EventTrigger>()?.OnPointerExit(null);
	}
}
