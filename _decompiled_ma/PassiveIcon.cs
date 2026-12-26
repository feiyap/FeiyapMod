using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

public class PassiveIcon : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public CharacterWindow mywindow;

	public void OnPointerEnter(PointerEventData eventData)
	{
		string text = "";
		if (mywindow.AllyCharacter.Info.LV >= 2 || mywindow.AllyCharacter.Info.GetData.PassiveUnlockLV1)
		{
			PassiveUnlock component = ToolTipWindow.WindowToolTip(mywindow.CharStat.UnlockObject).GetComponent<PassiveUnlock>();
			component.GetComponent<CanvasGroup>().blocksRaycasts = false;
			component.Init(mywindow.AllyCharacter.Info, ConfirmOn: false);
		}
		else
		{
			text = ScriptLocalization.UI_CharInfo.PassiveLevel;
			ToolTipWindow.NewToolTip(base.transform, text, 350, Vector2.zero, Vector2.zero, Vector2.zero);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
	}
}
