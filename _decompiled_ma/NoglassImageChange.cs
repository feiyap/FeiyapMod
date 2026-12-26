using UnityEngine;
using UnityEngine.UI;

public class NoglassImageChange : MonoBehaviour
{
	public Image Change;

	public SpriteRenderer ChangeRanderer;

	public Sprite NoglassVer;

	private Sprite Main;

	private void Start()
	{
		if (Change == null)
		{
			Change = GetComponent<Image>();
		}
		if (Change != null)
		{
			Main = Change.sprite;
		}
		if (ChangeRanderer != null)
		{
			Main = ChangeRanderer.sprite;
		}
	}

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.DeleteGlasses)
		{
			if (Change != null)
			{
				Change.sprite = NoglassVer;
			}
			if (ChangeRanderer != null)
			{
				ChangeRanderer.sprite = NoglassVer;
			}
		}
		else
		{
			if (Change != null)
			{
				Change.sprite = Main;
			}
			if (ChangeRanderer != null)
			{
				ChangeRanderer.sprite = Main;
			}
		}
	}
}
