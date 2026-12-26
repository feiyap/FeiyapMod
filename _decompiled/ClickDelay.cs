using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickDelay : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private Button alpha;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!(alpha == null))
		{
			UIManager.inst.StartCoroutine(Co_Delay());
		}
	}

	private IEnumerator Co_Delay()
	{
		alpha.interactable = false;
		yield return new WaitForSeconds(0.15f);
		alpha.interactable = true;
	}

	private void Start()
	{
		if (!(GetComponent<Button>() == null))
		{
			alpha = GetComponent<Button>();
		}
	}
}
