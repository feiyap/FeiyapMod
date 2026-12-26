using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class CharacterSkin_CharButton : MonoBehaviour
{
	public GameObject LineObj;

	public GameObject OverObj;

	public ScrollEvent SE;

	public CharacterSkinUI Main;

	public GDECharacterData data;

	public Transform FaceAlign;

	public int _index;

	private bool _isFocus => Main._nowSelectCharIndex == _index;

	public void Over()
	{
		OverObj.SetActive(value: true);
		if (GamepadManager.IsPad)
		{
			LineObj.SetActive(value: true);
			Main._nowSelectCharIndex = _index;
			Main._charList.ForEach(delegate(CharacterSkin_CharButton v)
			{
				v.Exit();
			});
			if (_index == 0)
			{
				Main.LucyInit();
			}
			else
			{
				Main.Init(data);
			}
		}
	}

	public void Exit()
	{
		if (!_isFocus)
		{
			OverObj.SetActive(value: false);
			LineObj.SetActive(value: false);
		}
	}

	public void Click()
	{
		if (GamepadManager.IsPad)
		{
			Main.ChangeToSkin();
			return;
		}
		MasterAudio.PlaySound("SE_ClickButton");
		LineObj.SetActive(value: true);
		Main._nowSelectCharIndex = _index;
		Main._charList.ForEach(delegate(CharacterSkin_CharButton v)
		{
			v.Exit();
		});
		if (_index == 0)
		{
			Main.LucyInit();
		}
		else
		{
			Main.Init(data);
		}
	}
}
