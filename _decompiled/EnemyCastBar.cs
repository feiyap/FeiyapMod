using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EnemyCastBar : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Image BarImage;

	public Sprite Cast;

	public Sprite CastEnd;

	public string Desc;

	public Image CastTop;

	private void Start()
	{
		GetComponent<Animator>().Play("Cast_Nomal");
	}

	private void Update()
	{
		if (BarImage.fillAmount == 1f)
		{
			BarImage.sprite = CastEnd;
		}
	}

	public void ActiveFalse()
	{
		Invoke("_ActiveFalse", 1.5f);
	}

	public void _ActiveFalse()
	{
		GetComponent<Animator>().Play("Cast_Off");
	}

	public void CancelInvoke_()
	{
		CancelInvoke();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Desc != "")
		{
			ToolTipWindow.NewToolTip(base.transform, Desc, 350, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f));
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ToolTipWindow.ToolTipDestroy();
	}
}
