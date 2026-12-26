using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FontLoader : MonoBehaviour
{
	private static FontLoader _inst;

	public List<TMP_FontAsset> FontList;

	public static FontLoader inst
	{
		get
		{
			return _inst;
		}
		set
		{
			_inst = value;
		}
	}

	private void Awake()
	{
		if (_inst != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		_inst = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public void fontload()
	{
		TMP_Settings.fallbackFontAssets.Clear();
		if (SaveManager.NowSaveSlot.SaveLanguage == 4)
		{
			TMP_Settings.fallbackFontAssets.Add(FontList[0]);
		}
		TMP_Settings.fallbackFontAssets.Add(FontList[SaveManager.NowSaveSlot.SaveLanguage]);
		foreach (TMP_FontAsset font in FontList)
		{
			if (!TMP_Settings.fallbackFontAssets.Contains(font))
			{
				TMP_Settings.fallbackFontAssets.Add(font);
			}
		}
	}
}
