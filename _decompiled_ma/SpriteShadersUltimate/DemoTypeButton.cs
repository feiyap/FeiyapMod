using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SpriteShadersUltimate;

public class DemoTypeButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public string type = "Standard";

	private bool isHovered;

	private Graphic myGraphic;

	private void Start()
	{
		myGraphic = GetComponent<Graphic>();
		isHovered = false;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (DemoAllShaders.c.GetCurrentType() != type)
		{
			DemoAllShaders.c.SwitchShaders(type);
			base.transform.localScale = new Vector3(1.1f, 1.2f, 1f);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		isHovered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		isHovered = false;
	}

	private void Update()
	{
		if (isHovered && DemoAllShaders.c.GetCurrentType() != type)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, new Vector3(1.1f, 1.2f, 1f), Time.deltaTime * 7f);
			myGraphic.color = Color.Lerp(myGraphic.color, Color.white, Time.deltaTime * 2f);
		}
	}
}
