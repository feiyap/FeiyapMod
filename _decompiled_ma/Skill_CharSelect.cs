using UnityEngine;
using UnityEngine.UI;

public class Skill_CharSelect : MonoBehaviour
{
	public Image Outline;

	public Image BG;

	public Image MouseOverEffect;

	public Image MouseClickEffect;

	public Image CharacterImage;

	public Image LockImage;

	public SKillCollection Main;

	public int index;

	public string Category;

	public string Key;

	private bool isOver;

	public bool isClick;

	public bool isLock;

	public bool isLoad;

	public void MouseOver()
	{
		if (!isLock)
		{
			Outline.color = new Color(1f, 1f, 1f, 1f);
			GetComponent<CanvasGroup>().alpha = 1f;
			MouseOverEffect.gameObject.SetActive(value: true);
			MouseClickEffect.gameObject.SetActive(value: false);
			isOver = true;
		}
	}

	public void MouseExit()
	{
		if (!isClick && !isLock)
		{
			Outline.color = new Color(1f, 1f, 1f, 0.4f);
			GetComponent<CanvasGroup>().alpha = 0.5f;
			base.transform.localScale = new Vector3(1f, 1f, 1f);
			BG.gameObject.SetActive(value: true);
			MouseOverEffect.gameObject.SetActive(value: false);
			MouseClickEffect.gameObject.SetActive(value: false);
			isOver = false;
		}
	}

	public void MouseClick()
	{
		if (!isLock)
		{
			base.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
			MouseOverEffect.gameObject.SetActive(value: false);
			MouseClickEffect.gameObject.SetActive(value: true);
			base.transform.localScale = new Vector3(1f, 1f, 1f);
			if (isOver)
			{
				Main.ChangeCharacterKey(Key, Click: true);
			}
		}
	}

	public void MouseUp()
	{
		if (!isClick && !isLock)
		{
			base.transform.localScale = new Vector3(1f, 1f, 1f);
			if (isOver)
			{
				Main.ChangeCharacterKey(Key);
			}
		}
	}
}
