using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SpriteShadersUltimate;

public class DemoShaderButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public string category = "";

	public string shader = "";

	private RectTransform rect;

	private Graphic myGraphic;

	private bool isHovered;

	private bool isFadingOut;

	private bool isFadingIn;

	private void Start()
	{
		myGraphic = GetComponent<Graphic>();
		rect = GetComponent<RectTransform>();
		isFadingIn = true;
		isFadingOut = false;
		isHovered = false;
		myGraphic.color = new Color(1f, 1f, 1f, 0f);
	}

	private void Update()
	{
		if (isFadingOut)
		{
			rect.anchoredPosition += Vector2.down * 100f * Time.deltaTime;
			myGraphic.color = new Color(1f, 1f, 1f, Mathf.Max(0f, Mathf.Lerp(myGraphic.color.a, -0.1f, Time.deltaTime * 35f * (0.05f + myGraphic.color.a))));
			if (myGraphic.color.a <= 0.0001f)
			{
				Object.Destroy(base.gameObject);
			}
			return;
		}
		if (isFadingIn)
		{
			base.transform.localScale = new Vector3(1f, 1.3f, 1f);
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if ((category == "" || category == DemoAllShaders.c.GetCurrentCategory()) && (shader == "" || shader == DemoAllShaders.c.GetCurrentShader()))
		{
			num = 1f;
			num2 = 1.05f;
		}
		else if (isHovered)
		{
			num2 = 1.12f;
			num = 0.6f;
		}
		else
		{
			num2 = 1f;
			num = 0.2f;
		}
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, new Vector3(1f, num2, 1f), Time.deltaTime * 14f);
		myGraphic.color = new Color(1f, 1f, 1f, Mathf.Lerp(myGraphic.color.a, num, Time.deltaTime * 7f));
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!isFadingOut && ((category != "" && DemoAllShaders.c.GetCurrentCategory() != category) || (shader != "" && DemoAllShaders.c.GetCurrentShader() != shader)))
		{
			DemoAllShaders.c.SelectShader(category, shader);
			base.transform.localScale = new Vector3(1f, 1.5f, 1f);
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

	public void StartFadeIn()
	{
		isFadingIn = false;
	}

	public void FadeAway()
	{
		isFadingOut = true;
	}
}
