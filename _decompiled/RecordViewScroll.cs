using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecordViewScroll : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private bool On;

	private bool IsDown;

	private float FirstYPos;

	private float LastYPos;

	public ScrollRect Main;

	public float scrollPadding = 10000f;

	public void Update()
	{
		if (!On)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		Main.verticalScrollbar.value += axis * 1.5f;
		if (Input.GetMouseButtonDown(0))
		{
			FirstYPos = Input.mousePosition.y;
		}
		if (Input.GetMouseButton(0))
		{
			if (FirstYPos == 0f)
			{
				return;
			}
			LastYPos = Input.mousePosition.y;
			if (LastYPos - FirstYPos > 10f)
			{
				Main.verticalScrollbar.value += (0f - (LastYPos - FirstYPos)) / scrollPadding;
			}
			if (LastYPos - FirstYPos < -10f)
			{
				Main.verticalScrollbar.value += (0f - (LastYPos - FirstYPos)) / scrollPadding;
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			FirstYPos = 0f;
			LastYPos = 0f;
		}
	}

	public void SetBool(bool b)
	{
		On = b;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		SetBool(b: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		SetBool(b: false);
	}
}
