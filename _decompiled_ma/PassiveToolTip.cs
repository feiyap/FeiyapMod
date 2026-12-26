using UnityEngine;
using UnityEngine.EventSystems;

public class PassiveToolTip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public string PassiveString;

	public void OnPointerEnter(PointerEventData eventData)
	{
		ToolTipWindow.NewToolTip(base.transform, PassiveString, 515, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f));
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
