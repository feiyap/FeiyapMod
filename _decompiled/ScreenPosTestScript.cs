using UnityEngine;
using UnityEngine.EventSystems;

public class ScreenPosTestScript : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
		Debug.Log("anchor : " + GetComponent<RectTransform>().anchoredPosition);
		Debug.Log("local : " + GetComponent<RectTransform>().localPosition);
		Debug.Log("world : " + GetComponent<RectTransform>().position);
	}
}
