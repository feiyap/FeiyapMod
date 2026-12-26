using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleTooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[TextArea]
	public string TooltipString;

	public LocalizedString ToolTipString_l2;

	public Vector2 Pivot;

	public int MaxWitdth;

	public Vector2 AnchorMin;

	public Vector2 AnchorMax;

	private GameObject tooltipObj;

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		if (MaxWitdth == 0)
		{
			MaxWitdth = 350;
		}
		if (string.IsNullOrEmpty(ToolTipString_l2))
		{
			tooltipObj = ToolTipWindow.NewToolTip(base.transform, TooltipString, MaxWitdth, AnchorMin, AnchorMax, Pivot);
		}
		else
		{
			tooltipObj = ToolTipWindow.NewToolTip(base.transform, ToolTipString_l2, MaxWitdth, AnchorMin, AnchorMax, Pivot);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
	}

	private void OnDisable()
	{
		Object.Destroy(tooltipObj?.gameObject);
	}

	private void OnDestroy()
	{
		Object.Destroy(tooltipObj?.gameObject);
	}

	private void Start()
	{
	}
}
