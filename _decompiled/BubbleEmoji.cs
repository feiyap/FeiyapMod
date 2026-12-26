using System.Linq;
using UnityEngine;

public class BubbleEmoji : MonoBehaviour
{
	public SpriteRenderer EmojiSprite;

	public Animator EmojiAni;

	private void Start()
	{
	}

	private void LateUpdate()
	{
		if (base.transform.parent.localScale.x == -1f)
		{
			base.transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		else
		{
			base.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public void On(Sprite Image = null)
	{
		if (Image != null)
		{
			EmojiSprite.sprite = Image;
		}
		EmojiAni.SetBool("Switch", value: true);
	}

	public void Off()
	{
		EmojiAni.SetBool("Switch", value: false);
	}

	public void ForceOff()
	{
		GetComponentsInChildren<SpriteRenderer>().ToList().ForEach(delegate(SpriteRenderer v)
		{
			v.color = new Color(1f, 1f, 1f, 0f);
		});
	}
}
