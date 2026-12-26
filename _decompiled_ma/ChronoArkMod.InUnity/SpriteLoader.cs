using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.InUnity;

[ExecuteAlways]
public class SpriteLoader : ChronoArkAssetLoader
{
	public string SpriteFileName;

	public Sprite sprite;

	public override void Load()
	{
		SetSprite();
	}

	public void SetSprite()
	{
		if (this.sprite == null)
		{
			if (string.IsNullOrEmpty(SpriteFileName))
			{
				return;
			}
			Sprite sprite = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<SpriteRenderer>()).FirstOrDefault((SpriteRenderer r) => r.sprite?.name == SpriteFileName)?.sprite;
			if (sprite == null)
			{
				sprite = GameObjects.SelectMany((GameObject g) => g.GetComponentsInChildren<Image>()).FirstOrDefault((Image r) => r.sprite?.name == SpriteFileName)?.sprite;
			}
			SpriteRenderer component = GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sprite = sprite;
			}
			Image component2 = GetComponent<Image>();
			if (component2 != null)
			{
				component2.sprite = sprite;
			}
		}
		else
		{
			SpriteRenderer component3 = GetComponent<SpriteRenderer>();
			if (component3 != null)
			{
				component3.sprite = this.sprite;
			}
			Image component4 = GetComponent<Image>();
			if (component4 != null)
			{
				component4.sprite = this.sprite;
			}
		}
	}
}
