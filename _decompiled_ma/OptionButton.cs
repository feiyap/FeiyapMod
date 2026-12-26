using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionButton : MonoBehaviour
{
	public Animator ButtonAni;

	public Transform Content;

	public Transform Mask;

	private bool _Interactable;

	private List<TextMeshProUGUI> Texts = new List<TextMeshProUGUI>();

	private List<TextMeshProUGUI> MainTexts = new List<TextMeshProUGUI>();

	public bool Interactable
	{
		get
		{
			return _Interactable;
		}
		set
		{
			_Interactable = value;
			if (_Interactable)
			{
				if (ButtonAni.enabled)
				{
					ButtonAni.SetBool("inter", value: true);
				}
			}
			else if (ButtonAni.enabled)
			{
				ButtonAni.SetBool("inter", value: false);
			}
		}
	}

	private void Start()
	{
		for (int i = 0; i < Content.childCount; i++)
		{
			Object.Instantiate(Content.GetChild(i).gameObject, Mask);
		}
		MainTexts.Clear();
		TextMeshProUGUI[] componentsInChildren = Content.GetComponentsInChildren<TextMeshProUGUI>();
		foreach (TextMeshProUGUI item in componentsInChildren)
		{
			MainTexts.Add(item);
		}
		Texts.Clear();
		componentsInChildren = Mask.GetComponentsInChildren<TextMeshProUGUI>();
		foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
		{
			Texts.Add(textMeshProUGUI);
			textMeshProUGUI.color = Color.black;
		}
		Image component = Mask.GetComponent<Image>();
		Image[] componentsInChildren2 = Mask.GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren2)
		{
			if (image != component)
			{
				image.color = Color.black;
			}
		}
		ButtonAni.SetBool("On", value: false);
		ButtonAni.Play(0);
	}

	public void OnBecameVisible()
	{
		ButtonAni.SetBool("On", value: false);
	}

	public virtual void PointerEnter()
	{
		ButtonAni.SetBool("On", value: true);
	}

	public virtual void PointerExit()
	{
		ButtonAni.SetBool("On", value: false);
	}

	public virtual void Update()
	{
		for (int i = 0; i < Texts.Count; i++)
		{
			Texts[i].text = MainTexts[i].text;
		}
	}
}
