using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHighlite : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
	public List<Image> imgs;

	public List<TextMeshProUGUI> texts;

	public void OnPointerDown(PointerEventData eventData)
	{
		if (imgs.Count > 0)
		{
			foreach (Image img in imgs)
			{
				if (img != null)
				{
					img.color = new Color(0.5f, 0.5f, 0.5f);
				}
			}
		}
		if (texts.Count <= 0)
		{
			return;
		}
		foreach (TextMeshProUGUI text in texts)
		{
			if (text != null)
			{
				text.color = new Color(0.5f, 0.5f, 0.5f);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (imgs.Count > 0)
		{
			foreach (Image img in imgs)
			{
				if (img != null)
				{
					img.color = new Color(0.7f, 0.7f, 0.7f);
				}
			}
		}
		if (texts.Count <= 0)
		{
			return;
		}
		foreach (TextMeshProUGUI text in texts)
		{
			if (text != null)
			{
				text.color = new Color(0.7f, 0.7f, 0.7f);
			}
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (imgs.Count > 0)
		{
			foreach (Image img in imgs)
			{
				if (img != null)
				{
					img.color = new Color(1f, 1f, 1f);
				}
			}
		}
		if (texts.Count <= 0)
		{
			return;
		}
		foreach (TextMeshProUGUI text in texts)
		{
			if (text != null)
			{
				text.color = new Color(1f, 1f, 1f);
			}
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (imgs.Count > 0)
		{
			foreach (Image img in imgs)
			{
				if (img != null)
				{
					img.color = new Color(0.7f, 0.7f, 0.7f);
				}
			}
		}
		if (texts.Count <= 0)
		{
			return;
		}
		foreach (TextMeshProUGUI text in texts)
		{
			if (text != null)
			{
				text.color = new Color(0.7f, 0.7f, 0.7f);
			}
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
