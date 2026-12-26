using UnityEngine;
using UnityEngine.EventSystems;

public class PassivePreview : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameObject PassiveDesObject;

	public Character Info;

	public bool ConfirmBtnOn = true;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		PassiveUnlock component = ToolTipWindow.WindowToolTip(PassiveDesObject).GetComponent<PassiveUnlock>();
		component.GetComponent<CanvasGroup>().blocksRaycasts = false;
		component.Init(Info, ConfirmBtnOn);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
	}
}
