using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkinSystem : MonoBehaviour
{
	public bool Lucy;

	public List<string> SkinNames;

	public Sprite NomalSkin;

	public List<Sprite> Skins;

	public Image MainSpriteImage;

	private void Start()
	{
		SkinUpdate();
	}

	private void Update()
	{
	}

	public void OnEnable()
	{
		SkinUpdate();
	}

	public void SkinUpdate()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.lucyM.Skin.GetComponent<_2dxFX_Jelly>().enabled = false;
		}
		if (!Lucy)
		{
			return;
		}
		if (SaveManager.NowData.LucySkin == "" || SaveManager.NowData.LucySkin == "skin_1")
		{
			MainSpriteImage.sprite = NomalSkin;
			return;
		}
		for (int i = 0; i < SkinNames.Count; i++)
		{
			if (SkinNames[i] == SaveManager.NowData.LucySkin)
			{
				MainSpriteImage.sprite = Skins[i];
				break;
			}
		}
	}
}
