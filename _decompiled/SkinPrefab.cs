using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class SkinPrefab : MonoBehaviour
{
	public Image _myImage;

	public GameObject _lineObj;

	public GameObject _equipObj;

	public GameObject _lockObj;

	public Sprite _overSprite;

	public Sprite _normalSpite;

	public Transform _faceAlign;

	public GDECharacter_SkinData _skinData;

	public GDECharacterData _charData;

	public bool IsLucy;

	public string _lucySkinKey;

	public string _lucyFacePath;

	public int _index;

	public GameObject _DLCLineObj;

	public ScrollEvent SE;

	[HideInInspector]
	public CharacterSkinUI Main;

	private bool _isFocus => Main._nowSelectSkin == this;

	[HideInInspector]
	public bool _isEquip => SaveManager.NowData.EnableSkins.Exists((SkinData v) => v.skinKey == _skinData.Key);

	private bool _isUnlock => Main.CheckSkinUnlock(this);

	public void Init(GDECharacter_SkinData data)
	{
		ChildClear.Clear(_faceAlign);
		_skinData = data;
		_charData = data.Character;
		if (Misc.NullCheck(data.Character))
		{
			_lucyFacePath = data.FaceOriginChar_Path;
		}
		AddressableLoadManager.Instantiate(data.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, _faceAlign);
		ChangeEquipIcon();
		_lockObj.SetActive(!_isUnlock);
		bool flag = CharacterSkinData._swimSuitSkinKeys.Contains(data.Key) || data.SkinType.Key == GDEItemKeys.Character_SkinType_Swim;
		bool flag2 = CharacterSkinData._casinoSkinKeys.Contains(data.Key) || data.SkinType.Key == GDEItemKeys.Character_SkinType_Casino;
		_DLCLineObj.SetActive(flag || flag2);
		if (flag)
		{
			_DLCLineObj.GetComponent<Image>().color = Misc.HexColor("FF7D28");
		}
		if (flag2)
		{
			_DLCLineObj.GetComponent<Image>().color = Misc.HexColor("D73F3E");
		}
	}

	public void Init(GDECharacterData data)
	{
		ChildClear.Clear(_faceAlign);
		_skinData = null;
		_charData = data;
		AddressableLoadManager.Instantiate(data.FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, _faceAlign);
		ChangeEquipIcon();
	}

	public void Init(string facePath, string key)
	{
		ChildClear.Clear(_faceAlign);
		_skinData = null;
		_charData = null;
		_lucySkinKey = key;
		_lucyFacePath = facePath;
		AddressableLoadManager.Instantiate(facePath, AddressableLoadManager.ManageType.EachStage, _faceAlign);
		IsLucy = true;
		ChangeEquipIcon();
	}

	public void Enter()
	{
		_myImage.sprite = _overSprite;
		if (GamepadManager.IsPad)
		{
			Click();
		}
	}

	public void Exit()
	{
		_myImage.sprite = _normalSpite;
		if (!_isFocus)
		{
			_lineObj.SetActive(value: false);
		}
	}

	private void ForceExit()
	{
		_myImage.sprite = _normalSpite;
		_lineObj.SetActive(value: false);
		base.transform.DOScale(1f, 0.1f);
	}

	public void Click()
	{
		if (Main._nowSelectSkin != null)
		{
			Main._nowSelectSkin.ForceExit();
		}
		Main.MoveScrollRect(_index);
		base.transform.DOScale(1.08f, 0.1f);
		_lineObj.SetActive(value: true);
		if (!_isUnlock)
		{
			_lineObj.GetComponent<Image>().color = Misc.HexColor("7E7E7E");
		}
		if (IsLucy)
		{
			Main.ShowLucy(this);
		}
		else
		{
			Main.ShowInfo(this);
		}
		MasterAudio.PlaySound("SE_ClickButton");
	}

	public void PadClick()
	{
		if (GamepadManager.IsPad)
		{
			Main.Apply();
		}
	}

	public void ChangeEquipIcon()
	{
		if (!IsLucy)
		{
			if (_skinData == null)
			{
				_equipObj.SetActive(!SaveManager.NowData.EnableSkins.Exists((SkinData v) => v.charKey == _charData.Key));
			}
			else
			{
				_equipObj.SetActive(_isEquip);
			}
		}
		else
		{
			_equipObj.SetActive(_lucySkinKey == SaveManager.NowData.LucySkin);
		}
	}
}
